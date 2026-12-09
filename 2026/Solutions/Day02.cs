using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Solutions;

public static class Day02
{
    public static int Part01(string path)
        => CalcDistance(path);

    public static int Part02(string path)
    {
        Dictionary<char, int> letterfrequencies = [];
        foreach (var command in path)
        {
            if (!letterfrequencies.TryAdd(command, 1))
            {
                letterfrequencies[command]++;
            }
        }

        string programOrder = "rvbgyo";
        var newPath = "";

        foreach (var charac in programOrder)
        {
            if (letterfrequencies.ContainsKey(charac))
            {
                newPath += new string(charac, letterfrequencies[charac]);
            }
        }

        return CalcDistance(newPath);
    }

    private static int CalcDistance(string path)
    {
        string programOrder = "roygbv";
        int pathLength = 0;
        int innerPathPos = 0;
        foreach (var command in path)
        {
            innerPathPos++;
            innerPathPos %= programOrder.Length;
            pathLength++;
            while (programOrder[innerPathPos] != command)
            {
                pathLength++;
                innerPathPos++;
                innerPathPos %= programOrder.Length;
            }
        }

        return pathLength;
    }
}
