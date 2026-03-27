using System.Collections.Generic;

namespace Sharp_Cubism.Framework;

public sealed class CubismIdManager
{
    private readonly Dictionary<string, CubismId> _ids = new(StringComparer.Ordinal);

    public CubismIdHandle GetId(string id)
    {
        if (!_ids.TryGetValue(id, out var value))
        {
            value = new CubismId(id);
            _ids.Add(id, value);
        }

        return value;
    }
}
