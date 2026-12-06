public static class SquareRoot
{
    public static int Root(int number)
    {
        long low = 1;
        long high = number;

        while (low <= high)
        {
            long mid = (low + high) / 2;
            long square = mid * mid;

            if (square == number)
                return (int)mid;
            else if (square < number)
                low = mid + 1;
            else
                high = mid - 1;
        }

        return (int)high;
    }
}