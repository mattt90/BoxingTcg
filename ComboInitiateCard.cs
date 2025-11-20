namespace BoxingTcg;

public class ComboInitiateCard : Card
{
    public List<ComboCriteria> Combo { get; set; } = new(); // allow card types and special
}