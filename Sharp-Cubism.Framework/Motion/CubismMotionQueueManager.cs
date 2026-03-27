using System;

namespace Sharp_Cubism.Framework;

public delegate void CubismMotionEventFunction(CubismMotionQueueManager caller, csmString eventValue, object? customData);

public class CubismMotionQueueManager
{
    public static readonly Guid InvalidMotionQueueEntryHandleValue = Guid.Empty;

    protected csmFloat32 _userTimeSeconds;

    private readonly csmVector<CubismMotionQueueEntry> _motions = new();
    private CubismMotionEventFunction? _eventCallback;
    private object? _eventCustomData;

    public Guid StartMotion(ACubismMotion? motion, csmBool autoDelete)
    {
        if (motion is null)
        {
            return InvalidMotionQueueEntryHandleValue;
        }

        for (var i = 0; i < _motions.GetSize(); ++i)
        {
            var entry = _motions[(csmInt32)i];
            if (entry?.Motion is null)
            {
                continue;
            }

            entry.SetFadeout(entry.Motion.GetFadeOutTime());
        }

        var motionQueueEntry = new CubismMotionQueueEntry
        {
            AutoDelete = autoDelete,
            Motion = motion
        };

        _motions.PushBack(motionQueueEntry, false);
        return motionQueueEntry.MotionQueueEntryHandle;
    }

    public Guid StartMotion(ACubismMotion? motion, csmBool autoDelete, csmFloat32 userTimeSeconds)
    {
        return StartMotion(motion, autoDelete);
    }

    public csmBool IsFinished()
    {
        for (var i = 0; i < _motions.GetSize();)
        {
            var entry = _motions[(csmInt32)i];
            if (entry is null)
            {
                _motions.Remove((csmInt32)i);
                continue;
            }

            if (!entry.IsFinished())
            {
                return false;
            }

            _motions.Remove((csmInt32)i);
        }

        return true;
    }

    public csmBool IsFinished(Guid motionQueueEntryNumber)
    {
        var entry = GetCubismMotionQueueEntry(motionQueueEntryNumber);
        return entry is null || entry.IsFinished();
    }

    public void StopAllMotions()
    {
        for (var i = 0; i < _motions.GetSize(); ++i)
        {
            _motions[(csmInt32)i].IsFinished(true);
        }
    }

    public CubismMotionQueueEntry? GetCubismMotionQueueEntry(Guid motionQueueEntryNumber)
    {
        if (motionQueueEntryNumber == InvalidMotionQueueEntryHandleValue)
        {
            return null;
        }

        for (var i = 0; i < _motions.GetSize(); ++i)
        {
            var motionQueueEntry = _motions[(csmInt32)i];
            if (motionQueueEntry.MotionQueueEntryHandle == motionQueueEntryNumber)
            {
                return motionQueueEntry;
            }
        }

        return null;
    }

    public csmVector<CubismMotionQueueEntry> GetCubismMotionQueueEntries() => _motions;

    public void SetEventCallback(CubismMotionEventFunction callback, object? customData = null)
    {
        _eventCallback = callback;
        _eventCustomData = customData;
    }

    protected virtual csmBool DoUpdateMotion(CubismModel model, csmFloat32 userTimeSeconds)
    {
        var updated = false;

        for (var i = 0; i < _motions.GetSize();)
        {
            var motionQueueEntry = _motions[(csmInt32)i];
            if (motionQueueEntry is null)
            {
                _motions.Remove((csmInt32)i);
                continue;
            }

            var motion = motionQueueEntry.Motion;
            if (motion is null)
            {
                _motions.Remove((csmInt32)i);
                continue;
            }

            motion.UpdateParameters(model, motionQueueEntry, userTimeSeconds);
            updated = true;

            if (_eventCallback is not null)
            {
                var firedList = motion.GetFiredEvent(
                    motionQueueEntry.GetLastCheckEventTime() - motionQueueEntry.GetStartTime(),
                    userTimeSeconds - motionQueueEntry.GetStartTime());

                for (var eventIndex = 0; eventIndex < firedList.GetSize(); ++eventIndex)
                {
                    _eventCallback(this, firedList[(csmInt32)eventIndex], _eventCustomData);
                }
            }

            motionQueueEntry.SetLastCheckEventTime(userTimeSeconds);

            if (motionQueueEntry.IsFinished())
            {
                if (motionQueueEntry.AutoDelete)
                {
                    ACubismMotion.Delete(motionQueueEntry.Motion);
                }

                _motions.Remove((csmInt32)i);
                continue;
            }

            if (motionQueueEntry.IsTriggeredFadeOut())
            {
                motionQueueEntry.StartFadeout(motionQueueEntry.GetFadeOutSeconds(), userTimeSeconds);
            }

            i++;
        }

        return updated;
    }
}
