using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        var sb = new StringBuilder();
        bool upperNext = false;

        foreach (char c in identifier)
        {
            if (c == ' ')
            {
                sb.Append('_');
            }
            else if (char.IsControl(c))
            {
                sb.Append("CTRL");
            }
            else if (c == '-')
            {
                upperNext = true;
                continue;
            }
            else if (c >= 'α' && c <= 'ω')
            {
                // грецькі малі літери пропускаємо
            }
            else if (char.IsLetter(c))
            {
                sb.Append(upperNext ? char.ToUpper(c) : c);
            }

            upperNext = false;
        }

        return sb.ToString();
    }
}