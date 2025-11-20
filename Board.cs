namespace BoxingTcg;

public class Board
{
    public Player P1 { get; set; } = new();
    public Player P2 { get; set; } = new();
    public int Round { get; set; }
    public int Phase { get; set; }
    public int FinalRound { get; set; }
    public int PhaseCount { get; set; }
}