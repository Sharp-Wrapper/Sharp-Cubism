namespace Sharp_Cubism.Framework;

public sealed class CubismModelUserData
{
    public sealed class CubismModelUserDataNode
    {
        public CubismIdHandle TargetType { get; set; } = CubismFramework.GetIdManager().GetId(string.Empty);
        public CubismIdHandle TargetId { get; set; } = CubismFramework.GetIdManager().GetId(string.Empty);
        public csmString Value { get; set; } = new();
    }

    private const string ArtMesh = "ArtMesh";

    private readonly csmVector<CubismModelUserDataNode> _userDataNodes = new();
    private readonly csmVector<CubismModelUserDataNode> _artMeshUserDataNodes = new();

    public static CubismModelUserData? Create(byte[] buffer, csmSizeInt size)
    {
        var ret = new CubismModelUserData();
        ret.ParseUserData(buffer, size);
        return ret;
    }

    public static void Delete(CubismModelUserData? modelUserData)
    {
    }

    public csmVector<CubismModelUserDataNode> GetArtMeshUserDatas() => _artMeshUserDataNodes;

    private void ParseUserData(byte[] buffer, csmSizeInt size)
    {
        var json = new CubismModelUserDataJson(buffer, size);
        if (!json.IsValid())
        {
            return;
        }

        var typeOfArtMesh = CubismFramework.GetIdManager().GetId(ArtMesh);
        var nodeCount = json.GetUserDataCount();
        for (var i = 0; i < nodeCount; i++)
        {
            var addNode = new CubismModelUserDataNode
            {
                TargetId = json.GetUserDataId(i),
                TargetType = CubismFramework.GetIdManager().GetId(json.GetUserDataTargetType(i).GetRawString()),
                Value = new csmString(json.GetUserDataValue(i))
            };

            _userDataNodes.PushBack(addNode);

            if (addNode.TargetType == typeOfArtMesh)
            {
                _artMeshUserDataNodes.PushBack(addNode);
            }
        }
    }
}
