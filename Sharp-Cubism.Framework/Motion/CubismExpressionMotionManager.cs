using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public sealed class CubismExpressionMotionManager : CubismMotionQueueManager
{
    public struct ExpressionParameterValue
    {
        public CubismIdHandle ParameterId;
        public csmFloat32 AdditiveValue;
        public csmFloat32 MultiplyValue;
        public csmFloat32 OverwriteValue;
    }

    private readonly csmVector<ExpressionParameterValue> _expressionParameterValues = new();
    private readonly csmVector<csmFloat32> _fadeWeights = new();
    private csmInt32 _currentPriority;
    private csmInt32 _reservePriority;

    public csmInt32 GetCurrentPriority() => _currentPriority;

    public csmInt32 GetReservePriority() => _reservePriority;

    public void SetReservePriority(csmInt32 priority) => _reservePriority = priority;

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
        var updated = false;
        var motions = GetCubismMotionQueueEntries();

        while (_fadeWeights.GetSize() < motions.GetSize())
        {
            _fadeWeights.PushBack(0.0f);
        }

        var expressionWeight = 0.0f;
        var expressionIndex = 0;

        for (var i = 0; i < (csmInt32)motions.GetSize();)
        {
            var motionQueueEntry = motions[(csmInt32)i];
            if (motionQueueEntry is null)
            {
                motions.Remove((csmInt32)i);
                continue;
            }

            var expressionMotion = motionQueueEntry.GetCubismMotion() as CubismExpressionMotion;
            if (expressionMotion is null)
            {
                motions.Remove((csmInt32)i);
                continue;
            }

            var expressionParameters = expressionMotion.GetExpressionParameters();
            if (motionQueueEntry.IsAvailable())
            {
                for (var p = 0; p < (csmInt32)expressionParameters.GetSize(); ++p)
                {
                    var param = expressionParameters[(csmInt32)p];
                    if (param.ParameterId is null)
                    {
                        continue;
                    }

                    var index = -1;
                    for (var j = 0; j < (csmInt32)_expressionParameterValues.GetSize(); ++j)
                    {
                        if (_expressionParameterValues[(csmInt32)j].ParameterId == param.ParameterId)
                        {
                            index = j;
                            break;
                        }
                    }

                    if (index >= 0)
                    {
                        continue;
                    }

                    var item = new ExpressionParameterValue
                    {
                        ParameterId = param.ParameterId,
                        AdditiveValue = CubismExpressionMotion.DefaultAdditiveValue,
                        MultiplyValue = CubismExpressionMotion.DefaultMultiplyValue,
                        OverwriteValue = model.GetParameterValue(param.ParameterId)
                    };

                    _expressionParameterValues.PushBack(item);
                }
            }

            expressionMotion.SetupMotionQueueEntry(motionQueueEntry, _userTimeSeconds);
            SetFadeWeight(expressionIndex, expressionMotion.UpdateFadeWeight(motionQueueEntry, _userTimeSeconds));
            expressionMotion.CalculateExpressionParameters(model, _userTimeSeconds, motionQueueEntry, _expressionParameterValues, expressionIndex, GetFadeWeight(expressionIndex));

            expressionWeight += expressionMotion.GetFadeInTime() == 0.0f
                ? 1.0f
                : CubismMath.GetEasingSine((_userTimeSeconds - motionQueueEntry.GetFadeInStartTime()) / expressionMotion.GetFadeInTime());

            updated = true;

            if (motionQueueEntry.IsTriggeredFadeOut())
            {
                motionQueueEntry.StartFadeout(motionQueueEntry.GetFadeOutSeconds(), _userTimeSeconds);
            }

            i++;
            expressionIndex++;
        }

        if (motions.GetSize() > 1)
        {
            var latestFadeWeight = GetFadeWeight((csmInt32)_fadeWeights.GetSize() - 1);
            if (latestFadeWeight >= 1.0f)
            {
                for (var i = (csmInt32)motions.GetSize() - 2; i >= 0; i--)
                {
                    motions.Remove(i);
                    _fadeWeights.Remove(i);
                }
            }
        }

        if (expressionWeight > 1.0f)
        {
            expressionWeight = 1.0f;
        }

        for (var i = 0; i < (csmInt32)_expressionParameterValues.GetSize(); ++i)
        {
            var value = _expressionParameterValues[(csmInt32)i];
            model.SetParameterValue(value.ParameterId, (value.OverwriteValue + value.AdditiveValue) * value.MultiplyValue, expressionWeight);

            value.AdditiveValue = CubismExpressionMotion.DefaultAdditiveValue;
            value.MultiplyValue = CubismExpressionMotion.DefaultMultiplyValue;
            _expressionParameterValues[(csmInt32)i] = value;
        }

        return updated;
    }

    public csmFloat32 GetFadeWeight(csmInt32 index)
    {
        return index < 0 || index >= _fadeWeights.GetSize() ? 0.0f : _fadeWeights[index];
    }

    private void SetFadeWeight(csmInt32 index, csmFloat32 expressionFadeWeight)
    {
        while (_fadeWeights.GetSize() <= index)
        {
            _fadeWeights.PushBack(0.0f);
        }

        _fadeWeights[index] = expressionFadeWeight;
    }
}
