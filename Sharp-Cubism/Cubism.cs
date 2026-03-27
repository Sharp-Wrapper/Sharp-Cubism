using System;
using System.Runtime.InteropServices;

namespace Sharp_Cubism
{
    public partial struct csmMoc
    {
    }

    public partial struct csmModel
    {
    }

    public partial struct csmVector2
    {
        public float X;

        public float Y;
    }

    public partial struct csmVector4
    {
        public float X;

        public float Y;

        public float Z;

        public float W;
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void csmLogFunction([NativeTypeName("const char *")] sbyte* message);

    public static unsafe partial class CubismCore
    {
        public const int csmAlignofMoc = 64;
        public const int csmAlignofModel = 16;

        public const int csmBlendAdditive = 1 << 0;
        public const int csmBlendMultiplicative = 1 << 1;
        public const int csmIsDoubleSided = 1 << 2;
        public const int csmIsInvertedMask = 1 << 3;

        public const int csmIsVisible = 1 << 0;
        public const int csmVisibilityDidChange = 1 << 1;
        public const int csmOpacityDidChange = 1 << 2;
        public const int csmDrawOrderDidChange = 1 << 3;
        public const int csmRenderOrderDidChange = 1 << 4;
        public const int csmVertexPositionsDidChange = 1 << 5;
        public const int csmBlendColorDidChange = 1 << 6;

        public const int csmMocVersion_Unknown = 0;
        public const int csmMocVersion_30 = 1;
        public const int csmMocVersion_33 = 2;
        public const int csmMocVersion_40 = 3;
        public const int csmMocVersion_42 = 4;
        public const int csmMocVersion_50 = 5;

        public const int csmParameterType_Normal = 0;
        public const int csmParameterType_BlendShape = 1;

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("csmVersion")]
        public static extern uint csmGetVersion();

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("csmMocVersion")]
        public static extern uint csmGetLatestMocVersion();

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("csmMocVersion")]
        public static extern uint csmGetMocVersion([NativeTypeName("const void *")] void* address, [NativeTypeName("const unsigned int")] uint size);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int csmHasMocConsistency(void* address, [NativeTypeName("const unsigned int")] uint size);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("csmLogFunction")]
        public static extern IntPtr csmGetLogFunction();

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void csmSetLogFunction([NativeTypeName("csmLogFunction")] IntPtr handler);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern csmMoc* csmReviveMocInPlace(void* address, [NativeTypeName("const unsigned int")] uint size);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("unsigned int")]
        public static extern uint csmGetSizeofModel([NativeTypeName("const csmMoc *")] csmMoc* moc);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern csmModel* csmInitializeModelInPlace([NativeTypeName("const csmMoc *")] csmMoc* moc, void* address, [NativeTypeName("const unsigned int")] uint size);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void csmUpdateModel(csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void csmReadCanvasInfo([NativeTypeName("const csmModel *")] csmModel* model, csmVector2* outSizeInPixels, csmVector2* outOriginInPixels, float* outPixelsPerUnit);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int csmGetParameterCount([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char **")]
        public static extern sbyte** csmGetParameterIds([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const csmParameterType *")]
        public static extern int* csmGetParameterTypes([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const float *")]
        public static extern float* csmGetParameterMinimumValues([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const float *")]
        public static extern float* csmGetParameterMaximumValues([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const float *")]
        public static extern float* csmGetParameterDefaultValues([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float* csmGetParameterValues(csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetParameterRepeats([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetParameterKeyCounts([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const float **")]
        public static extern float** csmGetParameterKeyValues([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int csmGetPartCount([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char **")]
        public static extern sbyte** csmGetPartIds([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float* csmGetPartOpacities(csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetPartParentPartIndices([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int csmGetDrawableCount([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char **")]
        public static extern sbyte** csmGetDrawableIds([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const csmFlags *")]
        public static extern byte* csmGetDrawableConstantFlags([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const csmFlags *")]
        public static extern byte* csmGetDrawableDynamicFlags([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetDrawableTextureIndices([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetDrawableDrawOrders([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetDrawableRenderOrders([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const float *")]
        public static extern float* csmGetDrawableOpacities([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetDrawableMaskCounts([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int **")]
        public static extern int** csmGetDrawableMasks([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetDrawableVertexCounts([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const csmVector2 **")]
        public static extern csmVector2** csmGetDrawableVertexPositions([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const csmVector2 **")]
        public static extern csmVector2** csmGetDrawableVertexUvs([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetDrawableIndexCounts([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const unsigned short **")]
        public static extern ushort** csmGetDrawableIndices([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const csmVector4 *")]
        public static extern csmVector4* csmGetDrawableMultiplyColors([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const csmVector4 *")]
        public static extern csmVector4* csmGetDrawableScreenColors([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const int *")]
        public static extern int* csmGetDrawableParentPartIndices([NativeTypeName("const csmModel *")] csmModel* model);

        [DllImport("Live2DCubismCore", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void csmResetDrawableDynamicFlags(csmModel* model);
    }
}
