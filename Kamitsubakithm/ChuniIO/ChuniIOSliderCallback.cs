using System;
using System.Runtime.InteropServices;

namespace Kamitsubakithm.Core.ChuniIO
{
    /// <summary>
    /// Callback function supplied to your IO DLL. This must be called with a
    /// pointer to a 32-byte array of pressure values, one byte per slider cell.
    /// See above for layout and pressure threshold information.
    /// </summary>
    /// <param name="state">The pressure values, one byte per slider cell.</param>
    /// <remarks>
    /// The callback will copy the pressure state data out of your buffer before
    /// returning. The pointer will not be retained.
    /// </remarks>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void ChuniIOSliderCallback(byte* state);
}