using System;

public static class ResistorColorDuo
{
    private static readonly string[] Colors =
    {
        "black", "brown", "red", "orange", "yellow",
        "green", "blue", "violet", "grey", "white"
    };

    public static int Value(string[] colors)
    {
        int first = Array.IndexOf(Colors, colors[0]);
        int second = Array.IndexOf(Colors, colors[1]);
        return first * 10 + second;
    }
}