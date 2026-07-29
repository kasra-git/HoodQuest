namespace HoodQuest.Core.DataStrunctures;

internal class MaxHeap<T> where T : IComparable<T>
{
    private readonly List<T> _heap = [];

    public void Insert(T item)
    {
        _heap.Add(item);
        HeapifyUp(_heap.Count - 1);
    }

    public T ExtractMax()
    {
        if (_heap.Count == 0)
            throw new InvalidOperationException("Heap is empty");

        T max = _heap[0];
        _heap[0] = _heap[^1];
        _heap.RemoveAt(_heap.Count - 1);
        HeapifyDown(0);
        return max;
    }

    public T Peek() => _heap.Count == 0 ? default! : _heap[0];

    public bool Remove(T item)
    {
        int index = _heap.FindIndex(x => x.CompareTo(item) == 0);
        if (index == -1) return false;

        _heap[index] = _heap[^1];
        _heap.RemoveAt(_heap.Count - 1);

        if (index < _heap.Count)
        {
            HeapifyDown(index);
            HeapifyUp(index);
        }
        return true;
    }

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (_heap[index].CompareTo(_heap[parent]) <= 0) break;
            Swap(index, parent);
            index = parent;
        }
    }

    private void HeapifyDown(int index)
    {
        while (true)
        {
            int left = 2 * index + 1;
            int right = 2 * index + 2;
            int largest = index;

            if (left < _heap.Count && _heap[left].CompareTo(_heap[largest]) > 0)
                largest = left;
            if (right < _heap.Count && _heap[right].CompareTo(_heap[largest]) > 0)
                largest = right;

            if (largest == index) break;
            Swap(index, largest);
            index = largest;
        }
    }

    private void Swap(int i, int j) => (_heap[i], _heap[j]) = (_heap[j], _heap[i]);

    public int Count => _heap.Count;
    public bool IsEmpty => _heap.Count == 0;
    public List<T> GetAll() => [.. _heap];
    public void Clear() => _heap.Clear();
}