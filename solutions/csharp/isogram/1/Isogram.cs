using System.Collections.Generic;

public static class Isogram
{
    public static bool IsIsogram(string word)
    {
        var seen = new HashSet<char>();

        foreach (char c in word.ToLower())
        {
            if (!char.IsLetter(c))
                continue;

            if (!seen.Add(c))
                return false;
        }

        return true;
    }
}