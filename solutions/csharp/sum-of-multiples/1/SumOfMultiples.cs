using System.Collections.Generic;

public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {
        var unique = new HashSet<int>();

        foreach (int baseValue in multiples)
        {
            if (baseValue == 0) continue;

            for (int n = baseValue; n < max; n += baseValue)
                unique.Add(n);
        }

        int sum = 0;
        foreach (int n in unique)
            sum += n;

        return sum;
    }
}