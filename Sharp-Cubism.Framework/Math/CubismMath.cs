using System;

namespace Sharp_Cubism.Framework;

public static class CubismMath
{
    public const csmFloat32 Pi = (csmFloat32)Math.PI;

    public static csmFloat32 GetEasingSine(csmFloat32 value)
    {
        if (value < 0.0f)
        {
            return 0.0f;
        }

        if (value > 1.0f)
        {
            return 1.0f;
        }

        return 0.5f - 0.5f * MathF.Cos(value * Pi);
    }
}
