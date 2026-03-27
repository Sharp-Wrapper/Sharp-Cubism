using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public sealed class CubismModelUserDataJson
{
    private const string Meta = "Meta";
    private const string UserDataCount = "UserDataCount";
    private const string TotalUserDataSize = "TotalUserDataSize";
    private const string UserData = "UserData";
    private const string Target = "Target";
    private const string Id = "Id";
    private const string UserDataValueKey = "Value";

    private readonly Value _root;
    private readonly bool _isValid;

    public CubismModelUserDataJson(byte[] buffer, csmSizeInt size)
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

    public csmInt32 GetUserDataCount() => _root[Meta][UserDataCount].ToInt(0);

    public csmInt32 GetTotalUserDataSize() => _root[Meta][TotalUserDataSize].ToInt(0);

    public csmString GetUserDataTargetType(csmInt32 i)
    {
        return new csmString(_root[UserData][i][Target].GetRawString());
    }

    public CubismIdHandle GetUserDataId(csmInt32 i)
    {
        return CubismFramework.GetIdManager().GetId(_root[UserData][i][Id].GetRawString());
    }

    public string GetUserDataValue(csmInt32 i)
    {
        return _root[UserData][i][UserDataValueKey].GetRawString();
    }
}
