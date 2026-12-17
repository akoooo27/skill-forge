using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using Teams.Api.Contracts;

namespace Teams.Api.Data;

public sealed class WorkspaceStore
{
    public ConcurrentDictionary<string, User> Users { get; } = new();
    public ConcurrentDictionary<string, Team> Teams { get; } = new();

    public WorkspaceStore()
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var (id, name) in new[] { ("usr_q7m2k9x4", "Ada"), ("usr_p3w8n1z6", "Grace") })
            Users[id] = new User(id, name, $"{name.ToLowerInvariant()}@example.com", now);
    }

    public static string NewId(string prefix) =>
        prefix + string.Concat(RandomNumberGenerator.GetBytes(8).Select(b => "abcdefghjkmnpqrstuvwxyz23456789"[b % 31]));

    // Page tokens are the last id seen, base64url-encoded; ordering is by id.
    public static Page<T> Paginate<T>(IEnumerable<T> items, Func<T, string> id, int? maxPageSize, string? pageToken)
    {
        var size = Math.Clamp(maxPageSize is null or 0 ? 50 : maxPageSize.Value, 1, 1000);
        var after = string.IsNullOrEmpty(pageToken) ? null : Encoding.UTF8.GetString(Convert.FromBase64String(pageToken));
        var page = items.Where(x => after is null || string.CompareOrdinal(id(x), after) > 0)
                        .OrderBy(id, StringComparer.Ordinal).Take(size + 1).ToList();
        var results = page.Take(size).ToList();
        var next = page.Count > size ? Convert.ToBase64String(Encoding.UTF8.GetBytes(id(results[^1]))) : "";
        return new Page<T>(results, next);
    }
}
