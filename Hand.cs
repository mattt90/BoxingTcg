namespace BoxingTcg;

public class Hand
{
    public List<Card> Current { get; set; } = new();
    public int HandStartSize { get; set; } = 5;
}