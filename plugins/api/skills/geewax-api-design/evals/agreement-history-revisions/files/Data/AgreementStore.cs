using System.Collections.Concurrent;
using Agreements.Api.Contracts;

namespace Agreements.Api.Data;

public sealed class AgreementStore
{
    public ConcurrentDictionary<string, Agreement> Agreements { get; } = new();
}
