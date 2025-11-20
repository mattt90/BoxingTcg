namespace BoxingTcg;

public class Player
{
    private static Random rng = new Random();
    public List<Card> Deck { get; set; } = new();
    public List<Card> Discard { get; set; } = new();
    public List<Card> ComboDeck { get; set; } = new();
    public List<Card> InPlay { get; set; } = new();
    public Hand Hand { get; set; } = new();
    public int MaxStamina { get; set; }
    public int CurrentStamina { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int HealthRegen { get; set; }

    public void Play(int cardAmount = 3)
    {
        var cardCount = 0;
        var staminaPoints = 0;
        var c = Hand.Current.OrderByDescending(x =>x.StaminaCost).ToList();
        do 
        {
            var card = c[0];
            staminaPoints += card.StaminaCost;
            InPlay.Add(card);
            c.RemoveAt(0);

            c = c.Where(x => x.StaminaCost <= staminaPoints).OrderByDescending(x => x.StaminaCost).ToList();
            cardCount++;
        }
        while (cardCount < cardAmount || c.Count > 0);
    }

    public void Draw()
    {
        if (Deck.Count == 0) 
        {
            Reshuffle();
        }

        var c = Deck[0];
        Hand.Current.Add(c);
        Deck.RemoveAt(0);
    }

    public void DrawHandLimt()
    {
        while (Hand.Current.Count < Hand.HandStartSize)
        {
            Draw();
        }
    }

    public void Reshuffle()
    {
        var n = Discard.Count;
        while (n > 1)
        {
            n--;
            var k = rng.Next(n + 1);
            var value = Discard[k];
            Discard[k] = Discard[n];
            Discard[n] = value;
        }
        Deck.AddRange(Discard);
        Discard.Clear();
    }
}