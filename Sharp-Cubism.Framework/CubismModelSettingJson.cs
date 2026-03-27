using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public sealed class CubismModelSettingJson : ICubismModelSetting
{
    private const string FileReferences = "FileReferences";
    private const string Groups = "Groups";
    private const string Layout = "Layout";
    private const string HitAreas = "HitAreas";
    private const string Moc = "Moc";
    private const string Textures = "Textures";
    private const string Physics = "Physics";
    private const string DisplayInfo = "DisplayInfo";
    private const string Pose = "Pose";
    private const string Expressions = "Expressions";
    private const string Motions = "Motions";
    private const string UserData = "UserData";
    private const string Name = "Name";
    private const string FilePath = "File";
    private const string Id = "Id";
    private const string Ids = "Ids";
    private const string Target = "Target";
    private const string SoundPath = "Sound";
    private const string FadeInTime = "FadeInTime";
    private const string FadeOutTime = "FadeOutTime";
    private const string LipSync = "LipSync";
    private const string EyeBlink = "EyeBlink";
    private const string InitParameter = "init_param";
    private const string InitPartsVisible = "init_parts_visible";
    private const string Val = "val";

    private readonly CubismJson? _json;

    public CubismModelSettingJson(byte[] buffer, csmSizeInt size)
    {
        _json = CubismJson.Create(buffer, size);
    }

    public CubismJson? GetJsonPointer() => _json;

    public string GetModelFileName() => _json?.GetRoot()[FileReferences][Moc].GetRawString() ?? string.Empty;

    public csmInt32 GetTextureCount()
    {
        var textures = _json?.GetRoot()[FileReferences][Textures];
        return textures is null ? 0 : (csmInt32)textures.GetSize();
    }

    public string GetTextureDirectory() => string.Empty;

    public string GetTextureFileName(csmInt32 index) => _json?.GetRoot()[FileReferences][Textures][index].GetRawString() ?? string.Empty;

    public csmInt32 GetHitAreasCount()
    {
        var hitAreas = _json?.GetRoot()[HitAreas];
        return hitAreas is null ? 0 : (csmInt32)hitAreas.GetSize();
    }

    public CubismIdHandle GetHitAreaId(csmInt32 index)
        => CubismFramework.GetIdManager().GetId(_json?.GetRoot()[HitAreas][index][Id].GetRawString() ?? string.Empty);

    public string GetHitAreaName(csmInt32 index) => _json?.GetRoot()[HitAreas][index][Name].GetRawString() ?? string.Empty;

    public string GetPhysicsFileName() => _json?.GetRoot()[FileReferences][Physics].GetRawString() ?? string.Empty;

    public string GetPoseFileName() => _json?.GetRoot()[FileReferences][Pose].GetRawString() ?? string.Empty;

    public string GetDisplayInfoFileName() => _json?.GetRoot()[FileReferences][DisplayInfo].GetRawString() ?? string.Empty;

    public csmInt32 GetExpressionCount()
    {
        var expressions = _json?.GetRoot()[FileReferences][Expressions];
        return expressions is null ? 0 : (csmInt32)expressions.GetSize();
    }

    public string GetExpressionName(csmInt32 index) => _json?.GetRoot()[FileReferences][Expressions][index][Name].GetRawString() ?? string.Empty;

    public string GetExpressionFileName(csmInt32 index) => _json?.GetRoot()[FileReferences][Expressions][index][FilePath].GetRawString() ?? string.Empty;

    public csmInt32 GetMotionGroupCount()
    {
        var motions = _json?.GetRoot()[FileReferences][Motions];
        return motions is null ? 0 : (csmInt32)motions.GetKeys().GetSize();
    }

    public string GetMotionGroupName(csmInt32 index) => _json?.GetRoot()[FileReferences][Motions].GetKeys()[(csmInt32)index].GetRawString() ?? string.Empty;

    public csmInt32 GetMotionCount(string groupName)
    {
        var motions = _json?.GetRoot()[FileReferences][Motions][groupName];
        return motions is null ? 0 : (csmInt32)motions.GetSize();
    }

    public string GetMotionFileName(string groupName, csmInt32 index)
        => _json?.GetRoot()[FileReferences][Motions][groupName][index][FilePath].GetRawString() ?? string.Empty;

    public string GetMotionSoundFileName(string groupName, csmInt32 index)
        => _json?.GetRoot()[FileReferences][Motions][groupName][index][SoundPath].GetRawString() ?? string.Empty;

    public csmFloat32 GetMotionFadeInTimeValue(string groupName, csmInt32 index)
        => _json?.GetRoot()[FileReferences][Motions][groupName][index][FadeInTime].ToFloat(-1.0f) ?? -1.0f;

    public csmFloat32 GetMotionFadeOutTimeValue(string groupName, csmInt32 index)
        => _json?.GetRoot()[FileReferences][Motions][groupName][index][FadeOutTime].ToFloat(-1.0f) ?? -1.0f;

    public csmInt32 GetEyeBlinkParameterCount() => GetGroupParameterCount(EyeBlink);

    public CubismIdHandle GetEyeBlinkParameterId(csmInt32 index) => GetGroupParameterId(EyeBlink, index);

    public csmInt32 GetLipSyncParameterCount() => GetGroupParameterCount(LipSync);

    public CubismIdHandle GetLipSyncParameterId(csmInt32 index) => GetGroupParameterId(LipSync, index);

    public csmInt32 GetGroupCount()
    {
        var groups = _json?.GetRoot()[Groups];
        return groups is null ? 0 : (csmInt32)groups.GetSize();
    }

    public string GetGroupName(csmInt32 index) => _json?.GetRoot()[Groups][index][Name].GetRawString() ?? string.Empty;

    public string GetGroupId(csmInt32 index) => _json?.GetRoot()[Groups][index][Id].GetRawString() ?? string.Empty;

    public string GetUserDataFile() => _json?.GetRoot()[FileReferences][UserData].GetRawString() ?? string.Empty;

    public csmInt32 GetInitParameterCount()
    {
        var initParams = _json?.GetRoot()[InitParameter];
        return initParams is null ? 0 : (csmInt32)initParams.GetSize();
    }

    public CubismIdHandle GetInitParameterId(csmInt32 index)
        => CubismFramework.GetIdManager().GetId(_json?.GetRoot()[InitParameter][index][Id].GetRawString() ?? string.Empty);

    public csmFloat32 GetInitParameterValue(csmInt32 index) => _json?.GetRoot()[InitParameter][index][Val].ToFloat(0.0f) ?? 0.0f;

    public csmInt32 GetInitPartsVisibleCount()
    {
        var initParts = _json?.GetRoot()[InitPartsVisible];
        return initParts is null ? 0 : (csmInt32)initParts.GetSize();
    }

    public CubismIdHandle GetInitPartsVisibleId(csmInt32 index)
        => CubismFramework.GetIdManager().GetId(_json?.GetRoot()[InitPartsVisible][index][Id].GetRawString() ?? string.Empty);

    public csmFloat32 GetInitPartsVisibleValue(csmInt32 index) => _json?.GetRoot()[InitPartsVisible][index][Val].ToFloat(0.0f) ?? 0.0f;

    public csmMap<csmString, csmFloat32> GetLayoutMap()
    {
        var layout = new csmMap<csmString, csmFloat32>();
        var layoutNode = _json?.GetRoot()[Layout];
        if (layoutNode is null || layoutNode.IsNull())
        {
            return layout;
        }

        var keys = layoutNode.GetKeys();
        for (var i = 0; i < keys.GetSize(); i++)
        {
            var key = keys[(csmInt32)i];
            layout[key] = layoutNode[key].ToFloat(0.0f);
        }

        return layout;
    }

    private csmInt32 GetGroupParameterCount(string groupName)
    {
        var groups = _json?.GetRoot()[Groups];
        if (groups is null || groups.IsNull())
        {
            return 0;
        }

        for (var i = 0; i < groups.GetSize(); ++i)
        {
            if (groups[i][Name].GetRawString() != groupName)
            {
                continue;
            }

            return groups[i][Ids].GetSize();
        }

        return 0;
    }

    private CubismIdHandle GetGroupParameterId(string groupName, csmInt32 index)
    {
        var groups = _json?.GetRoot()[Groups];
        if (groups is null || groups.IsNull())
        {
            return CubismFramework.GetIdManager().GetId(string.Empty);
        }

        for (var i = 0; i < groups.GetSize(); ++i)
        {
            if (groups[i][Name].GetRawString() != groupName)
            {
                continue;
            }

            return CubismFramework.GetIdManager().GetId(groups[i][Ids][index].GetRawString());
        }

        return CubismFramework.GetIdManager().GetId(string.Empty);
    }
}
