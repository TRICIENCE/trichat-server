namespace Trichat.Helpers;

using System.Collections;

namespace Trichat.ChattingStuff;

public class ConcurrentList<T> : IList<T>, IReadOnlyList<T>
{
    private readonly List<T> _list = [];
    private readonly Lock _lock = new();

    public int Count
    {
        get { lock (_lock) return _list.Count; }
    }

    public bool IsReadOnly => false;

    public T this[int index]
    {
        get { lock (_lock) return _list[index]; }
        set { lock (_lock) _list[index] = value; }
    }

    public void Add(T item)
    {
        lock (_lock) _list.Add(item);
    }

    public void AddRange(IEnumerable<T> collection)
    {
        lock (_lock) _list.AddRange(collection);
    }

    public void Insert(int index, T item)
    {
        lock (_lock) _list.Insert(index, item);
    }

    public bool Remove(T item)
    {
        lock (_lock) return _list.Remove(item);
    }

    public void RemoveAt(int index)
    {
        lock (_lock) _list.RemoveAt(index);
    }

    public void Clear()
    {
        lock (_lock) _list.Clear();
    }

    public bool Contains(T item)
    {
        lock (_lock) return _list.Contains(item);
    }

    public int IndexOf(T item)
    {
        lock (_lock) return _list.IndexOf(item);
    }

    public void CopyTo(T[] array, int arrayIndex)
    {
        lock (_lock) _list.CopyTo(array, arrayIndex);
    }

    public T Last()
    {
        lock (_lock) return _list[^1];
    }

    public T? LastOrDefault()
    {
        lock (_lock) return _list.Count > 0 ? _list[^1] : default;
    }

    public T[] ToArray()
    {
        lock (_lock) return [.. _list];
    }

    public IEnumerator<T> GetEnumerator()
    {
        T[] snapshot;
        lock (_lock) snapshot = [.. _list];
        return ((IEnumerable<T>)snapshot).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
