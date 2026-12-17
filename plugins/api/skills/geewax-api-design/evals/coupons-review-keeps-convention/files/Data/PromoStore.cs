using System.Collections.Concurrent;
using Promo.Api.Contracts;

namespace Promo.Api.Data;

public sealed class PromoStore
{
    private int _nextId;

    public ConcurrentDictionary<int, Campaign> Campaigns { get; } = new();
    public ConcurrentDictionary<int, Coupon> Coupons { get; } = new();

    public int NextId() => Interlocked.Increment(ref _nextId);
}
