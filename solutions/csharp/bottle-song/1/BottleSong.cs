using System.Collections.Generic;

public static class BottleSong
{
    private static readonly string[] Numbers =
    {
        "no", "one", "two", "three", "four", "five",
        "six", "seven", "eight", "nine", "ten"
    };

    private static string Bottles(int n) => n == 1 ? "bottle" : "bottles";

    private static string Capitalize(string s) => char.ToUpper(s[0]) + s.Substring(1);

    public static IEnumerable<string> Recite(int startBottles, int takeDown)
    {
        var lines = new List<string>();

        for (int n = startBottles; n > startBottles - takeDown; n--)
        {
            if (lines.Count > 0)
                lines.Add("");

            string current = $"{Capitalize(Numbers[n])} green {Bottles(n)} hanging on the wall,";
            lines.Add(current);
            lines.Add(current);
            lines.Add("And if one green bottle should accidentally fall,");
            lines.Add($"There'll be {Numbers[n - 1]} green {Bottles(n - 1)} hanging on the wall.");
        }

        return lines;
    }
}