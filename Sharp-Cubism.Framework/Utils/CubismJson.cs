using System;
using System.Text.Json;

namespace Sharp_Cubism.Framework.Utils;

public abstract class Value
{
    public const string CSM_JSON_ERROR_TYPE_MISMATCH = "Error:type mismatch";
    public const string CSM_JSON_ERROR_INDEX_OUT_OF_BOUNDS = "Error:index out of bounds";

    private static readonly csmVector<csmString> s_dummyKeys = new();

    public static readonly Value ErrorValue = new Error("ERROR", true);
    public static readonly Value NullValue = new NullValue();

    protected csmString _stringBuffer = new();

    public abstract csmString GetString(csmString defaultValue = default, csmString indent = default);

    public virtual string GetRawString(csmString defaultValue = default, csmString indent = default)
        => GetString(defaultValue, indent).GetRawString();

    public virtual csmInt32 ToInt(csmInt32 defaultValue = 0) => defaultValue;

    public virtual csmFloat32 ToFloat(csmFloat32 defaultValue = 0.0f) => defaultValue;

    public virtual csmBool ToBoolean(csmBool defaultValue = false) => defaultValue;

    public virtual csmInt32 GetSize() => 0;

    public virtual csmVector<Value> GetVector(csmVector<Value>? defaultValue = null)
        => defaultValue ?? new csmVector<Value>();

    public virtual csmMap<csmString, Value>? GetMap(csmMap<csmString, Value>? defaultValue = null)
        => defaultValue;

    public virtual Value this[csmInt32 index] => ErrorValue.SetErrorNotForClientCall(CSM_JSON_ERROR_TYPE_MISMATCH);

    public virtual Value this[csmString key] => NullValue.SetErrorNotForClientCall(CSM_JSON_ERROR_TYPE_MISMATCH);

    public virtual Value this[string key] => NullValue.SetErrorNotForClientCall(CSM_JSON_ERROR_TYPE_MISMATCH);

    public virtual csmVector<csmString> GetKeys() => s_dummyKeys;

    public virtual csmBool IsError() => false;

    public virtual csmBool IsNull() => false;

    public virtual csmBool IsBool() => false;

    public virtual csmBool IsFloat() => false;

    public virtual csmBool IsString() => false;

    public virtual csmBool IsArray() => false;

    public virtual csmBool IsMap() => false;

    public virtual csmBool Equals(csmString value) => false;

    public virtual csmBool Equals(string value) => false;

    public virtual csmBool Equals(csmInt32 value) => false;

    public virtual csmBool Equals(csmFloat32 value) => false;

    public virtual csmBool Equals(csmBool value) => false;

    public virtual csmBool IsStatic() => false;

    public virtual Value SetErrorNotForClientCall(string errorStr)
    {
        _stringBuffer = new csmString(errorStr);
        return NullValue;
    }
}

public sealed class CubismJson
{
    private string? _error;
    private Value? _root;

    private CubismJson()
    {
    }

    public static CubismJson? Create(byte[] buffer, csmSizeInt size)
    {
        var json = new CubismJson();
        return json.ParseBytes(buffer, (int)size) ? json : null;
    }

    public static void Delete(CubismJson? instance)
    {
    }

    public Value GetRoot() => _root ?? Value.NullValue;

    public string? GetParseError() => _error;

    public csmBool CheckEndOfFile() => _root is not null;

    private bool ParseBytes(byte[] buffer, csmInt32 size)
    {
        if (buffer is null)
        {
            _error = "buffer is null";
            _root = new Error(_error, false);
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(buffer.AsMemory(0, size));
            _root = ConvertElement(doc.RootElement);
            return true;
        }
        catch (JsonException ex)
        {
            _error = ex.Message;
            _root = new Error(ex.Message, false);
            return false;
        }
    }

    private static Value ConvertElement(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                var map = new Map();
                foreach (var property in element.EnumerateObject())
                {
                    map.Put(new csmString(property.Name), ConvertElement(property.Value));
                }
                return map;
            case JsonValueKind.Array:
                var array = new Array();
                foreach (var item in element.EnumerateArray())
                {
                    array.Add(ConvertElement(item));
                }
                return array;
            case JsonValueKind.String:
                return new StringValue(element.GetString() ?? string.Empty);
            case JsonValueKind.Number:
                return new Float(element.GetSingle());
            case JsonValueKind.True:
                return Boolean.TrueValue;
            case JsonValueKind.False:
                return Boolean.FalseValue;
            case JsonValueKind.Null:
            default:
                return Value.NullValue;
        }
    }
}

public sealed class Float : Value
{
    private readonly csmFloat32 _value;

    public Float(csmFloat32 v)
    {
        _value = v;
    }

    public override csmBool IsFloat() => true;

    public override csmString GetString(csmString defaultValue = default, csmString indent = default)
    {
        _stringBuffer = new csmString(_value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return _stringBuffer;
    }

    public override csmInt32 ToInt(csmInt32 defaultValue = 0) => (csmInt32)_value;

    public override csmFloat32 ToFloat(csmFloat32 defaultValue = 0) => _value;

    public override csmBool Equals(csmFloat32 v) => v == _value;
}

public sealed class Boolean : Value
{
    public static readonly Boolean TrueValue = new(true);
    public static readonly Boolean FalseValue = new(false);

    private readonly csmBool _boolValue;

    private Boolean(csmBool v)
    {
        _boolValue = v;
    }

    public override csmBool IsBool() => true;

    public override csmBool ToBoolean(csmBool defaultValue = false) => _boolValue;

    public override csmString GetString(csmString defaultValue = default, csmString indent = default)
    {
        _stringBuffer = new csmString(_boolValue ? "true" : "false");
        return _stringBuffer;
    }

    public override csmBool Equals(csmBool v) => v == _boolValue;

    public override csmBool IsStatic() => true;
}

public class StringValue : Value
{
    public StringValue(csmString s)
    {
        _stringBuffer = s;
    }

    public StringValue(string s)
    {
        _stringBuffer = new csmString(s);
    }

    public override csmBool IsString() => true;

    public override csmString GetString(csmString defaultValue = default, csmString indent = default) => _stringBuffer;

    public override csmBool Equals(csmString v) => _stringBuffer == v;

    public override csmBool Equals(string v) => _stringBuffer == v;
}

public sealed class Error : StringValue
{
    private readonly csmBool _isStatic;

    public Error(csmString s, csmBool isStatic)
        : base(s)
    {
        _isStatic = isStatic;
    }

    public Error(string s, csmBool isStatic)
        : base(s)
    {
        _isStatic = isStatic;
    }

    public override csmBool IsError() => true;

    public override csmBool IsStatic() => _isStatic;

    public override Value SetErrorNotForClientCall(string errorStr)
    {
        _stringBuffer = new csmString(errorStr);
        return this;
    }
}

public sealed class NullValue : Value
{
    public NullValue()
    {
        _stringBuffer = new csmString("NullValue");
    }

    public override csmBool IsNull() => true;

    public override csmString GetString(csmString defaultValue = default, csmString indent = default) => _stringBuffer;

    public override csmBool IsStatic() => true;
}

public sealed class Array : Value
{
    private readonly csmVector<Value> _array = new();

    public override csmBool IsArray() => true;

    public override Value this[csmInt32 index]
    {
        get
        {
            if (index < 0 || index >= (csmInt32)_array.GetSize())
            {
                return ErrorValue.SetErrorNotForClientCall(CSM_JSON_ERROR_INDEX_OUT_OF_BOUNDS);
            }

            var value = _array[index];
            return value ?? NullValue;
        }
    }

    public override csmString GetString(csmString defaultValue = default, csmString indent = default)
    {
        var currentIndent = indent.GetRawString();
        _stringBuffer = new csmString(currentIndent + "[\n");
        for (var ite = _array.Begin(); ite != _array.End(); ite++)
        {
            var value = ite.Value;
            _stringBuffer = new csmString(_stringBuffer.GetRawString() + currentIndent + "\t" + value.GetString(new csmString(), new csmString(currentIndent + "\t")).GetRawString() + "\n");
        }

        _stringBuffer = new csmString(_stringBuffer.GetRawString() + currentIndent + "]\n");
        return _stringBuffer;
    }

    public void Add(Value v) => _array.PushBack(v, false);

    public override csmVector<Value> GetVector(csmVector<Value>? defaultValue = null) => _array;

    public override csmInt32 GetSize() => (csmInt32)_array.GetSize();
}

public sealed class Map : Value
{
    private readonly csmMap<csmString, Value> _map = new();
    private csmVector<csmString>? _keys;

    public override csmBool IsMap() => true;

    public override Value this[csmString key]
    {
        get
        {
            var result = _map.GetValueOrDefault(key);
            return result ?? NullValue;
        }
    }

    public override Value this[string key]
    {
        get
        {
            var result = _map.GetValueOrDefault(new csmString(key));
            return result ?? NullValue;
        }
    }

    public override Value this[csmInt32 index]
        => ErrorValue.SetErrorNotForClientCall(CSM_JSON_ERROR_TYPE_MISMATCH);

    public override csmString GetString(csmString defaultValue = default, csmString indent = default)
    {
        var currentIndent = indent.GetRawString();
        _stringBuffer = new csmString(currentIndent + "{\n");
        for (var ite = _map.Begin(); ite != _map.End(); ite++)
        {
            var entry = ite.Value;
            var line = currentIndent + "\t" + entry.First.GetRawString() + " : " + entry.Second.GetString(new csmString(), new csmString(currentIndent + "\t")).GetRawString() + "\n";
            _stringBuffer = new csmString(_stringBuffer.GetRawString() + line);
        }

        _stringBuffer = new csmString(_stringBuffer.GetRawString() + currentIndent + "}\n");
        return _stringBuffer;
    }

    public override csmMap<csmString, Value>? GetMap(csmMap<csmString, Value>? defaultValue = null) => _map;

    public void Put(csmString key, Value v)
    {
        _map[key] = v;
        _keys = null;
    }

    public override csmVector<csmString> GetKeys()
    {
        if (_keys is null)
        {
            _keys = new csmVector<csmString>();
            for (var ite = _map.Begin(); ite != _map.End(); ite++)
            {
                _keys.PushBack(ite.Value.First, true);
            }
        }

        return _keys;
    }

    public override csmInt32 GetSize() => (csmInt32)_map.GetSize();
}
