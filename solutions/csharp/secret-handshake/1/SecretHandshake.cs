using System.Collections.Generic;

public static class SecretHandshake
{
    public static string[] Commands(int commandValue)
    {
        var actions = new[] { "wink", "double blink", "close your eyes", "jump" };
        var result = new List<string>();

        for (int i = 0; i < actions.Length; i++)
        {
            if ((commandValue & (1 << i)) != 0)
                result.Add(actions[i]);
        }

        if ((commandValue & 16) != 0)
            result.Reverse();

        return result.ToArray();
    }
}