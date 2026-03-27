using System;

namespace Sharp_Cubism.Framework;

public sealed class CubismEyeBlink
{
    private const csmBool CloseIfZero = true;

    public enum EyeState
    {
        EyeState_First = 0,
        EyeState_Interval,
        EyeState_Closing,
        EyeState_Closed,
        EyeState_Opening
    }

    private EyeState _blinkingState;
    private csmVector<CubismIdHandle> _parameterIds = new();
    private csmFloat32 _nextBlinkingTime;
    private csmFloat32 _stateStartTimeSeconds;
    private csmFloat32 _blinkingIntervalSeconds = 4.0f;
    private csmFloat32 _closingSeconds = 0.1f;
    private csmFloat32 _closedSeconds = 0.05f;
    private csmFloat32 _openingSeconds = 0.15f;
    private csmFloat32 _userTimeSeconds;

    public static CubismEyeBlink Create(ICubismModelSetting? modelSetting = null) => new(modelSetting);

    public static void Delete(CubismEyeBlink? eyeBlink)
    {
    }

    public void SetBlinkingInterval(csmFloat32 blinkingInterval)
    {
        _blinkingIntervalSeconds = blinkingInterval;
    }

    public void SetBlinkingSettings(csmFloat32 closing, csmFloat32 closed, csmFloat32 opening)
    {
        _closingSeconds = closing;
        _closedSeconds = closed;
        _openingSeconds = opening;
    }

    public void SetParameterIds(csmVector<CubismIdHandle> parameterIds)
    {
        _parameterIds = parameterIds;
    }

    public csmVector<CubismIdHandle> GetParameterIds() => _parameterIds;

    public void UpdateParameters(CubismModel model, csmFloat32 deltaTimeSeconds)
    {
        _userTimeSeconds += deltaTimeSeconds;
        csmFloat32 parameterValue;
        var t = 0.0f;

        switch (_blinkingState)
        {
            case EyeState.EyeState_Closing:
                t = (_userTimeSeconds - _stateStartTimeSeconds) / _closingSeconds;
                if (t >= 1.0f)
                {
                    t = 1.0f;
                    _blinkingState = EyeState.EyeState_Closed;
                    _stateStartTimeSeconds = _userTimeSeconds;
                }

                parameterValue = 1.0f - t;
                break;
            case EyeState.EyeState_Closed:
                t = (_userTimeSeconds - _stateStartTimeSeconds) / _closedSeconds;
                if (t >= 1.0f)
                {
                    _blinkingState = EyeState.EyeState_Opening;
                    _stateStartTimeSeconds = _userTimeSeconds;
                }

                parameterValue = 0.0f;
                break;
            case EyeState.EyeState_Opening:
                t = (_userTimeSeconds - _stateStartTimeSeconds) / _openingSeconds;
                if (t >= 1.0f)
                {
                    t = 1.0f;
                    _blinkingState = EyeState.EyeState_Interval;
                    _nextBlinkingTime = DetermineNextBlinkingTiming();
                }

                parameterValue = t;
                break;
            case EyeState.EyeState_Interval:
                if (_nextBlinkingTime < _userTimeSeconds)
                {
                    _blinkingState = EyeState.EyeState_Closing;
                    _stateStartTimeSeconds = _userTimeSeconds;
                }

                parameterValue = 1.0f;
                break;
            case EyeState.EyeState_First:
            default:
                _blinkingState = EyeState.EyeState_Interval;
                _nextBlinkingTime = DetermineNextBlinkingTiming();
                parameterValue = 1.0f;
                break;
        }

        if (!CloseIfZero)
        {
            parameterValue = -parameterValue;
        }

        for (var i = 0; i < _parameterIds.GetSize(); ++i)
        {
            model.SetParameterValue(_parameterIds[(csmInt32)i], parameterValue);
        }
    }

    private CubismEyeBlink(ICubismModelSetting? modelSetting)
    {
        _blinkingState = EyeState.EyeState_First;
        _nextBlinkingTime = 0.0f;
        _stateStartTimeSeconds = 0.0f;
        _userTimeSeconds = 0.0f;

        if (modelSetting is null)
        {
            return;
        }

        for (var i = 0; i < modelSetting.GetEyeBlinkParameterCount(); ++i)
        {
            _parameterIds.PushBack(modelSetting.GetEyeBlinkParameterId(i));
        }
    }

    private csmFloat32 DetermineNextBlinkingTiming()
    {
        var r = (csmFloat32)Random.Shared.NextDouble();
        return _userTimeSeconds + (r * (2.0f * _blinkingIntervalSeconds - 1.0f));
    }
}
