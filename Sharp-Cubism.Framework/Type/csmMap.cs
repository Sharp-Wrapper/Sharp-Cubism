using System;
using System.Collections.Generic;

namespace Sharp_Cubism.Framework;

public sealed class csmPair<TKey, TValue>
{
    public csmPair()
    {
        First = default!;
        Second = default!;
    }

    public csmPair(TKey key)
    {
        First = key;
        Second = default!;
    }

    public csmPair(TKey key, TValue value)
    {
        First = key;
        Second = value;
    }

    public TKey First { get; set; }

    public TValue Second { get; set; }
}

public sealed class csmMap<TKey, TValue>
{
    private readonly List<csmPair<TKey, TValue>> _keyValues;
    private TValue _dummyValue;

    public csmMap()
    {
        _keyValues = new List<csmPair<TKey, TValue>>();
        _dummyValue = default!;
    }

    public csmMap(csmInt32 size)
    {
        _keyValues = new List<csmPair<TKey, TValue>>(Math.Max(0, size));
        _dummyValue = default!;
    }

    public csmMap(csmMap<TKey, TValue> other)
    {
        _keyValues = new List<csmPair<TKey, TValue>>(other._keyValues.Count);
        foreach (var pair in other._keyValues)
        {
            _keyValues.Add(new csmPair<TKey, TValue>(pair.First, pair.Second));
        }

        _dummyValue = other._dummyValue;
    }

    public void AppendKey(TKey key)
    {
        if (IsExist(key))
        {
            return;
        }

        PrepareCapacity(_keyValues.Count + 1, false);
        _keyValues.Add(new csmPair<TKey, TValue>(key));
    }

    public bool IsExist(TKey key)
    {
        var comparer = EqualityComparer<TKey>.Default;
        foreach (var pair in _keyValues)
        {
            if (comparer.Equals(pair.First, key))
            {
                return true;
            }
        }

        return false;
    }

    public void Clear()
    {
        _keyValues.Clear();
        _dummyValue = default!;
    }

    public csmInt32 GetSize() => _keyValues.Count;

    public void PrepareCapacity(csmInt32 newSize, csmBool fitToSize)
    {
        if (newSize <= _keyValues.Capacity)
        {
            return;
        }

        if (fitToSize)
        {
            _keyValues.Capacity = newSize;
        }
        else
        {
            var nextSize = Math.Max(newSize, _keyValues.Capacity == 0 ? 4 : _keyValues.Capacity * 2);
            _keyValues.Capacity = nextSize;
        }
    }

    public TValue this[TKey key]
    {
        get
        {
            var comparer = EqualityComparer<TKey>.Default;
            for (var i = 0; i < _keyValues.Count; i++)
            {
                if (comparer.Equals(_keyValues[i].First, key))
                {
                    return _keyValues[i].Second;
                }
            }

            AppendKey(key);
            return _keyValues[^1].Second;
        }
        set
        {
            var comparer = EqualityComparer<TKey>.Default;
            for (var i = 0; i < _keyValues.Count; i++)
            {
                if (comparer.Equals(_keyValues[i].First, key))
                {
                    _keyValues[i].Second = value;
                    return;
                }
            }

            _keyValues.Add(new csmPair<TKey, TValue>(key, value));
        }
    }

    public TValue GetValueOrDefault(TKey key)
    {
        var comparer = EqualityComparer<TKey>.Default;
        foreach (var pair in _keyValues)
        {
            if (comparer.Equals(pair.First, key))
            {
                return pair.Second;
            }
        }

        return _dummyValue;
    }

    public iterator Begin() => new(this, 0);

    public iterator End() => new(this, _keyValues.Count);

    public sealed class iterator
    {
        internal readonly csmMap<TKey, TValue> _map;
        internal int _index;

        internal iterator(csmMap<TKey, TValue> map, int index)
        {
            _map = map;
            _index = index;
        }

        public int Index => _index;

        public csmPair<TKey, TValue> Value => _map._keyValues[_index];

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

            return left._index == right._index && ReferenceEquals(left._map, right._map);
        }

        public override bool Equals(object? obj) => obj is iterator other && this == other;

        public override int GetHashCode() => HashCode.Combine(_map, _index);
    }

    public sealed class const_iterator
    {
        internal readonly csmMap<TKey, TValue> _map;
        internal int _index;

        internal const_iterator(csmMap<TKey, TValue> map, int index)
        {
            _map = map;
            _index = index;
        }

        public int Index => _index;

        public csmPair<TKey, TValue> Value => _map._keyValues[_index];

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

            return left._index == right._index && ReferenceEquals(left._map, right._map);
        }

        public override bool Equals(object? obj) => obj is const_iterator other && this == other;

        public override int GetHashCode() => HashCode.Combine(_map, _index);
    }
}
