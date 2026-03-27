using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public sealed class CubismCdiJson : CubismJsonHolder
{
    private const string Version = "Version";
    private const string Parameters = "Parameters";
    private const string ParameterGroups = "ParameterGroups";
    private const string Parts = "Parts";
    private const string CombinedParameters = "CombinedParameters";
    private const string Id = "Id";
    private const string GroupId = "GroupId";
    private const string Name = "Name";

    public CubismCdiJson(byte[] buffer, csmSizeInt size)
    {
        CreateCubismJson(buffer, size);
    }

    public csmInt32 GetParametersCount()
    {
        if (!IsExistParameters())
        {
            return 0;
        }

        return _json!.GetRoot()[Parameters].GetSize();
    }

    public string GetParametersId(csmInt32 index) => _json!.GetRoot()[Parameters][index][Id].GetRawString();

    public string GetParametersGroupId(csmInt32 index) => _json!.GetRoot()[Parameters][index][GroupId].GetRawString();

    public string GetParametersName(csmInt32 index) => _json!.GetRoot()[Parameters][index][Name].GetRawString();

    public csmInt32 GetParameterGroupsCount()
    {
        if (!IsExistParameterGroups())
        {
            return 0;
        }

        return _json!.GetRoot()[ParameterGroups].GetSize();
    }

    public string GetParameterGroupsId(csmInt32 index) => _json!.GetRoot()[ParameterGroups][index][Id].GetRawString();

    public string GetParameterGroupsGroupId(csmInt32 index) => _json!.GetRoot()[ParameterGroups][index][GroupId].GetRawString();

    public string GetParameterGroupsName(csmInt32 index) => _json!.GetRoot()[ParameterGroups][index][Name].GetRawString();

    public csmInt32 GetPartsCount()
    {
        if (!IsExistParts())
        {
            return 0;
        }

        return _json!.GetRoot()[Parts].GetSize();
    }

    public string GetPartsId(csmInt32 index) => _json!.GetRoot()[Parts][index][Id].GetRawString();

    public string GetPartsName(csmInt32 index) => _json!.GetRoot()[Parts][index][Name].GetRawString();

    public csmInt32 GetCombinedParametersCount()
    {
        if (!IsExistCombinedParameters())
        {
            return 0;
        }

        return _json!.GetRoot()[CombinedParameters].GetSize();
    }

    public csmVector<Value> GetCombinedParameters(csmInt32 index)
    {
        return _json!.GetRoot()[CombinedParameters][index].GetVector();
    }

    private csmBool IsExistParameters()
    {
        var node = _json!.GetRoot()[Parameters];
        return !node.IsNull() && !node.IsError();
    }

    private csmBool IsExistParameterGroups()
    {
        var node = _json!.GetRoot()[ParameterGroups];
        return !node.IsNull() && !node.IsError();
    }

    private csmBool IsExistParts()
    {
        var node = _json!.GetRoot()[Parts];
        return !node.IsNull() && !node.IsError();
    }

    private csmBool IsExistCombinedParameters()
    {
        var node = _json!.GetRoot()[CombinedParameters];
        return !node.IsNull() && !node.IsError();
    }
}
