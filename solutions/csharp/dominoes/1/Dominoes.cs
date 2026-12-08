using System;
using System.Collections.Generic;
using System.Linq;

public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        var list = dominoes.ToList();

        if (list.Count == 0)
        {
            return true;
        }

        var used = new bool[list.Count];
        used[0] = true;

        return TryBuildChain(list, used, list[0].Item1, list[0].Item2, 1);
    }

    private static bool TryBuildChain(
        List<(int, int)> dominoes,
        bool[] used,
        int firstValue,
        int currentEnd,
        int usedCount)
    {
        if (usedCount == dominoes.Count)
        {
            return firstValue == currentEnd;
        }

        for (int i = 0; i < dominoes.Count; i++)
        {
            if (used[i]) continue;

            var (left, right) = dominoes[i];

            if (left == currentEnd)
            {
                used[i] = true;
                if (TryBuildChain(dominoes, used, firstValue, right, usedCount + 1))
                {
                    return true;
                }
                used[i] = false;
            }
            else if (right == currentEnd)
            {
                used[i] = true;
                if (TryBuildChain(dominoes, used, firstValue, left, usedCount + 1))
                {
                    return true;
                }
                used[i] = false;
            }
        }

        return false;
    }
}