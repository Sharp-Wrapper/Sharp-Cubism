namespace Sharp_Cubism.Framework;

public sealed class CubismMoc
{
    private readonly byte[] _mocBytes;
    private csmInt32 _modelCount;
    private csmUint32 _mocVersion;

    private CubismMoc(byte[] mocBytes)
    {
        _mocBytes = mocBytes;
        _mocVersion = 0;
    }

    public static CubismMoc? Create(byte[] mocBytes, csmSizeInt size, csmBool shouldCheckMocConsistency = false)
    {
        if (mocBytes is null || size == 0)
        {
            return null;
        }

        return new CubismMoc(mocBytes);
    }

    public static void Delete(CubismMoc? moc)
    {
    }

    public CubismModel CreateModel()
    {
        _modelCount++;
        return new CubismModel();
    }

    public void DeleteModel(CubismModel model)
    {
        _modelCount = Math.Max(0, _modelCount - 1);
    }

    public static csmUint32 GetLatestMocVersion() => 0;

    public csmUint32 GetMocVersion() => _mocVersion;

    public static csmBool HasMocConsistency(nint address, csmUint32 size) => true;

    public static csmBool HasMocConsistencyFromUnrevivedMoc(byte[] mocBytes, csmSizeInt size) => true;
}
