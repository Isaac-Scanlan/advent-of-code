using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Solutions;

public static class Day01
{
    private static Dictionary<int, int> idFreqs = [];

    public static void GetFreqs(int[] args)
    {
        foreach (var id in args)
        {
            if (!idFreqs.TryAdd(id, 1))
            {
                idFreqs[id]++;
            }
        }
    }

    public static int Part01()
    {
        int first = -1;
        int second = -1;
        int third = -1;

        foreach (var kvp in idFreqs)
        {
            if (first == -1 || kvp.Value > idFreqs[first])
            {
                third = second;
                second = first;
                first = kvp.Key;
            }
            else if (second == -1 || kvp.Value > idFreqs[second])
            {
                third = second;
                second = kvp.Key;
            }
            else if (third == -1 || kvp.Value > idFreqs[third])
            {
                third = kvp.Key;
            }
        }

        var answer = first * second * third;
        Console.WriteLine(answer);

        return answer;
    }

    public static int Part02()
    {
        int firstLast = -1;
        int secondLast = -1;
        int thirdLast = -1;

        foreach (var kvp in idFreqs)
        {
            if (firstLast == -1 || kvp.Value < idFreqs[firstLast])
            {
                thirdLast = secondLast;
                secondLast = firstLast;
                firstLast = kvp.Key;
            }
            else if (secondLast == -1 || kvp.Value < idFreqs[secondLast])
            {
                thirdLast = secondLast;
                secondLast = kvp.Key;
            }
            else if (thirdLast == -1 || kvp.Value < idFreqs[thirdLast])
            {
                thirdLast = kvp.Key;
            }
        }

        var answer = firstLast * secondLast * thirdLast;
        Console.WriteLine(answer);

        return answer;
    }
}
