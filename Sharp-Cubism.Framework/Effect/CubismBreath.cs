using System;

namespace Sharp_Cubism.Framework;

public sealed class CubismBreath
{
    public struct BreathParameterData
    {
        public BreathParameterData(CubismIdHandle parameterId, csmFloat32 offset, csmFloat32 peak, csmFloat32 cycle, csmFloat32 weight)
        {
            ParameterId = parameterId;
            Offset = offset;
            Peak = peak;
            Cycle = cycle;
            Weight = weight;
        }

        public CubismIdHandle ParameterId;
        public csmFloat32 Offset;
        public csmFloat32 Peak;
        public csmFloat32 Cycle;
        public csmFloat32 Weight;
    }

    private csmVector<BreathParameterData> _breathParameters = new();
    private csmFloat32 _currentTime;

    public static CubismBreath Create() => new();

    public static void Delete(CubismBreath? instance)
    {
    }

    public void SetParameters(csmVector<BreathParameterData> breathParameters)
    {
        _breathParameters = breathParameters;
    }

    public csmVector<BreathParameterData> GetParameters() => _breathParameters;

    public void UpdateParameters(CubismModel model, csmFloat32 deltaTimeSeconds)
    {
        _currentTime += deltaTimeSeconds;

        var t = _currentTime * 2.0f * CubismMath.Pi;

        for (var i = 0; i < _breathParameters.GetSize(); ++i)
        {
            var data = _breathParameters[(csmInt32)i];
            var value = data.Offset + (data.Peak * MathF.Sin(t / data.Cycle));
            model.AddParameterValue(data.ParameterId, value, data.Weight);
        }
    }
}
