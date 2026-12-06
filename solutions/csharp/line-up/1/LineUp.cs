public static class LineUp
{
    public static string Format(string name, int number)
    {
        return $"{name}, you are the {number}{Suffix(number)} customer we serve today. Thank you!";
    }

    private static string Suffix(int number)
    {
        int lastTwo = number % 100;
        if (lastTwo >= 11 && lastTwo <= 13)
            return "th";

        switch (number % 10)
        {
            case 1: return "st";
            case 2: return "nd";
            case 3: return "rd";
            default: return "th";
        }
    }
}