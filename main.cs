using System;
using System.IO;
using System.Diagnostics;

public static unsafe void DumpPointerChain()
{
    var inst = StatsManager.Instance;

    fixed (LevelStats* ls = &inst.LevelStats)
    {
        float* sec = &ls->seconds;

        ulong instAddr = (ulong)System.Runtime.CompilerServices.Unsafe.AsPointer(ref inst);
        ulong levelAddr = (ulong)ls;
        ulong secAddr = (ulong)sec;

        ulong monoBase = 0;

        foreach (ProcessModule m in Process.GetCurrentProcess().Modules)
        {
            if (m.ModuleName.ToLower().Contains("mono"))
            {
                monoBase = (ulong)m.BaseAddress;
                break;
            }
        }

        string output =
            "mono.dll base: 0x" + monoBase.ToString("X") + "\n" +
            "StatsManager.Instance: 0x" + instAddr.ToString("X") + "\n" +
            "LevelStats: 0x" + levelAddr.ToString("X") + "\n" +
            "seconds: 0x" + secAddr.ToString("X") + "\n\n" +

            "Offset mono -> Instance: 0x" + (instAddr - monoBase).ToString("X") + "\n" +
            "Offset Instance -> LevelStats: 0x" + (levelAddr - instAddr).ToString("X") + "\n" +
            "Offset LevelStats -> seconds: 0x" + (secAddr - levelAddr).ToString("X") + "\n";

        File.WriteAllText("ultrakill_pointer_chain.txt", output);
    }
}
