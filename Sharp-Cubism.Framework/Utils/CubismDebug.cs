using System;
using System.Globalization;
using System.Text;

namespace Sharp_Cubism.Framework.Utils;

public static class CubismDebug
{
    public static void Print(CubismFramework.Option.LogLevel logLevel, string format, params object?[] args)
    {
        if (logLevel < CubismFramework.GetLoggingLevel())
        {
            return;
        }

        var logger = CubismFramework.CoreLogFunction;
        if (logger is null)
        {
            return;
        }

        var message = args.Length == 0
            ? format
            : string.Format(CultureInfo.InvariantCulture, format, args);

        logger(message);
    }

    public static void DumpBytes(CubismFramework.Option.LogLevel logLevel, csmUint8[] data, csmInt32 length)
    {
        if (data.Length == 0 || length <= 0)
        {
            Print(logLevel, "\n");
            return;
        }

        var builder = new StringBuilder();
        for (var i = 0; i < length && i < data.Length; i++)
        {
            if (i % 16 == 0 && i > 0)
            {
                builder.AppendLine();
            }
            else if (i % 8 == 0 && i > 0)
            {
                builder.Append("  ");
            }

            builder.AppendFormat(CultureInfo.InvariantCulture, "{0:X2} ", data[i]);
        }

        builder.AppendLine();
        Print(logLevel, builder.ToString());
    }
}
