using System;
using System.Globalization;

namespace Sharp_Cubism.Framework.Utils;

public static class CubismString
{
    public static csmString GetFormatedString(string format, params object?[] args)
    {
        var result = args.Length == 0
            ? format
            : string.Format(CultureInfo.InvariantCulture, format, args);
        return new csmString(result);
    }

    public static csmBool IsStartsWith(string text, string startWord)
    {
        if (text is null || startWord is null)
        {
            return false;
        }

        return text.StartsWith(startWord, StringComparison.Ordinal);
    }

    public static csmFloat32 StringToFloat(string value, csmInt32 length, csmInt32 position, out csmInt32 outEndPos)
    {
        var i = position;
        var minus = false;
        var period = false;
        var v1 = 0.0f;

        if (string.IsNullOrEmpty(value) || position < 0 || position >= length || position >= value.Length)
        {
            outEndPos = -1;
            return 0;
        }

        if (value[i] == '-')
        {
            minus = true;
            i++;
        }

        var start = i;
        for (; i < length && i < value.Length; i++)
        {
            var c = value[i];
            if (c >= '0' && c <= '9')
            {
                v1 = v1 * 10 + (c - '0');
            }
            else if (c == '.')
            {
                period = true;
                i++;
                break;
            }
            else
            {
                break;
            }
        }

        if (period)
        {
            var mul = 0.1f;
            for (; i < length && i < value.Length; i++)
            {
                var c = value[i];
                if (c >= '0' && c <= '9')
                {
                    v1 += mul * (c - '0');
                    mul *= 0.1f;
                }
                else
                {
                    break;
                }
            }
        }

        if (i == start)
        {
            outEndPos = -1;
            return 0;
        }

        if (minus)
        {
            v1 = -v1;
        }

        outEndPos = i;
        return v1;
    }
}
