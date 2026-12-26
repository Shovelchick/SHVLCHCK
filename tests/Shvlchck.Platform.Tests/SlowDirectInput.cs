using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Shvlchck.Platform.Tests;

/// <summary>Takes the place of Windows' DirectInput in this program only, and is slow on purpose. It never finds a gamepad.</summary>
/// <remarks>Windows asks the classes that a program has registered itself before it looks for the real ones.</remarks>
internal sealed partial class SlowDirectInput : IDisposable
{
    private const uint InsideThisProgram = 1;
    private const uint ManyUses = 1;

    /// <summary>CLSID_DirectInput8, the class that SDL asks Windows for.</summary>
    private static readonly Guid DirectInputClass = new("25E609E4-B259-11CF-BFC7-444553540000");

    private readonly SlowFactory factory;
    private readonly uint registration;

    public SlowDirectInput(TimeSpan delay)
    {
        factory = new SlowFactory(delay);
        Marshal.ThrowExceptionForHR(
            RegisterClass(in DirectInputClass, factory, InsideThisProgram, ManyUses, out registration));
    }

    /// <summary>How often a search for gamepads has asked for DirectInput.</summary>
    public int RequestCount => factory.RequestCount;

    public void Dispose()
    {
        Marshal.ThrowExceptionForHR(RevokeClass(registration));
    }

    [LibraryImport("ole32", EntryPoint = "CoRegisterClassObject")]
    private static partial int RegisterClass(
        in Guid classId, IClassFactory factory, uint context, uint flags, out uint registration);

    [LibraryImport("ole32", EntryPoint = "CoRevokeClassObject")]
    private static partial int RevokeClass(uint registration);

    /// <summary>The interface of Windows that makes objects of a class.</summary>
    [GeneratedComInterface]
    [Guid("00000001-0000-0000-C000-000000000046")]
    internal partial interface IClassFactory
    {
        [PreserveSig]
        int CreateInstance(nint outer, in Guid interfaceId, out nint instance);

        [PreserveSig]
        int LockServer(int isLocked);
    }

    [GeneratedComClass]
    internal sealed partial class SlowFactory(TimeSpan delay) : IClassFactory
    {
        private const int Success = 0;
        private const int ClassNotAvailable = unchecked((int)0x80040111);

        public int RequestCount { get; private set; }

        public int CreateInstance(nint outer, in Guid interfaceId, out nint instance)
        {
            RequestCount++;
            Thread.Sleep(delay);
            instance = 0;
            return ClassNotAvailable;
        }

        public int LockServer(int isLocked)
        {
            return Success;
        }
    }
}
