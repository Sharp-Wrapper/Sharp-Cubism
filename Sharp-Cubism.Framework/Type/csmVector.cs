using System;
using System.Collections.Generic;

namespace Sharp_Cubism.Framework;

public sealed class csmVector<T>
{
    private readonly List<T> _items;

    public csmVector()
    {
        _items = new List<T>();
    }

    public csmVector(csmInt32 initialCapacity, csmBool zeroClear = false)
    {
        _items = new List<T>(Math.Max(0, initialCapacity));
        if (zeroClear && initialCapacity > 0)
        {
            for (var i = 0; i < initialCapacity; i++)
            {
                _items.Add(default!);
            }
        }
    }

    public T[] GetPtr() => _items.ToArray();

    public T this[csmInt32 index]
    {
        get => _items[index];
        set => _items[index] = value;
    }

    public T At(int index) => _items[index];

    public void PushBack(T value, csmBool callPlacementNew = true)
    {
        _items.Add(value);
    }

    public void Clear()
    {
        _items.Clear();
    }

    public csmUint32 GetSize() => (csmUint32)_items.Count;

    public void Resize(csmInt32 size, T value = default!)
    {
        UpdateSize(size, value, true);
    }

    public void UpdateSize(csmInt32 size, T value = default!, csmBool callPlacementNew = true)
    {
        if (size < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        if (size < _items.Count)
        {
            _items.RemoveRange(size, _items.Count - size);
            return;
        }

        if (size > _items.Count)
        {
            PrepareCapacity(size);
            for (var i = _items.Count; i < size; i++)
            {
                _items.Add(value);
            }
        }
    }

    public void PrepareCapacity(csmInt32 newSize)
    {
        if (newSize <= _items.Capacity)
        {
            return;
        }

        _items.Capacity = newSize;
    }

    public void Insert(iterator position, iterator begin, iterator end, bool callPlacementNew = true)
    {
        if (position is null || begin is null || end is null)
        {
            throw new ArgumentNullException();
        }

        var insertIndex = position.Index;
        var count = end.Index - begin.Index;
        if (count <= 0)
        {
            return;
        }

        var values = begin._vector._items.GetRange(begin.Index, count);
        _items.InsertRange(insertIndex, values);
    }

    public void Assign(csmInt32 newSize, T value = default!, csmBool callPlacementNew = true)
    {
        if (newSize < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newSize));
        }

        _items.Clear();
        PrepareCapacity(newSize);
        for (var i = 0; i < newSize; i++)
        {
            _items.Add(value);
        }
    }

    public csmBool Remove(csmInt32 index)
    {
        if (index < 0 || index >= _items.Count)
        {
            return false;
        }

        _items.RemoveAt(index);
        return true;
    }

    public iterator Begin() => new(this, 0);

    public iterator End() => new(this, _items.Count);

    public sealed class iterator
    {
        internal readonly csmVector<T> _vector;
        internal int _index;

        internal iterator(csmVector<T> vector, int index)
        {
            _vector = vector;
            _index = index;
        }

        public int Index => _index;

        public T Value
        {
            get => _vector._items[_index];
            set => _vector._items[_index] = value;
        }

        public static iterator operator ++(iterator value)
        {
            value._index++;
            return value;
        }

        public static iterator operator --(iterator value)
        {
            value._index--;
            return value;
        }

        public static bool operator !=(iterator left, iterator right) => !(left == right);

        public static bool operator ==(iterator? left, iterator? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            return left._index == right._index && ReferenceEquals(left._vector, right._vector);
        }

        public override bool Equals(object? obj) => obj is iterator other && this == other;

        public override int GetHashCode() => HashCode.Combine(_vector, _index);
    }

    public sealed class const_iterator
    {
        internal readonly csmVector<T> _vector;
        internal int _index;

        internal const_iterator(csmVector<T> vector, int index)
        {
            _vector = vector;
            _index = index;
        }

        public int Index => _index;

        public T Value => _vector._items[_index];

        public static const_iterator operator ++(const_iterator value)
        {
            value._index++;
            return value;
        }

        public static const_iterator operator --(const_iterator value)
        {
            value._index--;
            return value;
        }

        public static bool operator !=(const_iterator left, const_iterator right) => !(left == right);

        public static bool operator ==(const_iterator? left, const_iterator? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            return left._index == right._index && ReferenceEquals(left._vector, right._vector);
        }

        public override bool Equals(object? obj) => obj is const_iterator other && this == other;

        public override int GetHashCode() => HashCode.Combine(_vector, _index);
    }
}
