using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public sealed class CubismPhysicsJson
{
    private readonly Value _root;
    private readonly bool _isValid;

    public CubismPhysicsJson(byte[] buffer, csmSizeInt size)
    {
        var json = CubismJson.Create(buffer, size);
        _root = json?.GetRoot() ?? Value.NullValue;
        _isValid = json is not null;
        if (json is not null)
        {
            CubismJson.Delete(json);
        }
    }

    public bool IsValid() => _isValid;
}
