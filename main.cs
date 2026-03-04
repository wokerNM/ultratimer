using System;
using System.IO;
using System.Runtime.InteropServices;

public static unsafe void DumpPointers()
{
    var inst = StatsManager.Instance;

    fixed (LevelStats* ls = &inst.LevelStats)
    {
        float* sec = &ls->seconds;

        ulong instAddr = (ulong)System.Runtime.CompilerServices.Unsafe.AsPointer(ref inst);
        ulong levelAddr = (ulong)ls;
        ulong secAddr = (ulong)sec;

        string output =
            "Instance: 0x" + instAddr.ToString("X") + "\n" +
            "LevelStats: 0x" + levelAddr.ToString("X") + "\n" +
            "seconds: 0x" + secAddr.ToString("X") + "\n" +
            "LevelStats offset: 0x" + (levelAddr - instAddr).ToString("X") + "\n" +
            "seconds offset: 0x" + (secAddr - levelAddr).ToString("X") + "\n";

        File.WriteAllText("ultrakill_pointers.txt", output);
    }
}
