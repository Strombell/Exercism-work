using System;

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        var result = new int[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int neighbors = 0;

                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;

                        int nr = r + dr;
                        int nc = c + dc;

                        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
                            neighbors += matrix[nr, nc];
                    }
                }

                bool alive = matrix[r, c] == 1;

                if (alive && (neighbors == 2 || neighbors == 3))
                    result[r, c] = 1;
                else if (!alive && neighbors == 3)
                    result[r, c] = 1;
                else
                    result[r, c] = 0;
            }
        }

        return result;
    }
}