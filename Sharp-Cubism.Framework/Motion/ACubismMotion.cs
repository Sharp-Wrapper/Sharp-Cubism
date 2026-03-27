using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public abstract class ACubismMotion
{
    public delegate void BeganMotionCallback(ACubismMotion self);
    public delegate void FinishedMotionCallback(ACubismMotion self);

    protected csmFloat32 _fadeInSeconds = -1.0f;
    protected csmFloat32 _fadeOutSeconds = -1.0f;
    protected csmFloat32 _weight = 1.0f;
    protected csmFloat32 _offsetSeconds;
    protected csmBool _isLoop;
    protected csmBool _isLoopFadeIn = true;
    protected csmBool _previousLoopState;

    protected csmVector<csmString> _firedEventValues = new();

    private BeganMotionCallback? _onBeganMotion;
    private object? _onBeganMotionCustomData;
    private FinishedMotionCallback? _onFinishedMotion;
    private object? _onFinishedMotionCustomData;

    public static void Delete(ACubismMotion? motion)
    {
    }

    public void UpdateParameters(CubismModel model, CubismMotionQueueEntry motionQueueEntry, csmFloat32 userTimeSeconds)
    {
        if (!motionQueueEntry.IsAvailable() || motionQueueEntry.IsFinished())
        {
            return;
        }

        SetupMotionQueueEntry(motionQueueEntry, userTimeSeconds);

        var fadeWeight = UpdateFadeWeight(motionQueueEntry, userTimeSeconds);
        DoUpdateParameters(model, userTimeSeconds, fadeWeight, motionQueueEntry);

        if (motionQueueEntry.GetEndTime() > 0.0f && motionQueueEntry.GetEndTime() < userTimeSeconds)
        {
            motionQueueEntry.IsFinished(true);
            _onFinishedMotion?.Invoke(this);
        }
    }

    public void SetupMotionQueueEntry(CubismMotionQueueEntry motionQueueEntry, csmFloat32 userTimeSeconds)
    {
        if (!motionQueueEntry.IsAvailable() || motionQueueEntry.IsFinished() || motionQueueEntry.IsStarted())
        {
            return;
        }

        motionQueueEntry.IsStarted(true);
        motionQueueEntry.SetStartTime(userTimeSeconds - _offsetSeconds);
        motionQueueEntry.SetFadeInStartTime(userTimeSeconds);

        if (motionQueueEntry.GetEndTime() < 0.0f)
        {
            AdjustEndTime(motionQueueEntry);
        }

        _onBeganMotion?.Invoke(this);
    }

    public void SetFadeInTime(csmFloat32 fadeInSeconds) => _fadeInSeconds = fadeInSeconds;

    public void SetFadeOutTime(csmFloat32 fadeOutSeconds) => _fadeOutSeconds = fadeOutSeconds;

    public csmFloat32 GetFadeOutTime() => _fadeOutSeconds;

    public csmFloat32 GetFadeInTime() => _fadeInSeconds;

    public void SetWeight(csmFloat32 weight) => _weight = weight;

    public csmFloat32 GetWeight() => _weight;

    public virtual csmFloat32 GetDuration() => -1.0f;

    public virtual csmFloat32 GetLoopDuration() => -1.0f;

    public void SetOffsetTime(csmFloat32 offsetSeconds) => _offsetSeconds = offsetSeconds;

    public void SetLoop(csmBool loop) => _isLoop = loop;

    public csmBool GetLoop() => _isLoop;

    public void SetLoopFadeIn(csmBool loopFadeIn) => _isLoopFadeIn = loopFadeIn;

    public csmBool GetLoopFadeIn() => _isLoopFadeIn;

    public virtual csmVector<csmString> GetFiredEvent(csmFloat32 beforeCheckTimeSeconds, csmFloat32 motionTimeSeconds)
        => _firedEventValues;

    public void SetBeganMotionHandler(BeganMotionCallback onBeganMotionHandler) => _onBeganMotion = onBeganMotionHandler;

    public BeganMotionCallback? GetBeganMotionHandler() => _onBeganMotion;

    public void SetBeganMotionCustomData(object? onBeganMotionCustomData) => _onBeganMotionCustomData = onBeganMotionCustomData;

    public object? GetBeganMotionCustomData() => _onBeganMotionCustomData;

    public void SetBeganMotionHandlerAndMotionCustomData(BeganMotionCallback onBeganMotionHandler, object? onBeganMotionCustomData)
    {
        _onBeganMotion = onBeganMotionHandler;
        _onBeganMotionCustomData = onBeganMotionCustomData;
    }

    public void SetFinishedMotionHandler(FinishedMotionCallback onFinishedMotionHandler) => _onFinishedMotion = onFinishedMotionHandler;

    public FinishedMotionCallback? GetFinishedMotionHandler() => _onFinishedMotion;

    public void SetFinishedMotionCustomData(object? onFinishedMotionCustomData) => _onFinishedMotionCustomData = onFinishedMotionCustomData;

    public object? GetFinishedMotionCustomData() => _onFinishedMotionCustomData;

    public void SetFinishedMotionHandlerAndMotionCustomData(FinishedMotionCallback onFinishedMotionHandler, object? onFinishedMotionCustomData)
    {
        _onFinishedMotion = onFinishedMotionHandler;
        _onFinishedMotionCustomData = onFinishedMotionCustomData;
    }

    public virtual csmBool IsExistModelOpacity() => false;

    public virtual csmInt32 GetModelOpacityIndex() => -1;

    public virtual CubismIdHandle GetModelOpacityId(csmInt32 index) => CubismFramework.GetIdManager().GetId(string.Empty);

    public csmFloat32 UpdateFadeWeight(CubismMotionQueueEntry motionQueueEntry, csmFloat32 userTimeSeconds)
    {
        if (motionQueueEntry is null)
        {
            return -1.0f;
        }

        var fadeWeight = _weight;
        var fadeIn = _fadeInSeconds == 0.0f
            ? 1.0f
            : CubismMath.GetEasingSine((userTimeSeconds - motionQueueEntry.GetFadeInStartTime()) / _fadeInSeconds);

        var fadeOut = (_fadeOutSeconds == 0.0f || motionQueueEntry.GetEndTime() < 0.0f)
            ? 1.0f
            : CubismMath.GetEasingSine((motionQueueEntry.GetEndTime() - userTimeSeconds) / _fadeOutSeconds);

        fadeWeight *= fadeIn * fadeOut;
        motionQueueEntry.SetState(userTimeSeconds, fadeWeight);

        return fadeWeight;
    }

    protected virtual csmFloat32 GetModelOpacityValue() => 1.0f;

    protected abstract void DoUpdateParameters(CubismModel model, csmFloat32 userTimeSeconds, csmFloat32 weight, CubismMotionQueueEntry motionQueueEntry);

    protected void AdjustEndTime(CubismMotionQueueEntry motionQueueEntry)
    {
        var duration = GetDuration();
        var endTime = duration <= 0.0f ? -1.0f : motionQueueEntry.GetStartTime() + duration;
        motionQueueEntry.SetEndTime(endTime);
    }
}
