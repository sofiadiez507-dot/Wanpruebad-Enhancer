using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using WandEnhancer.Core.Patching.Shared;

namespace WandEnhancer.Core.Patching.Strategies.Supervised
{
    public class MemoryFuseApplicator : IFuseApplicator
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out IntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        private const uint PROCESS_VM_READ = 0x0010;
        private const uint PROCESS_VM_WRITE = 0x0020;
        private const uint PROCESS_VM_OPERATION = 0x0008;
        private const uint PROCESS_QUERY_INFORMATION = 0x0400;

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
                string exePath = ProcessInfo.GetExecutablePath(processHandle);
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
                if (!ReadProcessMemory(processHandle, new IntPtr(headerAddr), buffer, buffer.Length, out _))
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
                if (!WriteProcessMemory(processHandle, new IntPtr(targetAddr), patchByte, patchByte.Length, out _))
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

        public bool Apply(ProcessInfo process)
        {
            if (process == null || process.ProcessId <= 0)
                return false;

            IntPtr handle = IntPtr.Zero;
            try
            {
                long baseAddr = process.BaseAddress != 0
                    ? process.BaseAddress
                    : ProcessInfo.GetMainModuleBaseAddress(process.ProcessId);

                handle = OpenProcess(PROCESS_VM_READ | PROCESS_VM_WRITE | PROCESS_VM_OPERATION | PROCESS_QUERY_INFORMATION, false, process.ProcessId);
                if (handle == IntPtr.Zero)
                    return false;

                return ClearIn(handle, baseAddr, IntPtr.Zero, out _);
            }
            catch
            {
                return false;
            }
            finally
            {
                if (handle != IntPtr.Zero)
                    CloseHandle(handle);
            }
        }
    }
}
