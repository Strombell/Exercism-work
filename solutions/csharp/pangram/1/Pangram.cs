public static class Pangram
{
    public static bool IsPangram(string input)
    {
        string lower = input.ToLower();

        for (char c = 'a'; c <= 'z'; c++)
        {
            if (!lower.Contains(c))
                return false;
        }

        return true;
    }
}