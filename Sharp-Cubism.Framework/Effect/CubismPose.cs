using Sharp_Cubism.Framework.Utils;

namespace Sharp_Cubism.Framework;

public sealed class CubismPose
{
    private const csmFloat32 Epsilon = 0.001f;
    private const csmFloat32 DefaultFadeInSeconds = 0.5f;
    private const string FadeIn = "FadeInTime";
    private const string Link = "Link";
    private const string Groups = "Groups";
    private const string Id = "Id";

    public sealed class PartData
    {
        public CubismIdHandle PartId { get; set; } = CubismFramework.GetIdManager().GetId(string.Empty);
        public csmInt32 ParameterIndex { get; set; }
        public csmInt32 PartIndex { get; set; }
        public csmVector<PartData> Link { get; } = new();

        public PartData()
        {
        }

        public PartData(PartData v)
        {
            PartId = v.PartId;
            ParameterIndex = v.ParameterIndex;
            PartIndex = v.PartIndex;

            for (var ite = v.Link.Begin(); ite != v.Link.End(); ite++)
            {
                Link.PushBack(ite.Value);
            }
        }

        public void Initialize(CubismModel model)
        {
            ParameterIndex = model.GetParameterIndex(PartId);
            PartIndex = model.GetPartIndex(PartId);
            model.SetParameterValue(ParameterIndex, 1.0f);
        }
    }

    private readonly csmVector<PartData> _partGroups = new();
    private readonly csmVector<csmInt32> _partGroupCounts = new();
    private csmFloat32 _fadeTimeSeconds = DefaultFadeInSeconds;
    private CubismModel? _lastModel;

    private CubismPose()
    {
    }

    public static CubismPose? Create(byte[] pose3json, csmSizeInt size)
    {
        var json = CubismJson.Create(pose3json, size);
        if (json is null)
        {
            return null;
        }

        var ret = new CubismPose();
        var root = json.GetRoot();

        if (!root[FadeIn].IsNull())
        {
            ret._fadeTimeSeconds = root[FadeIn].ToFloat(DefaultFadeInSeconds);
            if (ret._fadeTimeSeconds < 0.0f)
            {
                ret._fadeTimeSeconds = DefaultFadeInSeconds;
            }
        }

        var poseListInfo = root[Groups];
        var poseCount = poseListInfo.GetSize();

        for (var poseIndex = 0; poseIndex < poseCount; ++poseIndex)
        {
            var idListInfo = poseListInfo[poseIndex];
            var idCount = idListInfo.GetSize();
            var groupCount = 0;

            for (var groupIndex = 0; groupIndex < idCount; ++groupIndex)
            {
                var partInfo = idListInfo[groupIndex];
                var partData = new PartData();
                var parameterId = CubismFramework.GetIdManager().GetId(partInfo[Id].GetRawString());
                partData.PartId = parameterId;

                if (!partInfo[Link].IsNull())
                {
                    var linkListInfo = partInfo[Link];
                    var linkCount = linkListInfo.GetSize();

                    for (var linkIndex = 0; linkIndex < linkCount; ++linkIndex)
                    {
                        var linkPart = new PartData();
                        var linkId = CubismFramework.GetIdManager().GetId(linkListInfo[linkIndex].GetString().GetRawString());
                        linkPart.PartId = linkId;
                        partData.Link.PushBack(linkPart);
                    }
                }

                ret._partGroups.PushBack(partData);
                ++groupCount;
            }

            ret._partGroupCounts.PushBack(groupCount);
        }

        CubismJson.Delete(json);
        return ret;
    }

    public static void Delete(CubismPose? pose)
    {
    }

    public void Reset(CubismModel model)
    {
        var beginIndex = 0;

        for (var i = 0; i < _partGroupCounts.GetSize(); ++i)
        {
            var groupCount = _partGroupCounts[(csmInt32)i];

            for (var j = beginIndex; j < beginIndex + groupCount; ++j)
            {
                _partGroups[j].Initialize(model);

                var partsIndex = _partGroups[j].PartIndex;
                var paramIndex = _partGroups[j].ParameterIndex;

                if (partsIndex < 0)
                {
                    continue;
                }

                model.SetPartOpacity(partsIndex, j == beginIndex ? 1.0f : 0.0f);
                model.SetParameterValue(paramIndex, j == beginIndex ? 1.0f : 0.0f);

                for (var k = 0; k < _partGroups[j].Link.GetSize(); ++k)
                {
                    _partGroups[j].Link[(csmInt32)k].Initialize(model);
                }
            }

            beginIndex += groupCount;
        }
    }

    public void UpdateParameters(CubismModel model, csmFloat32 deltaTimeSeconds)
    {
        if (!ReferenceEquals(model, _lastModel))
        {
            Reset(model);
        }

        _lastModel = model;

        if (deltaTimeSeconds < 0.0f)
        {
            deltaTimeSeconds = 0.0f;
        }

        var beginIndex = 0;
        for (var i = 0; i < _partGroupCounts.GetSize(); i++)
        {
            var partGroupCount = _partGroupCounts[(csmInt32)i];
            DoFade(model, deltaTimeSeconds, beginIndex, partGroupCount);
            beginIndex += partGroupCount;
        }

        CopyPartOpacities(model);
    }

    private void CopyPartOpacities(CubismModel model)
    {
        for (var groupIndex = 0; groupIndex < _partGroups.GetSize(); ++groupIndex)
        {
            var partData = _partGroups[(csmInt32)groupIndex];

            if (partData.Link.GetSize() == 0)
            {
                continue;
            }

            var partIndex = partData.PartIndex;
            var opacity = model.GetPartOpacity(partIndex);

            for (var linkIndex = 0; linkIndex < partData.Link.GetSize(); ++linkIndex)
            {
                var linkPart = partData.Link[(csmInt32)linkIndex];
                var linkPartIndex = linkPart.PartIndex;

                if (linkPartIndex < 0)
                {
                    continue;
                }

                model.SetPartOpacity(linkPartIndex, opacity);
            }
        }
    }

    private void DoFade(CubismModel model, csmFloat32 deltaTimeSeconds, csmInt32 beginIndex, csmInt32 partGroupCount)
    {
        var visiblePartIndex = -1;
        var newOpacity = 1.0f;

        const csmFloat32 Phi = 0.5f;
        const csmFloat32 BackOpacityThreshold = 0.15f;

        for (var i = beginIndex; i < beginIndex + partGroupCount; ++i)
        {
            var partIndex = _partGroups[i].PartIndex;
            var paramIndex = _partGroups[i].ParameterIndex;

            if (model.GetParameterValue(paramIndex) > Epsilon)
            {
                if (visiblePartIndex >= 0)
                {
                    break;
                }

                visiblePartIndex = i;
                if (_fadeTimeSeconds == 0.0f)
                {
                    newOpacity = 1.0f;
                    continue;
                }

                newOpacity = model.GetPartOpacity(partIndex);
                newOpacity += (deltaTimeSeconds / _fadeTimeSeconds);
                if (newOpacity > 1.0f)
                {
                    newOpacity = 1.0f;
                }
            }
        }

        if (visiblePartIndex < 0)
        {
            visiblePartIndex = 0;
            newOpacity = 1.0f;
        }

        for (var i = beginIndex; i < beginIndex + partGroupCount; ++i)
        {
            var partsIndex = _partGroups[i].PartIndex;

            if (visiblePartIndex == i)
            {
                model.SetPartOpacity(partsIndex, newOpacity);
            }
            else
            {
                var opacity = model.GetPartOpacity(partsIndex);
                csmFloat32 a1;

                if (newOpacity < Phi)
                {
                    a1 = newOpacity * (Phi - 1) / Phi + 1.0f;
                }
                else
                {
                    a1 = (1 - newOpacity) * Phi / (1.0f - Phi);
                }

                var backOpacity = (1.0f - a1) * (1.0f - newOpacity);

                if (backOpacity > BackOpacityThreshold)
                {
                    a1 = 1.0f - BackOpacityThreshold / (1.0f - newOpacity);
                }

                if (opacity > a1)
                {
                    opacity = a1;
                }

                model.SetPartOpacity(partsIndex, opacity);
            }
        }
    }
}
