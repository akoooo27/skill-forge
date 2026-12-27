# Simplify a layered import path

The equipment importer in a .NET 11 application has become difficult to debug. Recommend a simplification that preserves observed behavior and names the migration hazards. You may propose code or a focused refactor plan; do not redesign unrelated parts.

## Current path

`ImportController` calls `IImportCoordinator.RunAsync`. The coordinator calls `IImportCommandBus.SendAsync(ImportCommand)`. The bus resolves `IImportHandler<ImportCommand>` from DI. The handler calls `IImportPipeline.ExecuteAsync`. The pipeline maps rows, calls `IAssetRepository.AddRangeAsync`, then `IImportUnitOfWork.CommitAsync`. A decorator on `IImportCoordinator` writes a correlation log. Each interface has exactly one implementation. There are 9 classes across 8 files for this path.

`AssetRepository` calls `DbContext.AddRange` but does not save. `ImportUnitOfWork` calls `SaveChangesAsync`. The controller starts a SQL transaction before invoking the coordinator; transaction middleware commits when the action returns successfully and rolls back when an exception escapes. The pipeline currently throws on the first invalid row; middleware records the failed import ID. The handler also emits `ImportCompleted` to an in-process subscriber after `CommitAsync` returns. The subscriber updates a dashboard cache. It is not durable; the cache is rebuilt from SQL after restart.

Observed usage: one HTTP endpoint, batch size at most 300, one application instance, four developers. A monthly audit relies on failed import IDs and the all-or-nothing import behavior. Product asks for clearer debugging before the next release. No evidence says throughput is a problem. The intended change is only to reduce indirection while retaining the behavior just described.

Describe a concrete target call path and which interfaces/classes you would remove or keep. Explain transaction ownership and failure behavior after simplification, treatment of the completion notification, and a safe migration/check plan. Identify any behavior that needs an explicit decision before changing it.
