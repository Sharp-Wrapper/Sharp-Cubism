namespace Sharp_Cubism.Framework;

public sealed class CubismMotionManager : CubismMotionQueueManager
{
    private csmInt32 _currentPriority;
    private csmInt32 _reservePriority;

    public csmInt32 GetCurrentPriority() => _currentPriority;

    public csmInt32 GetReservePriority() => _reservePriority;

    public void SetReservePriority(csmInt32 val) => _reservePriority = val;

    public Guid StartMotionPriority(ACubismMotion? motion, csmBool autoDelete, csmInt32 priority)
    {
        if (priority == _reservePriority)
        {
            _reservePriority = 0;
        }

        _currentPriority = priority;
        return StartMotion(motion, autoDelete);
    }

    public csmBool UpdateMotion(CubismModel model, csmFloat32 deltaTimeSeconds)
    {
        _userTimeSeconds += deltaTimeSeconds;
        var updated = DoUpdateMotion(model, _userTimeSeconds);
        if (IsFinished())
        {
            _currentPriority = 0;
        }

        return updated;
    }

    public csmBool ReserveMotion(csmInt32 priority)
    {
        if (priority <= _reservePriority || priority <= _currentPriority)
        {
            return false;
        }

        _reservePriority = priority;
        return true;
    }
}
