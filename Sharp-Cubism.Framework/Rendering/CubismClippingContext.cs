namespace Sharp_Cubism.Framework.Rendering;

public sealed class CubismClippingContext
{
    public CubismClippingContext(csmInt32[] clippingDrawableIndices, csmInt32 clipCount)
    {
        ClippingIdList = clippingDrawableIndices;
        ClippingIdCount = clipCount;
        ClippedDrawableIndexList = new csmVector<csmInt32>();
    }

    public void AddClippedDrawable(csmInt32 drawableIndex)
    {
        ClippedDrawableIndexList.PushBack(drawableIndex);
    }

    public csmBool IsUsing { get; set; }

    public csmInt32[] ClippingIdList { get; }

    public csmInt32 ClippingIdCount { get; }

    public csmInt32 LayoutChannelIndex { get; set; }

    public csmRectF? LayoutBounds { get; set; }

    public csmRectF? AllClippedDrawRect { get; set; }

    public CubismMatrix44 MatrixForMask { get; set; } = new();

    public CubismMatrix44 MatrixForDraw { get; set; } = new();

    public csmVector<csmInt32> ClippedDrawableIndexList { get; }

    public csmInt32 BufferIndex { get; set; }
}
