namespace Resilience;

/// <summary>Policies used by our HTTP clients. Three bugs this quarter came from mixing up the constructor arguments.</summary>
public static class ClientDefaults
{
    public static RetryPolicy Inventory { get; } = new(4, TimeSpan.FromMilliseconds(200), BackoffKind.Fixed);

    public static RetryPolicy Payments { get; } = new(5, TimeSpan.FromMilliseconds(100), BackoffKind.Exponential, 2.0, TimeSpan.FromSeconds(2));

    public static RetryPolicy Search { get; } = new(3, TimeSpan.FromMilliseconds(250), BackoffKind.Linear);
}
