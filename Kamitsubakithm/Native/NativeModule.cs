using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Kamitsubakithm.Core.Native
{
    public class NativeModule : IDisposable
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
        private static extern IntPtr LoadLibrary(string lpFileName);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeLibrary(IntPtr hModule);

        private IntPtr _moduleHandle;

        public NativeModule(string dllPath)
        {
            _moduleHandle = LoadLibrary(dllPath);
            if (_moduleHandle != IntPtr.Zero) return;
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        public T GetFunction<T>(string functionName) where T : Delegate
        {
            var funcAddress = GetProcAddress(_moduleHandle, functionName);
            if (funcAddress == IntPtr.Zero)
                throw new Win32Exception($"Failed to get address of function {functionName}");

            return Marshal.GetDelegateForFunctionPointer<T>(funcAddress);
        }

        public void Dispose()
        {
            if (_moduleHandle != IntPtr.Zero)
            {
                FreeLibrary(_moduleHandle);
                _moduleHandle = IntPtr.Zero;
            }
        }
    }
}