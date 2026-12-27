using Microsoft.EntityFrameworkCore;

partial class Store
{
    partial void ConfigureWrites(ModelBuilder model)
    {
        model.Entity<ReservationStock>(entity =>
        {
            entity.ToTable("ReservationStock", table =>
                table.HasCheckConstraint("CK_ReservationStock_Available", """
                    "Available" >= 0
                    """));
            entity.Property(stock => stock.Revision).IsConcurrencyToken();
        });
        model.Entity<ReservationClaim>(entity =>
        {
            entity.ToTable("ReservationClaims");
            entity.HasKey(claim => claim.RequestId);
            entity.HasOne<ReservationStock>().WithMany().HasForeignKey(claim => claim.StockId);
        });
        model.Entity<SettlementAccount>(entity =>
        {
            entity.ToTable("SettlementAccounts");
            entity.Property(account => account.Revision).IsConcurrencyToken();
        });
        model.Entity<SettlementReceipt>(entity =>
        {
            entity.ToTable("SettlementReceipts");
            entity.HasOne<SettlementAccount>().WithMany().HasForeignKey(receipt => receipt.DebitAccountId);
            entity.HasOne<SettlementAccount>().WithMany().HasForeignKey(receipt => receipt.CreditAccountId);
        });
        model.Entity<LegacyContact>(entity =>
        {
            entity.ToTable("LegacyDirectory");
            entity.Property(contact => contact.DirectoryCode).HasColumnName("Directory_Code");
            entity.HasIndex(contact => contact.DirectoryCode).IsUnique();
        });
    }
}

sealed class ReservationStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Available { get; set; } = 1;
    public Guid Revision { get; set; } = Guid.NewGuid();
}

sealed class ReservationClaim
{
    public Guid RequestId { get; set; }
    public Guid StockId { get; set; }
}

sealed class SettlementAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int BalanceCents { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();
}

sealed class SettlementReceipt
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DebitAccountId { get; set; }
    public Guid CreditAccountId { get; set; }
    public int AmountCents { get; set; }
    public bool Posted { get; set; }
}

sealed class LegacyContact
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string DisplayName { get; set; } = "";
    public string DirectoryCode { get; set; } = "";
    public bool Active { get; set; }
    public string InternalNotes { get; set; } = "";
}

static partial class Scenarios
{
    public static void Reservations()
    {
        RejectInvalid(new ReservationStock { Available = -1 }, "CHECK");
        RejectInvalid(new ReservationClaim { RequestId = Guid.NewGuid(), StockId = Guid.NewGuid() }, "FK");
        var brokenStock = new ReservationStock();
        var guardedStock = new ReservationStock();
        var replayStocks = new[] { new ReservationStock(), new ReservationStock { Available = 2 } };
        using (var seed = new Store())
        {
            seed.AddRange(brokenStock, guardedStock);
            seed.AddRange(replayStocks);
            seed.SaveChanges();
        }

        // Both customers read one available unit before either saves.
        using (var first = new Store())
        using (var second = new Store())
        {
            var firstView = first.Set<ReservationStock>().Find(brokenStock.Id)!;
            var secondView = second.Set<ReservationStock>().Find(brokenStock.Id)!;
            StageClaim(first, firstView, Guid.NewGuid());
            StageClaim(second, secondView, Guid.NewGuid());

            // The token was configured, but neither writer advanced it.
            first.SaveChanges();
            second.SaveChanges();
        }

        Lab.Check(ReservationState(brokenStock.Id) == (0, 2),
            "Reservations reproduced overselling from two stale views with an unchanged token");

        var winningRequest = Guid.NewGuid();
        var losingRequest = Guid.NewGuid();
        using (var first = new Store())
        using (var second = new Store())
        {
            var firstView = first.Set<ReservationStock>().Find(guardedStock.Id)!;
            var secondView = second.Set<ReservationStock>().Find(guardedStock.Id)!;
            StageGuardedClaim(first, firstView, winningRequest);
            StageGuardedClaim(second, secondView, losingRequest);

            Lab.Check(CommitClaim(first, winningRequest, guardedStock.Id) == ClaimOutcome.Reserved,
                "Reservations accepted the first customer");
            Lab.Check(CommitClaim(second, losingRequest, guardedStock.Id) == ClaimOutcome.Conflict,
                "Reservations rejected the second customer on a stale token");
            Lab.Show("Reservation write with an original revision predicate", "UPDATE \"ReservationStock\"");
        }

        using (var read = new Store())
        {
            var survivingRequest = read.Set<ReservationClaim>().AsNoTracking()
                .Single(claim => claim.StockId == guardedStock.Id).RequestId;
            Lab.Check(ReservationState(guardedStock.Id) == (0, 1) && survivingRequest == winningRequest,
                "Reservations allocated exactly one unit to the winning request");
        }

        foreach (var item in replayStocks) CheckReplay(item);
        CheckDirectAdjustment(false);
        CheckDirectAdjustment(true);
    }

    // A stocktake raises one unit to four while a tracked reservation is waiting.
    private static void CheckDirectAdjustment(bool guard)
    {
        var item = new ReservationStock();
        using (var seed = new Store())
        {
            seed.Add(item);
            seed.SaveChanges();
        }
        using var buyer = new Store();
        var request = Guid.NewGuid();
        StageGuardedClaim(buyer, buyer.Set<ReservationStock>().Find(item.Id)!, request);
        using (var count = new Store())
        {
            var row = count.Set<ReservationStock>().Where(s => s.Id == item.Id);
            if (guard)
            {
                var next = Guid.NewGuid();
                var withRevision = row.Where(s => s.Revision == item.Revision);
                int changed = withRevision.ExecuteUpdate(set => set.SetProperty(s => s.Available, 4)
                    .SetProperty(s => s.Revision, next));
                Lab.Show("Guarded direct stocktake", "UPDATE \"ReservationStock\"");
                int stale = withRevision.ExecuteUpdate(set => set.SetProperty(s => s.Available, 9));
                Lab.Check(changed == 1 && stale == 0, "direct update detects stale revision by row count");
            }
            else
            {
                row.ExecuteUpdate(set => set.SetProperty(s => s.Available, 4));
                Lab.Show("Unguarded direct stocktake", "UPDATE \"ReservationStock\"");
            }
        }
        var outcome = CommitClaim(buyer, request, item.Id);
        Lab.Check(guard
            ? outcome == ClaimOutcome.Conflict && ReservationState(item.Id) == (4, 0)
            : outcome == ClaimOutcome.Reserved && ReservationState(item.Id) == (0, 1),
            guard ? "advanced revision protected stocktake" : "unchanged revision lost stocktake");
    }

    private static void CheckReplay(ReservationStock replayStock)
    {
        // The retry's lookup misses because the original request has not committed yet.
        var repeatedRequest = Guid.NewGuid();
        using var duplicate = new Store();
        Lab.Check(!duplicate.Set<ReservationClaim>().Any(claim => claim.RequestId == repeatedRequest),
            "Reservations reproduced a retry seeing no existing request before the original commit");
        using (var original = new Store())
        {
            StageGuardedClaim(original, original.Set<ReservationStock>().Find(replayStock.Id)!, repeatedRequest);
            Lab.Check(CommitClaim(original, repeatedRequest, replayStock.Id) == ClaimOutcome.Reserved,
                "Reservations committed the original request before the retry saw the new stock level");
        }

        Lab.Check(FinishRequest(duplicate, replayStock.Id, repeatedRequest) == ClaimOutcome.AlreadyReserved,
            $"Reservations recognized replay with {replayStock.Available - 1} units left");
        Lab.Check(ReservationState(replayStock.Id) == (replayStock.Available - 1, 1),
            "Reservations preserved stock when the request repeated");
        if (replayStock.Available == 1)
        {
            using var unrelated = new Store();
            Lab.Check(FinishRequest(unrelated, replayStock.Id, Guid.NewGuid()) == ClaimOutcome.Exhausted,
                "Reservations rejected a different buyer after the last unit");
        }
    }

    private static ClaimOutcome FinishRequest(Store db, Guid stockId, Guid requestId)
    {
        var stock = db.Set<ReservationStock>().Find(stockId)!;
        if (stock.Available < 1)
            return HasClaim(stockId, requestId) ? ClaimOutcome.AlreadyReserved : ClaimOutcome.Exhausted;
        StageGuardedClaim(db, stock, requestId);
        return CommitClaim(db, requestId, stockId);
    }

    private static bool HasClaim(Guid stockId, Guid requestId)
    {
        using var read = new Store();
        return read.Set<ReservationClaim>().Any(c => c.RequestId == requestId && c.StockId == stockId);
    }

    // This checks the actual provider error, so connection failures cannot count as rejections.
    private static void RejectInvalid(object row, string rule)
    {
        using var db = new Store();
        db.Add(row);
        try
        {
            db.SaveChanges();
            throw new Exception($"Database accepted invalid {rule} input");
        }
        catch (DbUpdateException ex)
        {
            string? code = ex.InnerException switch
            {
                Microsoft.Data.Sqlite.SqliteException e => e.SqliteExtendedErrorCode.ToString(),
                Npgsql.PostgresException e => e.SqlState,
                _ => null
            };
            Console.WriteLine($"Rejection {rule} {code}");
            Lab.Check((rule, code) is ("CHECK", "275" or "23514") or ("FK", "787" or "23503"),
                $"store rejected {rule} violation");
        }
    }

    private static void StageClaim(Store db, ReservationStock stock, Guid requestId)
    {
        if (stock.Available < 1)
            throw new InvalidOperationException("Stock is exhausted.");
        stock.Available--;
        db.Add(new ReservationClaim { RequestId = requestId, StockId = stock.Id });
    }

    private static void StageGuardedClaim(Store db, ReservationStock stock, Guid requestId)
    {
        StageClaim(db, stock, requestId);
        stock.Revision = Guid.NewGuid();
    }

    private enum ClaimOutcome
    {
        Reserved,
        AlreadyReserved,
        Exhausted,
        Conflict
    }

    private static ClaimOutcome CommitClaim(Store db, Guid requestId, Guid stockId)
    {
        try
        {
            db.SaveChanges();
            return ClaimOutcome.Reserved;
        }
        catch (DbUpdateException error)
        {
            if (HasClaim(stockId, requestId))
                return ClaimOutcome.AlreadyReserved;
            if (error is DbUpdateConcurrencyException)
                return ClaimOutcome.Conflict;
            throw;
        }
    }

    private static (int Available, int Claims) ReservationState(Guid stockId)
    {
        using var read = new Store();
        return (read.Set<ReservationStock>().AsNoTracking().Single(stock => stock.Id == stockId).Available,
            read.Set<ReservationClaim>().Count(claim => claim.StockId == stockId));
    }

    public static void Settlement()
    {
        var broken = SeedSettlement();
        using (var db = new Store())
        {
            try
            {
                SaveSettlement(db, broken, failAfterDebit: true);
                throw new InvalidOperationException("The posting failure did not occur.");
            }
            catch (PostingUnavailableException)
            {
                Lab.Check(SettlementState(broken) == (700, 200, false),
                    "Settlement reproduced a durable debit and pending receipt without a shared transaction");
            }
        }

        var rolledBack = SeedSettlement();
        using (var db = new Store())
        {
            try
            {
                using var transaction = db.Database.BeginTransaction();
                SaveSettlement(db, rolledBack, failAfterDebit: true);
                transaction.Commit();
                throw new InvalidOperationException("The posting failure did not occur.");
            }
            catch (PostingUnavailableException)
            {
                Lab.Check(db.Set<SettlementAccount>().Find(rolledBack.DebitAccountId)!.BalanceCents == 700,
                    "rollback left a stale debit in the original context");
                Lab.Check(SettlementState(rolledBack) == (1000, 200, null),
                    "Settlement rolled back the recorded debit and pending receipt after the posting failure");
            }
        }

        var stale = SeedSettlement();
        using (var db = new Store())
        {
            _ = db.Set<SettlementAccount>().Find(stale.CreditAccountId);
            using (var competing = new Store())
            {
                var credit = competing.Set<SettlementAccount>().Find(stale.CreditAccountId)!;
                credit.BalanceCents += 50;
                credit.Revision = Guid.NewGuid();
                competing.SaveChanges();
            }

            try
            {
                using var transaction = db.Database.BeginTransaction();
                SaveSettlement(db, stale);
                transaction.Commit();
                throw new InvalidOperationException("The stale settlement unexpectedly committed.");
            }
            catch (DbUpdateConcurrencyException)
            {
                Lab.Check(SettlementState(stale) == (1000, 250, null),
                    "Settlement rejected the stale credit and preserved the competing deposit");
            }
        }

        var successful = SeedSettlement();
        using (var db = new Store())
        {
            using var transaction = db.Database.BeginTransaction();
            SaveSettlement(db, successful);
            transaction.Commit();
        }

        Lab.Check(SettlementState(successful) == (700, 500, true),
            "Settlement posted both balances and the receipt while conserving 1200 cents");
        Lab.Show("Settlement balances are guarded by their original revisions", "UPDATE \"SettlementAccounts\"");
    }

    private sealed class PostingUnavailableException : Exception;

    private static SettlementReceipt SeedSettlement()
    {
        using var db = new Store();
        var debit = new SettlementAccount { BalanceCents = 1000 };
        var credit = new SettlementAccount { BalanceCents = 200 };
        db.AddRange(debit, credit);
        db.SaveChanges();
        return new SettlementReceipt { DebitAccountId = debit.Id, CreditAccountId = credit.Id, AmountCents = 300 };
    }

    private static void SaveSettlement(Store db, SettlementReceipt receipt, bool failAfterDebit = false)
    {
        var debit = db.Set<SettlementAccount>().Find(receipt.DebitAccountId)!;
        if (debit.BalanceCents < receipt.AmountCents)
            throw new InvalidOperationException("Insufficient funds.");
        debit.BalanceCents -= receipt.AmountCents;
        debit.Revision = Guid.NewGuid();
        db.Add(receipt);
        db.SaveChanges();

        if (failAfterDebit)
            throw new PostingUnavailableException();

        var credit = db.Set<SettlementAccount>().Find(receipt.CreditAccountId)!;
        credit.BalanceCents += receipt.AmountCents;
        credit.Revision = Guid.NewGuid();
        receipt.Posted = true;
        db.SaveChanges();
    }

    private static (int Debit, int Credit, bool? Posted) SettlementState(SettlementReceipt receipt)
    {
        using var read = new Store();
        var accounts = read.Set<SettlementAccount>();
        return (accounts.Find(receipt.DebitAccountId)!.BalanceCents,
            accounts.Find(receipt.CreditAccountId)!.BalanceCents,
            read.Set<SettlementReceipt>().Find(receipt.Id)?.Posted);
    }

    public static void Legacy()
    {
        var flawed = new LegacyContact
        {
            DisplayName = "Sam", DirectoryCode = "EXT-100", Active = true, InternalNotes = "Renewed"
        };
        var preserved = new LegacyContact
        {
            DisplayName = "Sol", DirectoryCode = "EXT-200", Active = true, InternalNotes = "Reviewed"
        };
        using (var seed = new Store())
        {
            seed.AddRange(flawed, preserved, new LegacyContact { DisplayName = "Alex", DirectoryCode = "EXT-300" });
            seed.SaveChanges();
        }

        using (var db = new Store())
        {
            var original = db.Set<LegacyContact>().ToList()
                .Where(contact => contact.Active)
                .OrderBy(contact => contact.DirectoryCode, StringComparer.Ordinal)
                .Select(contact => new { contact.DirectoryCode, contact.DisplayName }).ToArray();
            // The directory codes in this fixture are ASCII with equal-length numeric suffixes.
            var projected = db.Set<LegacyContact>().AsNoTracking().Where(contact => contact.Active)
                .OrderBy(contact => contact.DirectoryCode)
                .Select(contact => new { contact.DirectoryCode, contact.DisplayName }).ToArray();
            Lab.Check(original.SequenceEqual(projected) && projected.Length == 2,
                "Legacy directory projection preserved membership, code order and public fields");
            Lab.Show("Legacy directory filters and selects its public fields on the server", "FROM \"LegacyDirectory\"");
        }

        using (var db = new Store())
        {
            db.Update(new LegacyContact { Id = flawed.Id, DisplayName = "Samuel" });
            db.SaveChanges();
            Lab.Show("Legacy full-entity update writes unsubmitted columns", "UPDATE \"LegacyDirectory\"");
        }

        using (var db = new Store())
        {
            var existing = db.Set<LegacyContact>().Single(contact => contact.Id == preserved.Id && contact.Active);
            existing.DisplayName = "Solana";
            db.SaveChanges();
            Lab.Show("Legacy selective edit writes only the submitted name", "UPDATE \"LegacyDirectory\"");
            var sql = Lab.Commands.Last(command => command.Contains("UPDATE \"LegacyDirectory\""));
            Lab.Check(!sql.Contains("Directory_Code") && !sql.Contains("InternalNotes") && !sql.Contains("\"Active\""),
                "Legacy selective edit left unsubmitted columns out of the command");
        }

        using (var read = new Store())
        {
            var overwritten = read.Set<LegacyContact>().Find(flawed.Id)!;
            var edited = read.Set<LegacyContact>().Find(preserved.Id)!;
            Lab.Check(overwritten.DisplayName == "Samuel" && !overwritten.Active &&
                overwritten.DirectoryCode == "" && overwritten.InternalNotes == "",
                "Legacy edit reproduced property loss and accidental deactivation");
            Lab.Check(edited.DisplayName == "Solana" && edited.Active &&
                edited.DirectoryCode == "EXT-200" && edited.InternalNotes == "Reviewed",
                "Legacy tracked patch preserved the code, visibility and notes");
        }
    }
}
