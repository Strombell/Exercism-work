using System.Globalization;
using System.Text;

public static class ReverseString
{
    public static string Reverse(string input)
    {
        var elements = StringInfo.GetTextElementEnumerator(input);
        var parts = new System.Collections.Generic.List<string>();

        while (elements.MoveNext())
            parts.Add(elements.GetTextElement());

        parts.Reverse();

        var sb = new StringBuilder();
        foreach (var part in parts)
            sb.Append(part);

        return sb.ToString();
    }
}