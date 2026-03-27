using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public abstract class CubismJsonHolder
{
    protected CubismJson? _json;

    protected void CreateCubismJson(byte[] buffer, csmSizeInt size)
    {
        _json = CubismJson.Create(buffer, size);
    }

    protected void DeleteCubismJson()
    {
        if (_json is null)
        {
            return;
        }

        CubismJson.Delete(_json);
        _json = null;
    }

    public bool IsValid() => _json is not null;
}
