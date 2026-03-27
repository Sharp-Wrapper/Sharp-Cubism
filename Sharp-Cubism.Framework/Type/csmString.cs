using System;

namespace Sharp_Cubism.Framework;

public sealed class csmString : IEquatable<csmString>, IComparable<csmString>
{
    private const csmInt32 SmallLength = 64;
    private const csmInt32 DefaultSize = 10;
    private static csmInt32 s_totalInstanceNo;

    private string _value;
    private csmInt32 _hashcode;
    private csmInt32 _instanceNo;

    public csmString()
    {
        _value = string.Empty;
        _hashcode = CalcHashcode(_value);
        _instanceNo = s_totalInstanceNo++;
    }

    public csmString(csmChar[] c)
        : this(c is null ? string.Empty : new string(c))
    {
    }

    public csmString(csmChar[] c, csmInt32 length)
        : this(c is null ? string.Empty : new string(c, 0, Math.Clamp(length, 0, c.Length)))
    {
    }

    public csmString(string? c)
    {
        _value = c ?? string.Empty;
        _hashcode = CalcHashcode(_value);
        _instanceNo = s_totalInstanceNo++;
    }

    public csmString(csmString s)
    {
        _value = s?._value ?? string.Empty;
        _hashcode = CalcHashcode(_value);
        _instanceNo = s_totalInstanceNo++;
    }

    public csmString(string? c, csmInt32 length, csmBool usePtr)
        : this(c is null ? string.Empty : (length <= 0 ? string.Empty : c.Substring(0, Math.Min(length, c.Length))))
    {
    }

    public csmInt32 GetLength() => _value.Length;

    public string GetRawString() => _value;

    public void Clear()
    {
        _value = string.Empty;
        _hashcode = CalcHashcode(_value);
    }

    public csmInt32 GetHashcode()
    {
        if (_hashcode == -1)
        {
            _hashcode = CalcHashcode(_value);
        }

        return _hashcode;
    }

    public csmString Append(string? c, csmInt32 length)
    {
        if (string.IsNullOrEmpty(c) || length <= 0)
        {
            return this;
        }

        var segment = length >= c.Length ? c : c.Substring(0, length);
        _value = string.Concat(_value, segment);
        _hashcode = CalcHashcode(_value);
        return this;
    }

    public csmString Append(csmInt32 length, csmChar v)
    {
        if (length <= 0)
        {
            return this;
        }

        _value = string.Concat(_value, new string(v, length));
        _hashcode = CalcHashcode(_value);
        return this;
    }

    public static csmString operator +(csmString left, csmString right)
        => new(string.Concat(left?._value ?? string.Empty, right?._value ?? string.Empty));

    public static csmString operator +(csmString left, string right)
        => new(string.Concat(left?._value ?? string.Empty, right));

    public static csmString operator +(string left, csmString right)
        => new(string.Concat(left, right?._value ?? string.Empty));

    public static csmString operator +(csmString left, csmChar[] right)
        => new(string.Concat(left?._value ?? string.Empty, right is null ? string.Empty : new string(right)));

    public static bool operator ==(csmString? left, csmString? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is null || right is null)
        {
            return false;
        }

        return string.Equals(left._value, right._value, StringComparison.Ordinal);
    }

    public static bool operator !=(csmString? left, csmString? right) => !(left == right);

    public static bool operator ==(csmString? left, string? right)
        => string.Equals(left?._value, right ?? string.Empty, StringComparison.Ordinal);

    public static bool operator !=(csmString? left, string? right) => !(left == right);

    public static bool operator <(csmString? left, csmString? right)
        => string.Compare(left?._value, right?._value, StringComparison.Ordinal) < 0;

    public static bool operator >(csmString? left, csmString? right)
        => string.Compare(left?._value, right?._value, StringComparison.Ordinal) > 0;

    public static bool operator <(csmString? left, string? right)
        => string.Compare(left?._value, right ?? string.Empty, StringComparison.Ordinal) < 0;

    public static bool operator >(csmString? left, string? right)
        => string.Compare(left?._value, right ?? string.Empty, StringComparison.Ordinal) > 0;

    public override string ToString() => _value;

    public bool Equals(csmString? other) => this == other;

    public override bool Equals(object? obj) => obj is csmString other && Equals(other);

    public override int GetHashCode() => GetHashcode();

    public int CompareTo(csmString? other) => string.Compare(_value, other?._value, StringComparison.Ordinal);

    private static int CalcHashcode(string value)
    {
        if (value.Length == 0)
        {
            return -2;
        }

        var hash = 0;
        for (var i = value.Length - 1; i >= 0; --i)
        {
            hash = hash * 31 + value[i];
        }

        if (hash == -1)
        {
            hash = -2;
        }

        return hash;
    }
}
