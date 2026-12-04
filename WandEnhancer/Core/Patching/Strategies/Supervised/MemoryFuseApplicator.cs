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

        public bool Apply(ProcessInfo process)
        {
            if (process == null || process.ProcessId <= 0)
                return false;

            IntPtr handle = IntPtr.Zero;
            try
            {
                using (var proc = Process.GetProcessById(process.ProcessId))
                {
                    if (proc.MainModule == null)
                        return false;

                    string exePath = proc.MainModule.FileName;
                    long baseAddr = proc.MainModule.BaseAddress.ToInt64();
                    uint rva = ElectronFuseWire.FindStateRva(exePath);
                    if (rva == 0)
                        return true;

                    long targetAddr = baseAddr + rva;
                    long headerAddr = targetAddr - ElectronFuseWire.MatchLength;

                    handle = OpenProcess(PROCESS_VM_READ | PROCESS_VM_WRITE | PROCESS_VM_OPERATION | PROCESS_QUERY_INFORMATION, false, process.ProcessId);
                    if (handle == IntPtr.Zero)
                        return false;

                    byte[] buffer = new byte[ElectronFuseWire.MatchLength + 4];
                    if (!ReadProcessMemory(handle, new IntPtr(headerAddr), buffer, buffer.Length, out _))
                        return false;

                    int currentState = ElectronFuseWire.StateFromSentinel(buffer, 0);
                    if (currentState == ElectronFuseWire.StateRemoved)
                        return true;

                    if (!ElectronFuseWire.BlockLooksValid(buffer, 0))
                        return false;

                    byte[] patchByte = new byte[] { (byte)ElectronFuseWire.StateRemoved };
                    return WriteProcessMemory(handle, new IntPtr(targetAddr), patchByte, patchByte.Length, out _);
                }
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
