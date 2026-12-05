using System;
using System.Runtime.InteropServices;
using System.Text;
using WandEnhancer.Core.Patching.Shared;

namespace WandEnhancer.Core.Patching.Strategies.Supervised
{
    public class MemoryFuseApplicator : IFuseApplicator
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool QueryFullProcessImageName(IntPtr hProcess, int dwFlags, StringBuilder lpExeName, ref int lpdwSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, UIntPtr nSize, out UIntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, UIntPtr nSize, out UIntPtr lpNumberOfBytesWritten);

        private static string ResolveExecutablePath(IntPtr processHandle)
        {
            var sb = new StringBuilder(1024);
            int size = sb.Capacity;
            return QueryFullProcessImageName(processHandle, 0, sb, ref size) ? sb.ToString() : null;
        }

        public bool ClearIn(IntPtr processHandle, long baseAddress, IntPtr moduleHandle, out string error)
        {
            error = null;
            if (processHandle == IntPtr.Zero || baseAddress == 0)
            {
                error = "Invalid process handle or base address.";
                return false;
            }

            try
            {
                string exePath = ResolveExecutablePath(processHandle);
                if (string.IsNullOrEmpty(exePath))
                {
                    error = "Unable to resolve process executable path.";
                    return false;
                }

                uint rva = ElectronFuseWire.FindStateRva(exePath);
                if (rva == 0)
                    return true;

                long targetAddr = baseAddress + rva;
                long headerAddr = targetAddr - ElectronFuseWire.MatchLength;

                byte[] buffer = new byte[ElectronFuseWire.MatchLength + 4];
                if (!ReadProcessMemory(processHandle, new IntPtr(headerAddr), buffer, (UIntPtr)buffer.Length, out _))
                {
                    error = "ReadProcessMemory failed.";
                    return false;
                }

                int currentState = ElectronFuseWire.StateFromSentinel(buffer, 0);
                if (currentState == ElectronFuseWire.StateRemoved)
                    return true;

                if (!ElectronFuseWire.BlockLooksValid(buffer, 0))
                {
                    error = "Fuse sentinel block validation failed.";
                    return false;
                }

                byte[] patchByte = new byte[] { (byte)ElectronFuseWire.StateRemoved };
                if (!WriteProcessMemory(processHandle, new IntPtr(targetAddr), patchByte, (UIntPtr)patchByte.Length, out _))
                {
                    error = "WriteProcessMemory failed.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
