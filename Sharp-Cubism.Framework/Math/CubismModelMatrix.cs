namespace Sharp_Cubism.Framework;

public sealed class CubismModelMatrix
{
    private readonly csmFloat32 _width;
    private readonly csmFloat32 _height;

    public CubismModelMatrix(csmFloat32 width, csmFloat32 height)
    {
        _width = width;
        _height = height;
    }

    public csmFloat32 InvertTransformX(csmFloat32 value) => value;

    public csmFloat32 InvertTransformY(csmFloat32 value) => value;
}
