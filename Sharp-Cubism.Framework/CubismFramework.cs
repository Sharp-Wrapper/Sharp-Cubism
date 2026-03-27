using System;
using System.Runtime.InteropServices;

namespace Sharp_Cubism.Framework;

public static class CubismFramework
{
    private static readonly CubismIdManager IdManager = new();

    public static class Option
    {
        public enum LogLevel
        {
            Verbose,
            Debug,
            Info,
            Warning,
            Error
        }
    }

    public static Option.LogLevel LoggingLevel { get; set; } = Option.LogLevel.Verbose;

    public static Action<string>? CoreLogFunction { get; set; }

    public static Option.LogLevel GetLoggingLevel() => LoggingLevel;

    public static CubismIdManager GetIdManager() => IdManager;

    public static class Constant
    {
        public const csmInt32 VertexOffset = 0;
        public const csmInt32 VertexStep = 2;
    }
}

public sealed class CubismAllocator : ICubismAllocator
{
    public nint Allocate(csmSizeType size)
    {
        var bytes = checked((nint)size.ToUInt64());
        return Marshal.AllocHGlobal(bytes);
    }

    public void Deallocate(nint address)
    {
        if (address == 0)
        {
            return;
        }

        Marshal.FreeHGlobal(address);
    }

    public nint AllocateAligned(csmSizeType size, csmUint32 alignment)
    {
        var bytes = checked((nint)size.ToUInt64());
        return Marshal.AllocHGlobal(bytes);
    }

    public void DeallocateAligned(nint address)
    {
        Deallocate(address);
    }
}
