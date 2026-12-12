using System.Runtime.Serialization;

namespace RimTerritory;

public interface IReadOnlySet<T> : IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
{
    bool Contains(T element);
    bool TryGetValue(T equalValue, out T actualValue);
}

public static partial class SetExtensions
{
    public static IReadOnlySet<T> AsReadonly<T>(this HashSet<T> set) => new ReadOnlyHashSet<T>(set);

    /// <summary>
    /// Read-only proxy that always reflects the set currently returned by <paramref name="provider"/>.<br/>
    /// Useful when the backing set can be replaced (e.g. while loading).
    /// </summary>
    public static IReadOnlySet<T> AsReadonly<T>(Func<HashSet<T>> provider) => new ReadOnlyHashSet<T>(provider);

    /// <summary>
    /// Safe proxy of <see cref="HashSet{T}"/>.
    /// </summary>
    private class ReadOnlyHashSet<T> : IReadOnlySet<T>
    {
        private readonly Func<HashSet<T>> provider;

        public ReadOnlyHashSet(HashSet<T> set)
        {
            this.provider = set is null
                ? throw new ArgumentNullException(nameof(set))
                : () => set;
        }
        public ReadOnlyHashSet(Func<HashSet<T>> provider)
        {
            this.provider = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        private HashSet<T> Set => provider() ?? throw new InvalidOperationException($"Backing set of {nameof(ReadOnlyHashSet<T>)} is null.");

        public bool Contains(T element) => Set.Contains(element);

        public bool TryGetValue(T equalValue, out T actualValue) => Set.TryGetValue(equalValue, out actualValue);

        public int Count => Set.Count;

        public IEnumerator<T> GetEnumerator() => Set.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => Set.GetEnumerator();

        public override string ToString() => Set.ToString();
        public override int GetHashCode() => Set.GetHashCode();
        public override bool Equals(object? obj) => Set.Equals(obj);

        public void GetObjectData(SerializationInfo info, StreamingContext context) => Set.GetObjectData(info, context);
        public void OnDeserialization(object? sender) => throw new NotSupportedException("Deserialization of read-only set is not supported.");
    }
}
