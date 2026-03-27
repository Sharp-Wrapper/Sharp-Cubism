namespace Sharp_Cubism.Framework;

public sealed class CubismPhysics
{
    public struct Options
    {
        public CubismVector2 Gravity;
        public CubismVector2 Wind;
    }

    public sealed class PhysicsOutput
    {
        public csmVector<csmFloat32> Outputs { get; } = new();
    }

    private Options _options;
    private csmBool _isJsonValid;

    public static CubismPhysics? Create(byte[] buffer, csmSizeInt size)
    {
        var physics = new CubismPhysics();
        physics.Parse(buffer, size);
        return physics._isJsonValid ? physics : null;
    }

    public static void Delete(CubismPhysics? physics)
    {
    }

    public void Reset()
    {
    }

    public void Stabilization(CubismModel model)
    {
    }

    public void Evaluate(CubismModel model, csmFloat32 deltaTimeSeconds)
    {
    }

    public void SetOptions(Options options) => _options = options;

    public Options GetOptions() => _options;

    private void Parse(byte[] buffer, csmSizeInt size)
    {
        _isJsonValid = buffer is { Length: > 0 } && size > 0;
    }
}
