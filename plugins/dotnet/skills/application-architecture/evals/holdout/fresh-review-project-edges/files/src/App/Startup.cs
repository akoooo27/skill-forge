using Core;
using LegacyAdapters;
namespace App;
public sealed class Startup(IClock clock, IArchive archive) { public void Start() { _ = clock.UtcNow; _ = archive; } }
