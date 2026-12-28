// Extract from a net11 bench. Catalog can contain repeated SKUs.
[GlobalSetup] public void Setup() => index = catalog.ToDictionary(x => x.Sku);
[Benchmark(Baseline = true)] public Product? Old() => catalog.FirstOrDefault(p => p.Sku == "AX");
[Benchmark] public Product New() => index["AX"];
