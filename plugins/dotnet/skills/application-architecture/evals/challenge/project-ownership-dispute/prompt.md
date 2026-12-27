# Case: Project ownership and build boundary

A team is splitting a .NET order platform across four projects. The team argues whether `Contracts` should own application workflows, while build failures have delayed releases.

```xml
<!-- Orders.Api.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Orders.Application\Orders.Application.csproj" />
  <ProjectReference Include="..\Orders.Data\Orders.Data.csproj" />
</ItemGroup>
```

```xml
<!-- Orders.Application.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Orders.Contracts\Orders.Contracts.csproj" />
  <ProjectReference Include="..\Orders.Data\Orders.Data.csproj" />
</ItemGroup>
```

```xml
<!-- Orders.Data.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Orders.Contracts\Orders.Contracts.csproj" />
</ItemGroup>
```

`Contracts` currently contains request/response records and an `IOrderRepository` interface. `Data` implements that interface. `Application` contains `PlaceOrderHandler`, which uses the interface and validates an order. `Api` contains HTTP endpoints. `Data` is separately deployed only as a package within the API process; it is not an independently running service. The build permits project references but the team wants a dependency direction they can explain and enforce.

In no more than 400 words, identify the ownership/dependency problem, recommend a project responsibility and reference direction that fits these facts, and describe one reasonable alternative if the repository interface is intentionally owned elsewhere. Distinguish what the excerpts prove from what they do not prove. Do not assume additional projects or deployment boundaries.
