using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AdventOfCode2026.Solutions;

public static class Day01
{
    public static Dictionary<int, int> GetFreqs(int[] ids)
    {
        Dictionary<int, int> idFreqs = [];
        foreach (var id in ids)
        {
            if (!idFreqs.TryAdd(id, 1))
            {
                idFreqs[id]++;
            }
        }
        return idFreqs;
    }

    public static int Part01(int[] ids)
        => CoreFunctionality(ids, freqs => freqs.OrderByDescending(kvp => kvp.Value));

    public static int Part02(int[] ids)
        => CoreFunctionality(ids, freqs => freqs.OrderBy(kvp => kvp.Value));

    private static int CoreFunctionality(int[] ids, Func<Dictionary<int, int>, IEnumerable<KeyValuePair<int, int>>> orderFunc)
        => orderFunc(GetFreqs(ids)).Take(3).Aggregate(1, (a, kvp) => a* kvp.Key);
}
