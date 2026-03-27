namespace Sharp_Cubism.Framework;

public sealed class CubismMatrix44
{
    private readonly csmFloat32[] _matrix = new csmFloat32[16];

    public CubismMatrix44()
    {
        LoadIdentity();
    }

    public void LoadIdentity()
    {
        for (var i = 0; i < _matrix.Length; i++)
        {
            _matrix[i] = 0.0f;
        }

        _matrix[0] = 1.0f;
        _matrix[5] = 1.0f;
        _matrix[10] = 1.0f;
        _matrix[15] = 1.0f;
    }

    public csmFloat32[] GetArray() => _matrix;
}
