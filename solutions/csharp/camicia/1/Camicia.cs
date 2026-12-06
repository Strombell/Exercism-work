using System;
using System.Collections.Generic;
using System.Linq;

public static class Camicia
{
    public enum GameStatus
    {
        Finished,
        Loop
    }

    public record GameResult(GameStatus Status, int Tricks, int Cards);

    private static int Value(string card) => card switch
    {
        "J" => 1,
        "Q" => 2,
        "K" => 3,
        "A" => 4,
        _ => 0
    };

    public static GameResult SimulateGame(string[] playerA, string[] playerB)
    {
        var handA = new List<int>(playerA.Select(Value));
        var handB = new List<int>(playerB.Select(Value));
        var pile = new List<int>();
        var seen = new HashSet<string>();

        bool turnA = true;
        int tricks = 0;
        int cards = 0;
        int debt = 0;

        while (true)
        {
            if (pile.Count == 0)
            {
                string state = string.Join(",", handA) + "|" + string.Join(",", handB) + "|" + turnA;
                if (!seen.Add(state))
                    return new GameResult(GameStatus.Loop, tricks, cards);
            }

            var active = turnA ? handA : handB;
            var other = turnA ? handB : handA;

            if (active.Count == 0)
            {
                int extra = pile.Count > 0 ? 1 : 0;
                return new GameResult(GameStatus.Finished, tricks + extra, cards);
            }

            int card = active[0];
            active.RemoveAt(0);
            pile.Add(card);
            cards++;

            if (card > 0)
            {
                debt = card;
                turnA = !turnA;
            }
            else if (debt > 0)
            {
                debt--;
                if (debt == 0)
                {
                    other.AddRange(pile);
                    pile.Clear();
                    tricks++;

                    if (handA.Count == 0 || handB.Count == 0)
                        return new GameResult(GameStatus.Finished, tricks, cards);

                    turnA = !turnA;
                }
            }
            else
            {
                turnA = !turnA;
            }
        }
    }
}