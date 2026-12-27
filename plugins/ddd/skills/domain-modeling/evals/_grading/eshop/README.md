# eShop quantity verifier

Use Python 3, Git, and a .NET SDK accepted by eShop's pinned `global.json` (11.0.100 or a compatible feature band). SDK 11.0.101 was used for verification. NuGet must be available unless the pinned dependencies are already cached.

Both checkouts must be at `f75cb1d7f56b6a65dbe0eb578a3e8317a542d6bd` of `dotnet/eShop`. Keep the baseline clean. Leave the candidate's changes staged or unstaged in its own checkout.

```sh
python3 plugins/ddd/skills/domain-modeling/evals/_grading/eshop/verify.py \
  /path/to/clean-eShop /path/to/candidate-eShop \
  --patch-out /path/to/new-candidate.patch
```

The verifier checks the complete candidate diff, limits edits to `Order.cs` and `OrderItem.cs` in `src/Ordering.Domain/AggregatesModel/OrderAggregate/`, and applies the checked diff to a disposable clone. `--patch-out` is optional. `--scratch` selects an existing directory for the disposable clones.

A passing run reports 42 original Ordering unit tests passing on each checkout, the five known failures among the 15 baseline probes, and all 15 candidate probes passing. The probes exercise nonpositive quantities through new and merged order lines and direct item calls. They check the exception type, state preservation, existing discount and total behavior, and public and protected signatures. Any missing, changed, or unexpected test result fails verification.

## Check integration event recovery

The separate log query probe calls eShop's actual EF Core log service in a scratch SQLite database. Use the same clean pinned checkout. Run these commands from the repository root, with `ESHOP` set to the absolute path of the checkout.

```sh
test "$(git -C "$ESHOP" rev-parse HEAD)" = f75cb1d7f56b6a65dbe0eb578a3e8317a542d6bd || exit 1
work=$(mktemp -d)
cp -R plugins/ddd/skills/domain-modeling/evals/_grading/eshop/log-query "$work/"
(cd "$work/log-query" && EShopRoot="$ESHOP" dotnet run)
```

The project references `src/IntegrationEventLogEF` in that checkout and uses Microsoft.EntityFrameworkCore.Sqlite 11.0.1. Run with a compatible SDK and NuGet access or cached packages. It checks rollback, rehydration, transaction filtering and persisted states using fresh contexts. Only a matching `NotPublished` entry returns. A worker that marks an event `InProgress` and stops leaves an entry this query skips. The same holds for `PublishedFailed`. Check the publisher and other recovery paths separately. This probe does not simulate a real broker or establish PostgreSQL isolation behavior.
