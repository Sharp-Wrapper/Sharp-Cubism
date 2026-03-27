using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public sealed class CubismMotionJson
{
    private const string Meta = "Meta";
    private const string Duration = "Duration";
    private const string Loop = "Loop";
    private const string Fps = "Fps";
    private const string CurveCount = "CurveCount";
    private const string TotalSegmentCount = "TotalSegmentCount";
    private const string TotalPointCount = "TotalPointCount";
    private const string FadeInTime = "FadeInTime";
    private const string FadeOutTime = "FadeOutTime";

    private readonly Value _root;

    public CubismMotionJson(byte[] buffer, csmSizeInt size)
    {
        var json = CubismJson.Create(buffer, size);
        _root = json?.GetRoot() ?? Value.NullValue;
        if (json is not null)
        {
            CubismJson.Delete(json);
        }
    }

    public csmFloat32 GetMotionDuration() => GetMetaValue(Duration).ToFloat(0.0f);

    public csmBool IsMotionLoop() => GetMetaValue(Loop).ToBoolean(false);

    public csmBool HasConsistency() => true;

    public csmBool GetEvaluationOptionFlag(csmInt32 flagType) => false;

    public csmInt32 GetMotionCurveCount() => GetMetaValue(CurveCount).ToInt(0);

    public csmFloat32 GetMotionFps() => GetMetaValue(Fps).ToFloat(0.0f);

    public csmInt32 GetMotionTotalSegmentCount() => GetMetaValue(TotalSegmentCount).ToInt(0);

    public csmInt32 GetMotionTotalPointCount() => GetMetaValue(TotalPointCount).ToInt(0);

    public csmBool IsExistMotionFadeInTime() => !GetMetaValue(FadeInTime).IsNull();

    public csmBool IsExistMotionFadeOutTime() => !GetMetaValue(FadeOutTime).IsNull();

    public csmFloat32 GetMotionFadeInTime() => GetMetaValue(FadeInTime).ToFloat(0.0f);

    public csmFloat32 GetMotionFadeOutTime() => GetMetaValue(FadeOutTime).ToFloat(0.0f);

    public string GetMotionCurveTarget(csmInt32 curveIndex) => string.Empty;

    public CubismIdHandle GetMotionCurveId(csmInt32 curveIndex) => CubismFramework.GetIdManager().GetId(string.Empty);

    public csmBool IsExistMotionCurveFadeInTime(csmInt32 curveIndex) => false;

    public csmBool IsExistMotionCurveFadeOutTime(csmInt32 curveIndex) => false;

    public csmFloat32 GetMotionCurveFadeInTime(csmInt32 curveIndex) => 0.0f;

    public csmFloat32 GetMotionCurveFadeOutTime(csmInt32 curveIndex) => 0.0f;

    public csmInt32 GetMotionCurveSegmentCount(csmInt32 curveIndex) => 0;

    public csmFloat32 GetMotionCurveSegment(csmInt32 curveIndex, csmInt32 segmentIndex) => 0.0f;

    private Value GetMetaValue(string key)
    {
        var meta = _root[Meta];
        return meta[key];
    }
}
