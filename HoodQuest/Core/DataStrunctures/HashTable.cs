using HoodQuest.Helpers;
namespace HoodQuest.Core.DataStrunctures;

internal class HashTable<TKey, TValue>
{
    private class HashNode
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public HashNode Next { get; set; }

        public HashNode(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    private HashNode[] _buckets;
    private int _count;
    private readonly IEqualityComparer<TKey> _comparer;

    public HashTable(int initialSize = Constants.INITIAL_HASH_TABLE_SIZE)
    {
        _buckets = new HashNode[initialSize];
        _count = 0;
        _comparer = EqualityComparer<TKey>.Default;
    }

    private int GetHash(TKey key)
    {
        int hash = _comparer.GetHashCode(key) & 0x7FFFFFFF;
        return hash % _buckets.Length;
    }

    public void Insert(TKey key, TValue value)
    {
        if (key == null) throw new ArgumentNullException(nameof(key));

        int index = GetHash(key);
        var node = FindNode(index, key);

        if (node != null)
        {
            node.Value = value;
            return;
        }

        var newNode = new HashNode(key, value) { Next = _buckets[index] };
        _buckets[index] = newNode;
        _count++;

        if ((double)_count / _buckets.Length > Constants.LOAD_FACTOR_THRESHOLD)
            Resize();
    }

    public TValue Get(TKey key)
    {
        var node = FindNode(GetHash(key), key);
        return node != null ? node.Value : default;
    }

    public bool ContainsKey(TKey key)
    {
        return FindNode(GetHash(key), key) != null;
    }

    public bool Remove(TKey key)
    {
        int index = GetHash(key);
        var current = _buckets[index];
        HashNode previous = null;

        while (current != null)
        {
            if (_comparer.Equals(current.Key, key))
            {
                if (previous == null)
                    _buckets[index] = current.Next;
                else
                    previous.Next = current.Next;
                _count--;
                return true;
            }
            previous = current;
            current = current.Next;
        }
        return false;
    }

    private HashNode FindNode(int index, TKey key)
    {
        var current = _buckets[index];
        while (current != null)
        {
            if (_comparer.Equals(current.Key, key)) return current;
            current = current.Next;
        }
        return null;
    }

    private void Resize()
    {
        int newSize = _buckets.Length * 2 + 1;
        var oldBuckets = _buckets;
        _buckets = new HashNode[newSize];
        _count = 0;

        foreach (var bucket in oldBuckets)
        {
            var current = bucket;
            while (current != null)
            {
                Insert(current.Key, current.Value);
                current = current.Next;
            }
        }
    }

    public int Count => _count;

    public IEnumerable<TValue> GetAllValues()
    {
        return _buckets
            .Where(b => b != null)
            .SelectMany(b => GetNodesInBucket(b))
            .Select(n => n.Value);
    }

    private IEnumerable<HashNode> GetNodesInBucket(HashNode start)
    {
        var current = start;
        while (current != null)
        {
            yield return current;
            current = current.Next;
        }
    }
}