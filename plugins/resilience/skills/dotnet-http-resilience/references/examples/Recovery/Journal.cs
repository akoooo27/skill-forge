using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Outbound;

// One intent per temporary file. The parent creates it exactly once.
// Every worker opens the existing database without permission to create a new one.
sealed class Journal : IChargeRow, IDisposable
{
    private readonly SqliteConnection db;
    private readonly Action<string> checkpoint;
    private SqliteTransaction? transaction;

    public Journal(string file, Action<string> checkpoint, bool create = false)
    {
        this.checkpoint = checkpoint;
        db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = file, Pooling = false, DefaultTimeout = 1,
            Mode = create ? SqliteOpenMode.ReadWriteCreate : SqliteOpenMode.ReadWrite
        }.ToString());
        db.Open();
        Execute("PRAGMA synchronous=FULL");
    }

    public void Seed(ChargeRequest request)
    {
        var charge = request.Intent;
        var body = request.Body.ToArray();
        using var tx = transaction = db.BeginTransaction();
        Execute("""
            CREATE TABLE intent (
              id INTEGER PRIMARY KEY CHECK (id=1), ref TEXT UNIQUE NOT NULL, cents INTEGER NOT NULL,
              token TEXT, until_ms INTEGER NOT NULL, body BLOB, body_sha256 BLOB,
              claims INTEGER NOT NULL DEFAULT 0,
              evidence TEXT NOT NULL DEFAULT 'Ready' CHECK (evidence IN
                ('Ready','InFlight','ReplyLost','Inconclusive','Final')),
              lookup_only INTEGER NOT NULL DEFAULT 0, outcome TEXT NOT NULL DEFAULT 'Unknown'
            );
            CREATE TABLE confirmed (ref TEXT PRIMARY KEY REFERENCES intent(ref));
            INSERT INTO intent(id,ref,cents,token,until_ms,body,body_sha256)
            VALUES(1,$ref,$cents,$key,$until,$body,$digest);
            """, ("$ref", charge.Reference.ToString()), ("$cents", charge.Cents),
            ("$key", charge.Key), ("$until", charge.RetryUntil.ToUnixTimeMilliseconds()),
            ("$body", body), ("$digest", SHA256.HashData(body)));
        tx.Commit();
        transaction = null;
    }

    public (Outcome State, ChargeRequest? Claim) Claim(bool recover, DateTimeOffset now, TimeSpan budget)
    {
        // Worker exit alone never grants permission. Consume evidence in the same transaction as the claim.
        // Two replacement workers may race. Only one can transition from one claim to two.
        using var tx = transaction = db.BeginTransaction();
        // Do not reconstruct an old request when its snapshot is missing or damaged.
        var request = ReadRequest();
        if (request is null)
            Execute("UPDATE intent SET lookup_only=1 WHERE outcome='Unknown'");
        var changed = Execute("""
            UPDATE intent SET claims=claims+1, evidence='InFlight'
            WHERE outcome='Unknown' AND lookup_only=0 AND claims=$prior
              AND (($prior=0 AND evidence='Ready') OR ($prior=1 AND evidence='ReplyLost'))
              AND (($prior=0 AND token IS NULL) OR (length(trim(token))>0 AND until_ms>$finish))
            """, ("$prior", recover ? 1 : 0), ("$finish", (now + budget).ToUnixTimeMilliseconds()));
        var claim = changed == 1 ? request : null;
        var state = State;
        tx.Commit();
        transaction = null;
        if (claim is not null) checkpoint("claimed");
        return (state, claim);
    }

    public Outcome LostReply()
    {
        Execute("""
            UPDATE intent SET evidence='ReplyLost'
            WHERE outcome='Unknown' AND evidence='InFlight' AND lookup_only=0 AND claims=1
            """);
        checkpoint("lost"); // After the autocommit. No evidence survives a crash before the write.
        return State;
    }

    public Outcome Record(Outcome result)
    {
        using var tx = transaction = db.BeginTransaction();
        var won = Execute("""
            UPDATE intent SET outcome=$result, evidence=$evidence
            WHERE outcome='Unknown'
            """, ("$result", result.ToString()),
            ("$evidence", result == Outcome.Unknown ? "Inconclusive" : "Final"));
        if (won == 1 && result == Outcome.Confirmed)
        {
            Execute("INSERT INTO confirmed SELECT ref FROM intent");
            checkpoint("saving"); // Crash with both local changes still uncommitted.
        }
        tx.Commit();
        transaction = null;
        if (result == Outcome.Confirmed) checkpoint("saved");
        if (result == Outcome.Unknown) checkpoint("inconclusive");
        return State;
    }

    public Charge? BeginLookup()
    {
        // After dispatch workers exit, even an empty settlement report must block future POSTs.
        return Execute("UPDATE intent SET lookup_only=1 WHERE claims>0 AND outcome='Unknown'") == 1
            ? ReadCharge() : null;
    }

    public string Evidence => (string)Scalar("SELECT evidence FROM intent");
    public Outcome State => Enum.Parse<Outcome>((string)Scalar("SELECT outcome FROM intent"));
    public long Confirmations => (long)Scalar("SELECT count(*) FROM confirmed");
    public long Claims => (long)Scalar("SELECT claims FROM intent");
    public bool LookupOnly => (long)Scalar("SELECT lookup_only FROM intent") != 0;

    private ChargeRequest? ReadRequest()
    {
        var charge = ReadCharge();
        using var cmd = Command("""
            SELECT body,body_sha256 FROM intent WHERE typeof(body)='blob'
              AND length(body) BETWEEN 1 AND 1024 AND typeof(body_sha256)='blob'
              AND length(body_sha256)=32
            """);
        using var row = cmd.ExecuteReader();
        if (!row.Read()) return null;
        var body = (byte[])row[0];
        // Detect accidental drift only. The database is trusted and access controlled.
        if (!SHA256.HashData(body).AsSpan().SequenceEqual((byte[])row[1])) return null;
        try
        {
            // Both writer versions use these same fields. No reserialization here.
            var sent = JsonSerializer.Deserialize<Settlement>(body, ChargeJson);
            return sent == new Settlement(charge.Reference, charge.Cents) ? new(charge, [.. body]) : null;
        }
        catch (JsonException) { return null; }
    }

    private static readonly JsonSerializerOptions ChargeJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectRequiredConstructorParameters = true,
        AllowDuplicateProperties = false,
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
    };

    private Charge ReadCharge()
    {
        using var cmd = Command("SELECT ref,cents,token,until_ms FROM intent");
        using var row = cmd.ExecuteReader();
        if (!row.Read()) throw new InvalidDataException("Missing intent");
        return new(Guid.Parse(row.GetString(0)), row.GetInt64(1), row.IsDBNull(2) ? null : row.GetString(2),
            DateTimeOffset.FromUnixTimeMilliseconds(row.GetInt64(3)));
    }

    private SqliteCommand Command(string sql)
    {
        var cmd = db.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = sql;
        return cmd;
    }

    private object Scalar(string sql)
    {
        using var cmd = Command(sql);
        return cmd.ExecuteScalar() ?? throw new InvalidDataException("Missing intent");
    }

    private int Execute(string sql, params (string Name, object? Value)[] values)
    {
        using var cmd = Command(sql);
        foreach (var (name, value) in values) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd.ExecuteNonQuery();
    }

    public void Dispose() => db.Dispose();
}
