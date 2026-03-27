using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public sealed class CubismExpressionMotion : ACubismMotion
{
    public enum ExpressionBlendType
    {
        Additive = 0,
        Multiply = 1,
        Overwrite = 2
    }

    public struct ExpressionParameter
    {
        public CubismIdHandle ParameterId;
        public ExpressionBlendType BlendType;
        public csmFloat32 Value;
    }

    public static readonly csmFloat32 DefaultAdditiveValue = 0.0f;
    public static readonly csmFloat32 DefaultMultiplyValue = 1.0f;

    private const string ExpressionKeyFadeIn = "FadeInTime";
    private const string ExpressionKeyFadeOut = "FadeOutTime";
    private const string ExpressionKeyParameters = "Parameters";
    private const string ExpressionKeyId = "Id";
    private const string ExpressionKeyValue = "Value";
    private const string ExpressionKeyBlend = "Blend";
    private const string BlendValueAdd = "Add";
    private const string BlendValueMultiply = "Multiply";
    private const string BlendValueOverwrite = "Overwrite";
    private const csmFloat32 DefaultFadeTime = 1.0f;

    private readonly csmVector<ExpressionParameter> _parameters = new();
    private csmFloat32 _fadeWeight;

    public static CubismExpressionMotion Create(byte[] buffer, csmSizeInt size)
    {
        var expression = new CubismExpressionMotion();
        expression.Parse(buffer, size);
        return expression;
    }

    protected override void DoUpdateParameters(CubismModel model, csmFloat32 userTimeSeconds, csmFloat32 weight, CubismMotionQueueEntry motionQueueEntry)
    {
        for (var i = 0; i < (csmInt32)_parameters.GetSize(); ++i)
        {
            var parameter = _parameters[(csmInt32)i];
            switch (parameter.BlendType)
            {
                case ExpressionBlendType.Additive:
                    model.AddParameterValue(parameter.ParameterId, parameter.Value, weight);
                    break;
                case ExpressionBlendType.Multiply:
                    model.MultiplyParameterValue(parameter.ParameterId, parameter.Value, weight);
                    break;
                case ExpressionBlendType.Overwrite:
                    model.SetParameterValue(parameter.ParameterId, parameter.Value, weight);
                    break;
            }
        }
    }

    public void CalculateExpressionParameters(CubismModel model, csmFloat32 userTimeSeconds, CubismMotionQueueEntry motionQueueEntry,
        csmVector<CubismExpressionMotionManager.ExpressionParameterValue> expressionParameterValues, csmInt32 expressionIndex, csmFloat32 fadeWeight)
    {
        if (motionQueueEntry is null || expressionParameterValues is null || !motionQueueEntry.IsAvailable())
        {
            return;
        }

        _fadeWeight = UpdateFadeWeight(motionQueueEntry, userTimeSeconds);

        for (var i = 0; i < (csmInt32)expressionParameterValues.GetSize(); ++i)
        {
            var expressionParameterValue = expressionParameterValues[(csmInt32)i];
            if (expressionParameterValue.ParameterId is null)
            {
                continue;
            }

            var currentParameterValue = model.GetParameterValue(expressionParameterValue.ParameterId);
            expressionParameterValue.OverwriteValue = currentParameterValue;
            expressionParameterValues[(csmInt32)i] = expressionParameterValue;

            var expressionParameters = GetExpressionParameters();
            var parameterIndex = -1;
            for (var j = 0; j < (csmInt32)expressionParameters.GetSize(); ++j)
            {
                if (expressionParameterValue.ParameterId == expressionParameters[(csmInt32)j].ParameterId)
                {
                    parameterIndex = j;
                    break;
                }
            }

            if (parameterIndex < 0)
            {
                if (expressionIndex == 0)
                {
                    expressionParameterValue.AdditiveValue = DefaultAdditiveValue;
                    expressionParameterValue.MultiplyValue = DefaultMultiplyValue;
                    expressionParameterValue.OverwriteValue = currentParameterValue;
                }
                else
                {
                    expressionParameterValue.AdditiveValue = CalculateValue(expressionParameterValue.AdditiveValue, DefaultAdditiveValue, fadeWeight);
                    expressionParameterValue.MultiplyValue = CalculateValue(expressionParameterValue.MultiplyValue, DefaultMultiplyValue, fadeWeight);
                    expressionParameterValue.OverwriteValue = CalculateValue(expressionParameterValue.OverwriteValue, currentParameterValue, fadeWeight);
                }

                expressionParameterValues[(csmInt32)i] = expressionParameterValue;
                continue;
            }

            var value = expressionParameters[(csmInt32)parameterIndex].Value;
            csmFloat32 newAdditiveValue;
            csmFloat32 newMultiplyValue;
            csmFloat32 newSetValue;
            switch (expressionParameters[(csmInt32)parameterIndex].BlendType)
            {
                case ExpressionBlendType.Additive:
                    newAdditiveValue = value;
                    newMultiplyValue = DefaultMultiplyValue;
                    newSetValue = currentParameterValue;
                    break;
                case ExpressionBlendType.Multiply:
                    newAdditiveValue = DefaultAdditiveValue;
                    newMultiplyValue = value;
                    newSetValue = currentParameterValue;
                    break;
                case ExpressionBlendType.Overwrite:
                    newAdditiveValue = DefaultAdditiveValue;
                    newMultiplyValue = DefaultMultiplyValue;
                    newSetValue = value;
                    break;
                default:
                    continue;
            }

            if (expressionIndex == 0)
            {
                expressionParameterValue.AdditiveValue = newAdditiveValue;
                expressionParameterValue.MultiplyValue = newMultiplyValue;
                expressionParameterValue.OverwriteValue = newSetValue;
            }
            else
            {
                expressionParameterValue.AdditiveValue = (expressionParameterValue.AdditiveValue * (1.0f - fadeWeight)) + newAdditiveValue * fadeWeight;
                expressionParameterValue.MultiplyValue = (expressionParameterValue.MultiplyValue * (1.0f - fadeWeight)) + newMultiplyValue * fadeWeight;
                expressionParameterValue.OverwriteValue = (expressionParameterValue.OverwriteValue * (1.0f - fadeWeight)) + newSetValue * fadeWeight;
            }

            expressionParameterValues[(csmInt32)i] = expressionParameterValue;
        }
    }

    public csmVector<ExpressionParameter> GetExpressionParameters() => _parameters;

    public csmFloat32 GetFadeWeight() => _fadeWeight;

    private void Parse(byte[] buffer, csmSizeInt size)
    {
        var json = CubismJson.Create(buffer, size);
        if (json is null)
        {
            return;
        }

        var root = json.GetRoot();
        SetFadeInTime(root[ExpressionKeyFadeIn].ToFloat(DefaultFadeTime));
        SetFadeOutTime(root[ExpressionKeyFadeOut].ToFloat(DefaultFadeTime));

        var parameterArray = root[ExpressionKeyParameters];
        var parameterCount = parameterArray.GetSize();
        for (var i = 0; i < parameterCount; ++i)
        {
            var param = parameterArray[i];
            var parameter = new ExpressionParameter
            {
                ParameterId = CubismFramework.GetIdManager().GetId(param[ExpressionKeyId].GetRawString()),
                Value = param[ExpressionKeyValue].ToFloat(0.0f)
            };

            var blend = param[ExpressionKeyBlend].GetRawString();
            parameter.BlendType = blend switch
            {
                BlendValueAdd => ExpressionBlendType.Additive,
                BlendValueMultiply => ExpressionBlendType.Multiply,
                BlendValueOverwrite => ExpressionBlendType.Overwrite,
                _ => ExpressionBlendType.Additive
            };

            _parameters.PushBack(parameter);
        }

        CubismJson.Delete(json);
    }

    private static csmFloat32 CalculateValue(csmFloat32 source, csmFloat32 destination, csmFloat32 fadeWeight)
    {
        return source + (destination - source) * fadeWeight;
    }
}
