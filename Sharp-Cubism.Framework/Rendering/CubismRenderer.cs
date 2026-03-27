using Sharp_Cubism.Framework;

namespace Sharp_Cubism.Framework.Rendering;

public abstract class CubismRenderer
{
    public enum CubismBlendMode
    {
        CubismBlendMode_Normal = 0,
        CubismBlendMode_Additive = 1,
        CubismBlendMode_Multiplicative = 2,
        CubismBlendMode_Mask = 3
    }

    public struct CubismTextureColor
    {
        public CubismTextureColor(csmFloat32 r, csmFloat32 g, csmFloat32 b, csmFloat32 a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public csmFloat32 R;
        public csmFloat32 G;
        public csmFloat32 B;
        public csmFloat32 A;
    }

    private CubismMatrix44 _mvpMatrix4x4 = new();
    private CubismTextureColor _modelColor = new(1.0f, 1.0f, 1.0f, 1.0f);
    private csmBool _isCulling;
    private csmBool _isPremultipliedAlpha;
    private csmFloat32 _anisotropy;
    private CubismModel? _model;
    private csmBool _useHighPrecisionMask;

    public static CubismRenderer? Create() => null;

    public static void Delete(CubismRenderer? renderer)
    {
    }

    public static void StaticRelease()
    {
    }

    public virtual void Initialize(CubismModel model)
    {
        _model = model;
    }

    public virtual void Initialize(CubismModel model, csmInt32 maskBufferCount)
    {
        _model = model;
    }

    public void DrawModel()
    {
        if (_model is null)
        {
            return;
        }

        SaveProfile();
        DoDrawModel();
        RestoreProfile();
    }

    public void SetMvpMatrix(CubismMatrix44 matrix4x4)
    {
        _mvpMatrix4x4 = matrix4x4;
    }

    public CubismMatrix44 GetMvpMatrix() => _mvpMatrix4x4;

    public void SetModelColor(csmFloat32 red, csmFloat32 green, csmFloat32 blue, csmFloat32 alpha)
    {
        _modelColor = new CubismTextureColor(red, green, blue, alpha);
    }

    public CubismTextureColor GetModelColor() => _modelColor;

    public CubismTextureColor GetModelColorWithOpacity(csmFloat32 opacity)
    {
        return new CubismTextureColor(_modelColor.R, _modelColor.G, _modelColor.B, _modelColor.A * opacity);
    }

    public void IsPremultipliedAlpha(csmBool enable) => _isPremultipliedAlpha = enable;

    public csmBool IsPremultipliedAlpha() => _isPremultipliedAlpha;

    public void IsCulling(csmBool culling) => _isCulling = culling;

    public csmBool IsCulling() => _isCulling;

    public void SetAnisotropy(csmFloat32 anisotropy) => _anisotropy = anisotropy;

    public csmFloat32 GetAnisotropy() => _anisotropy;

    public CubismModel? GetModel() => _model;

    public void UseHighPrecisionMask(csmBool high) => _useHighPrecisionMask = high;

    public csmBool IsUsingHighPrecisionMask() => _useHighPrecisionMask;

    public virtual void Dispose()
    {
    }

    protected abstract void DoDrawModel();

    protected abstract void SaveProfile();

    protected abstract void RestoreProfile();
}
