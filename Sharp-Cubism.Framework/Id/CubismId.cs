global using CubismIdHandle = Sharp_Cubism.Framework.CubismId;

namespace Sharp_Cubism.Framework;

public sealed class CubismId : IEquatable<CubismId>
{
    public CubismId(string id)
    {
        Id = id;
    }

    public string Id { get; }

    public bool Equals(CubismId? other) => other is not null && string.Equals(Id, other.Id, StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is CubismId other && Equals(other);

    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Id);

    public override string ToString() => Id;
}
