namespace Sharp_Cubism.Framework;

public sealed class csmRectF
{
    public csmRectF()
    {
    }

    public csmRectF(csmFloat32 x, csmFloat32 y, csmFloat32 w, csmFloat32 h)
    {
        X = x;
        Y = y;
        Width = w;
        Height = h;
    }

    public csmFloat32 X { get; set; }

    public csmFloat32 Y { get; set; }

    public csmFloat32 Width { get; set; }

    public csmFloat32 Height { get; set; }

    public csmFloat32 GetCenterX() => X + 0.5f * Width;

    public csmFloat32 GetCenterY() => Y + 0.5f * Height;

    public csmFloat32 GetRight() => X + Width;

    public csmFloat32 GetBottom() => Y + Height;

    public void SetRect(csmRectF r)
    {
        X = r.X;
        Y = r.Y;
        Width = r.Width;
        Height = r.Height;
    }

    public void Expand(csmFloat32 w, csmFloat32 h)
    {
        X -= w;
        Y -= h;
        Width += w * 2.0f;
        Height += h * 2.0f;
    }
}
