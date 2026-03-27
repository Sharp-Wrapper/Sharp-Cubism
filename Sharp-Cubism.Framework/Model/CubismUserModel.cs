using Sharp_Cubism.Framework.Rendering;

namespace Sharp_Cubism.Framework;

public class CubismUserModel
{
    private CubismMoc? _moc;
    private CubismModel? _model;
    private CubismMotionManager _motionManager;
    private CubismExpressionMotionManager _expressionManager;
    private CubismEyeBlink? _eyeBlink;
    private CubismBreath? _breath;
    private CubismModelMatrix? _modelMatrix;
    private CubismPose? _pose;
    private CubismTargetPoint _dragManager;
    private CubismPhysics? _physics;
    private CubismModelUserData? _modelUserData;
    private csmBool _initialized;
    private csmBool _updating;
    private csmFloat32 _opacity = 1.0f;
    private csmBool _lipSync = true;
    private csmFloat32 _lastLipSyncValue;
    private csmFloat32 _dragX;
    private csmFloat32 _dragY;
    private csmFloat32 _accelerationX;
    private csmFloat32 _accelerationY;
    private csmFloat32 _accelerationZ;
    private csmBool _mocConsistency;
    private csmBool _motionConsistency;
    private csmBool _debugMode;
    private CubismRenderer? _renderer;

    public CubismUserModel()
    {
        _motionManager = new CubismMotionManager();
        _expressionManager = new CubismExpressionMotionManager();
        _dragManager = new CubismTargetPoint();
    }

    public virtual csmBool IsInitialized() => _initialized;

    public virtual void IsInitialized(csmBool v) => _initialized = v;

    public virtual csmBool IsUpdating() => _updating;

    public virtual void IsUpdating(csmBool v) => _updating = v;

    public virtual void SetDragging(csmFloat32 x, csmFloat32 y)
    {
        _dragX = x;
        _dragY = y;
        _dragManager.Set(x, y);
    }

    public virtual void SetAcceleration(csmFloat32 x, csmFloat32 y, csmFloat32 z)
    {
        _accelerationX = x;
        _accelerationY = y;
        _accelerationZ = z;
    }

    public CubismModelMatrix? GetModelMatrix() => _modelMatrix;

    public virtual void SetOpacity(csmFloat32 a) => _opacity = a;

    public virtual csmFloat32 GetOpacity() => _opacity;

    public virtual void LoadModel(byte[] buffer, csmSizeInt size, csmBool shouldCheckMocConsistency = false)
    {
        _moc = CubismMoc.Create(buffer, size, shouldCheckMocConsistency);
        _model = _moc?.CreateModel();
        _model?.SaveParameters();

        if (_model is not null)
        {
            _modelMatrix = new CubismModelMatrix(_model.GetCanvasWidth(), _model.GetCanvasHeight());
        }
    }

    public virtual ACubismMotion? LoadMotion(byte[] buffer, csmSizeInt size, string name,
        ACubismMotion.FinishedMotionCallback? onFinishedMotionHandler = null, ACubismMotion.BeganMotionCallback? onBeganMotionHandler = null,
        ICubismModelSetting? modelSetting = null, string? group = null, csmInt32 index = -1, csmBool shouldCheckMotionConsistency = false)
    {
        if (buffer is null)
        {
            return null;
        }

        return CubismMotion.Create(buffer, size, onFinishedMotionHandler, onBeganMotionHandler, shouldCheckMotionConsistency);
    }

    public virtual ACubismMotion? LoadExpression(byte[] buffer, csmSizeInt size, string name)
    {
        if (buffer is null)
        {
            return null;
        }

        return CubismExpressionMotion.Create(buffer, size);
    }

    public virtual void LoadPose(byte[] buffer, csmSizeInt size)
    {
        _pose = CubismPose.Create(buffer, size);
    }

    public virtual void LoadPhysics(byte[] buffer, csmSizeInt size)
    {
        _physics = CubismPhysics.Create(buffer, size);
    }

    public virtual void LoadUserData(byte[] buffer, csmSizeInt size)
    {
        _modelUserData = CubismModelUserData.Create(buffer, size);
    }

    public virtual csmBool IsHit(CubismIdHandle drawableId, csmFloat32 pointX, csmFloat32 pointY)
    {
        if (_model is null || _modelMatrix is null)
        {
            return false;
        }

        var drawIndex = _model.GetDrawableIndex(drawableId);
        if (drawIndex < 0)
        {
            return false;
        }

        var count = _model.GetDrawableVertexCount(drawIndex);
        var vertices = _model.GetDrawableVertices(drawIndex);
        if (vertices.Length < 2)
        {
            return false;
        }

        var left = vertices[0];
        var right = vertices[0];
        var top = vertices[1];
        var bottom = vertices[1];

        for (var j = 1; j < count; ++j)
        {
            var x = vertices[0];
            var y = vertices[1];

            if (x < left) left = x;
            if (x > right) right = x;
            if (y < top) top = y;
            if (y > bottom) bottom = y;
        }

        var tx = _modelMatrix.InvertTransformX(pointX);
        var ty = _modelMatrix.InvertTransformY(pointY);
        return left <= tx && tx <= right && top <= ty && ty <= bottom;
    }

    public CubismModel? GetModel() => _model;

    public T? GetRenderer<T>() where T : CubismRenderer => _renderer as T;

    public void CreateRenderer(csmInt32 maskBufferCount = 1)
    {
        _renderer ??= null;
        _renderer?.Initialize(_model!, maskBufferCount);
    }

    public void DeleteRenderer()
    {
        _renderer?.Dispose();
        _renderer = null;
    }
}
