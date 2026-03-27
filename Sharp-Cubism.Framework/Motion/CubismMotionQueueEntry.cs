using System;

namespace Sharp_Cubism.Framework;

public sealed class CubismMotionQueueEntry
{
    internal bool AutoDelete;
    internal ACubismMotion? Motion;

    private bool _available = true;
    private bool _finished;
    private bool _started;
    private csmFloat32 _startTimeSeconds = -1.0f;
    private csmFloat32 _fadeInStartTimeSeconds;
    private csmFloat32 _endTimeSeconds = -1.0f;
    private csmFloat32 _stateTimeSeconds;
    private csmFloat32 _stateWeight;
    private csmFloat32 _lastEventCheckSeconds;
    private csmFloat32 _fadeOutSeconds;
    private bool _isTriggeredFadeOut;

    public Guid MotionQueueEntryHandle { get; } = Guid.NewGuid();

    public void SetFadeout(csmFloat32 fadeOutSeconds)
    {
        _fadeOutSeconds = fadeOutSeconds;
        _isTriggeredFadeOut = true;
    }

    public void StartFadeout(csmFloat32 fadeOutSeconds, csmFloat32 userTimeSeconds)
    {
        var newEndTimeSeconds = userTimeSeconds + fadeOutSeconds;
        _isTriggeredFadeOut = true;

        if (_endTimeSeconds < 0.0f || newEndTimeSeconds < _endTimeSeconds)
        {
            _endTimeSeconds = newEndTimeSeconds;
        }
    }

    public bool IsFinished() => _finished;

    public bool IsStarted() => _started;

    public csmFloat32 GetStartTime() => _startTimeSeconds;

    public csmFloat32 GetFadeInStartTime() => _fadeInStartTimeSeconds;

    public csmFloat32 GetEndTime() => _endTimeSeconds;

    public void SetStartTime(csmFloat32 startTime) => _startTimeSeconds = startTime;

    public void SetFadeInStartTime(csmFloat32 startTime) => _fadeInStartTimeSeconds = startTime;

    public void SetEndTime(csmFloat32 endTime) => _endTimeSeconds = endTime;

    public void IsFinished(csmBool f) => _finished = f;

    public void IsStarted(csmBool f) => _started = f;

    public bool IsAvailable() => _available;

    public void IsAvailable(csmBool v) => _available = v;

    public void SetState(csmFloat32 timeSeconds, csmFloat32 weight)
    {
        _stateTimeSeconds = timeSeconds;
        _stateWeight = weight;
    }

    public csmFloat32 GetStateTime() => _stateTimeSeconds;

    public csmFloat32 GetStateWeight() => _stateWeight;

    public csmFloat32 GetLastCheckEventTime() => _lastEventCheckSeconds;

    public void SetLastCheckEventTime(csmFloat32 checkTime) => _lastEventCheckSeconds = checkTime;

    public bool IsTriggeredFadeOut() => _isTriggeredFadeOut;

    public csmFloat32 GetFadeOutSeconds() => _fadeOutSeconds;

    public ACubismMotion? GetCubismMotion() => Motion;
}
