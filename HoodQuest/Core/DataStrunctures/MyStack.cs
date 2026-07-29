namespace HoodQuest.Core.DataStrunctures;

internal class MyStack<T>
{
    private T[] _items;
    private int _top = -1;

    public MyStack(int initialCapacity = 10) => _items = new T[initialCapacity];

    public void Push(T item)
    {
        if (_top >= _items.Length - 1) Resize();
        _items[++_top] = item;
    }

    public T Pop() => IsEmpty() ? throw new InvalidOperationException("Stack is empty") : _items[_top--];
    public T Peek() => IsEmpty() ? throw new InvalidOperationException("Stack is empty") : _items[_top];
    public bool IsEmpty() => _top == -1;
    public int Count => _top + 1;
    public void Clear() => _top = -1;

    private void Resize()
    {
        var newItems = new T[_items.Length * 2];
        Array.Copy(_items, 0, newItems, 0, _top + 1);
        _items = newItems;
    }
}