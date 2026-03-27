using Sharp_Cubism.Framework.Utils;
using System.Collections.Generic;

namespace Sharp_Cubism.Framework;

public sealed class CubismMotion : ACubismMotion
{
    public enum MotionBehavior
    {
        MotionBehavior_V1,
        MotionBehavior_V2
    }

    private csmFloat32 _duration;
    private MotionBehavior _motionBehavior = MotionBehavior.MotionBehavior_V2;
    private readonly Dictionary<CubismIdHandle, csmFloat32> _parameterFadeInTimes = new();
    private readonly Dictionary<CubismIdHandle, csmFloat32> _parameterFadeOutTimes = new();
    private csmVector<CubismIdHandle> _eyeBlinkParameterIds = new();
    private csmVector<CubismIdHandle> _lipSyncParameterIds = new();

    public static CubismMotion Create(byte[] buffer, csmSizeInt size, FinishedMotionCallback? onFinishedMotionHandler = null, BeganMotionCallback? onBeganMotionHandler = null, csmBool shouldCheckMotionConsistency = false)
    {
        var motion = new CubismMotion();
        motion.SetFinishedMotionHandler(onFinishedMotionHandler!);
        motion.SetBeganMotionHandler(onBeganMotionHandler!);
        motion.Parse(buffer, size);
        return motion;
    }

    protected override void DoUpdateParameters(CubismModel model, csmFloat32 userTimeSeconds, csmFloat32 fadeWeight, CubismMotionQueueEntry motionQueueEntry)
    {
    }

    public void IsLoop(csmBool loop) => SetLoop(loop);

    public csmBool IsLoop() => GetLoop();

    public void IsLoopFadeIn(csmBool loopFadeIn) => SetLoopFadeIn(loopFadeIn);

    public csmBool IsLoopFadeIn() => GetLoopFadeIn();

    public void SetMotionBehavior(MotionBehavior motionBehavior) => _motionBehavior = motionBehavior;

    public MotionBehavior GetMotionBehavior() => _motionBehavior;

    public override csmFloat32 GetDuration() => GetLoop() ? -1.0f : _duration;

    public override csmFloat32 GetLoopDuration() => _duration;

    public void SetParameterFadeInTime(CubismIdHandle parameterId, csmFloat32 value)
    {
        _parameterFadeInTimes[parameterId] = value;
    }

    public void SetParameterFadeOutTime(CubismIdHandle parameterId, csmFloat32 value)
    {
        _parameterFadeOutTimes[parameterId] = value;
    }

    public csmFloat32 GetParameterFadeInTime(CubismIdHandle parameterId)
    {
        return _parameterFadeInTimes.TryGetValue(parameterId, out var value) ? value : -1.0f;
    }

    public csmFloat32 GetParameterFadeOutTime(CubismIdHandle parameterId)
    {
        return _parameterFadeOutTimes.TryGetValue(parameterId, out var value) ? value : -1.0f;
    }

    public void SetEffectIds(csmVector<CubismIdHandle> eyeBlinkParameterIds, csmVector<CubismIdHandle> lipSyncParameterIds)
    {
        _eyeBlinkParameterIds = eyeBlinkParameterIds;
        _lipSyncParameterIds = lipSyncParameterIds;
    }

    public override csmVector<csmString> GetFiredEvent(csmFloat32 beforeCheckTimeSeconds, csmFloat32 motionTimeSeconds)
    {
        return _firedEventValues;
    }

    public override csmBool IsExistModelOpacity() => false;

    public override csmInt32 GetModelOpacityIndex() => -1;

    public CubismIdHandle GetModelOpacityId(csmInt32 index) => CubismFramework.GetIdManager().GetId(string.Empty);

    private void Parse(byte[] buffer, csmSizeInt size)
    {
        var motionJson = new CubismMotionJson(buffer, size);
        _duration = motionJson.GetMotionDuration();
        SetLoop(motionJson.IsMotionLoop());

        if (motionJson.IsExistMotionFadeInTime())
        {
            SetFadeInTime(motionJson.GetMotionFadeInTime());
        }

        if (motionJson.IsExistMotionFadeOutTime())
        {
            SetFadeOutTime(motionJson.GetMotionFadeOutTime());
        }
    }
}
