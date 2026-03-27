using System;
using System.Collections.Generic;

namespace Sharp_Cubism.Framework;

public class CubismModel
{
    private readonly Dictionary<CubismIdHandle, csmInt32> _parameterIndices = new();
    private readonly Dictionary<CubismIdHandle, csmInt32> _partIndices = new();
    private readonly Dictionary<csmInt32, csmFloat32> _parameterValues = new();
    private readonly Dictionary<csmInt32, csmFloat32> _partOpacities = new();
    private csmInt32 _nextParameterIndex;
    private csmInt32 _nextPartIndex;

    public csmInt32 GetParameterIndex(CubismIdHandle id)
    {
        if (!_parameterIndices.TryGetValue(id, out var index))
        {
            index = _nextParameterIndex++;
            _parameterIndices[id] = index;
        }

        return index;
    }

    public csmInt32 GetPartIndex(CubismIdHandle id)
    {
        if (!_partIndices.TryGetValue(id, out var index))
        {
            index = _nextPartIndex++;
            _partIndices[id] = index;
        }

        return index;
    }

    public void SetParameterValue(CubismIdHandle id, csmFloat32 value)
    {
        var index = GetParameterIndex(id);
        _parameterValues[index] = value;
    }

    public void SetParameterValue(CubismIdHandle id, csmFloat32 value, csmFloat32 weight)
    {
        var index = GetParameterIndex(id);
        var current = GetParameterValue(index);
        _parameterValues[index] = current + (value - current) * weight;
    }

    public void SetParameterValue(csmInt32 index, csmFloat32 value)
    {
        _parameterValues[index] = value;
    }

    public csmFloat32 GetParameterValue(csmInt32 index)
    {
        return _parameterValues.TryGetValue(index, out var value) ? value : 0.0f;
    }

    public void AddParameterValue(CubismIdHandle id, csmFloat32 value, csmFloat32 weight)
    {
        var index = GetParameterIndex(id);
        var current = GetParameterValue(index);
        _parameterValues[index] = current + value * weight;
    }

    public void MultiplyParameterValue(CubismIdHandle id, csmFloat32 value, csmFloat32 weight)
    {
        var index = GetParameterIndex(id);
        var current = GetParameterValue(index);
        var target = current * value;
        _parameterValues[index] = current + (target - current) * weight;
    }

    public csmFloat32 GetParameterValue(CubismIdHandle id)
    {
        return GetParameterValue(GetParameterIndex(id));
    }

    public void SaveParameters()
    {
    }

    public csmFloat32 GetCanvasWidthPixel() => 0.0f;

    public csmFloat32 GetCanvasHeightPixel() => 0.0f;

    public csmFloat32 GetPixelsPerUnit() => 1.0f;

    public csmFloat32 GetCanvasWidth() => 0.0f;

    public csmFloat32 GetCanvasHeight() => 0.0f;

    public csmInt32 GetDrawableIndex(CubismIdHandle drawableId) => -1;

    public csmInt32 GetDrawableVertexCount(csmInt32 drawableIndex) => 0;

    public csmFloat32[] GetDrawableVertices(csmInt32 drawableIndex) => Array.Empty<csmFloat32>();

    public void SetPartOpacity(csmInt32 index, csmFloat32 opacity)
    {
        _partOpacities[index] = opacity;
    }

    public csmFloat32 GetPartOpacity(csmInt32 index)
    {
        return _partOpacities.TryGetValue(index, out var value) ? value : 0.0f;
    }
}
