namespace Shipping.Carriers;

/// <summary>Stand-in for the ParcelWay SDK client we do not own: it prices in cents per pound and wants ISO-3 codes.</summary>
public sealed class ParcelWayClient
{
    public int CentsPerPound(string iso3Country) => iso3Country == "USA" ? 180 : 320;
}

/// <summary>Makes the ParcelWay client usable through our <see cref="ICarrierRates"/> port.</summary>
public sealed class ParcelWayRates : ICarrierRates
{
    private const decimal PoundsPerKg = 2.20462m;
    private readonly ParcelWayClient _client;

    public ParcelWayRates(ParcelWayClient client) => _client = client;

    public decimal RatePerKg(string destinationCountry) =>
        _client.CentsPerPound(ToIso3(destinationCountry)) / 100m * PoundsPerKg;

    private static string ToIso3(string iso2) => iso2 switch
    {
        "US" => "USA",
        "DE" => "DEU",
        "FR" => "FRA",
        _ => throw new ArgumentOutOfRangeException(nameof(iso2), iso2, "Unsupported destination."),
    };
}
