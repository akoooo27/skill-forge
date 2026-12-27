var manifestId = Guid.Parse("00000000-0000-0000-0000-000000000001");
var weight = new Weight(2.5m, WeightUnit.Kilogram);
var parcel = new Parcel(Guid.Parse("00000000-0000-0000-0000-000000000002"), weight);
var spare = new Parcel(Guid.Parse("00000000-0000-0000-0000-000000000003"), weight);
var manifest = new DispatchManifest(manifestId);

var equalWeight = new Weight(2.50m, WeightUnit.Kilogram);
Check(weight == equalWeight && weight.GetHashCode() == equalWeight.GetHashCode(),
    "Equal weights must share a hash code.");
Check(weight != new Weight(2.5m, WeightUnit.Pound), "Weight equality must include the unit.");
Check(weight != new Weight(3m, WeightUnit.Kilogram), "Weight equality must include the amount.");
Rejects<ArgumentOutOfRangeException>(() => new Weight(0m, WeightUnit.Kilogram));
Rejects<ArgumentOutOfRangeException>(() => new Weight(1m, (WeightUnit)99));
Rejects<ArgumentException>(() => new Parcel(Guid.Empty, weight));
Rejects<ArgumentNullException>(() => new Parcel(parcel.Id, null!));
Rejects<ArgumentException>(() => new DispatchManifest(Guid.Empty));

RejectsWithoutChange<InvalidOperationException>(manifest, manifest.Seal);
RejectsWithoutChange<ArgumentNullException>(manifest, () => manifest.AddParcel(null!));
manifest.AddParcel(parcel);
RejectsWithoutChange<InvalidOperationException>(manifest,
    () => manifest.AddParcel(new Parcel(parcel.Id, new Weight(1m, WeightUnit.Pound))));
RejectsWithoutChange<InvalidOperationException>(manifest, () => manifest.RemoveParcel(spare.Id));

var snapshot = manifest.Parcels;
Rejects<NotSupportedException>(() => ((IList<Parcel>)snapshot)[0] = spare);
manifest.AddParcel(spare);
Check(snapshot.SequenceEqual([parcel]), "An edit changed an earlier snapshot.");
Check(manifest.Parcels.SequenceEqual([parcel, spare]), "The manifest should contain both parcels.");
manifest.RemoveParcel(parcel.Id);
Check(manifest.Parcels.SequenceEqual([spare]), "An open manifest should allow parcel removal.");
manifest.Seal();
Check(manifest.IsSealed && manifest.Id == manifestId, "Sealing must preserve the manifest identity.");
RejectsWithoutChange<InvalidOperationException>(manifest, () => manifest.AddParcel(parcel));
RejectsWithoutChange<InvalidOperationException>(manifest, () => manifest.RemoveParcel(spare.Id));
RejectsWithoutChange<InvalidOperationException>(manifest, manifest.Seal);

var directoryEntry = new DispatchDirectoryEntry(manifest.Id);
const string arrivalNote = "Call the front desk on arrival.";
directoryEntry.Note = arrivalNote;
Check(directoryEntry.ManifestId == manifest.Id && directoryEntry.Note == arrivalNote,
    "The directory entry should allow note edits after sealing.");
Check(manifest.IsSealed && manifest.Parcels.SequenceEqual([spare]),
    "A directory edit changed the manifest.");

Console.WriteLine("Dispatch checks passed.");

static void Check(bool condition, string message)
{
    if (!condition)
        throw new Exception(message);
}

static void Rejects<TException>(Action action) where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new Exception($"Expected {typeof(TException).Name}.");
}

static void RejectsWithoutChange<TException>(DispatchManifest manifest, Action action)
    where TException : Exception
{
    var id = manifest.Id;
    var isSealed = manifest.IsSealed;
    var parcels = manifest.Parcels;

    Rejects<TException>(action);
    Check(manifest.Id == id && manifest.IsSealed == isSealed && manifest.Parcels.SequenceEqual(parcels),
        "A rejected operation changed the manifest.");
}

enum WeightUnit
{
    Kilogram,
    Pound
}

sealed record Weight
{
    public decimal Amount { get; }
    public WeightUnit Unit { get; }

    public Weight(decimal amount, WeightUnit unit)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (!Enum.IsDefined(unit))
            throw new ArgumentOutOfRangeException(nameof(unit));

        Amount = amount;
        Unit = unit;
    }
}

sealed class Parcel
{
    public Guid Id { get; }
    public Weight Weight { get; }

    public Parcel(Guid id, Weight weight)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("A parcel requires an ID.", nameof(id));
        ArgumentNullException.ThrowIfNull(weight);

        Id = id;
        Weight = weight;
    }
}

sealed class DispatchManifest
{
    private readonly List<Parcel> _parcels = [];

    public Guid Id { get; }
    public bool IsSealed { get; private set; }
    public IReadOnlyList<Parcel> Parcels => Array.AsReadOnly(_parcels.ToArray());

    public DispatchManifest(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("A manifest requires an ID.", nameof(id));

        Id = id;
    }

    public void AddParcel(Parcel parcel)
    {
        EnsureOpen();
        ArgumentNullException.ThrowIfNull(parcel);
        if (_parcels.Any(existing => existing.Id == parcel.Id))
            throw new InvalidOperationException("The parcel is already on the manifest.");

        _parcels.Add(parcel);
    }

    public void RemoveParcel(Guid parcelId)
    {
        EnsureOpen();
        var index = _parcels.FindIndex(parcel => parcel.Id == parcelId);
        if (index == -1)
            throw new InvalidOperationException("The parcel is missing from the manifest.");

        _parcels.RemoveAt(index);
    }

    public void Seal()
    {
        EnsureOpen();
        if (_parcels.Count == 0)
            throw new InvalidOperationException("A manifest needs at least one parcel before sealing.");

        IsSealed = true;
    }

    private void EnsureOpen()
    {
        if (IsSealed)
            throw new InvalidOperationException("The manifest is sealed.");
    }
}

sealed class DispatchDirectoryEntry(Guid manifestId)
{
    public Guid ManifestId { get; } = manifestId;
    public string Note { get; set; } = "";
}
