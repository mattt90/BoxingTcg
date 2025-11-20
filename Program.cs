using BoxingTcg;

var board = new Board
{
    P1 = CreatePlayer(CreateDeck(), CreateComboDeck()),
    P2 = CreatePlayer(CreateDeck(), CreateComboDeck()),
    FinalRound = 9,
    PhaseCount = 5
};

var game = new Game
{
    Board = board
};

game.Play();

Player CreatePlayer(List<Card> deck, List<Card> comboDeck)
{
    return new Player
    {
        MaxHealth = 200,
        MaxStamina = 5,
        CurrentStamina = 5,
        Health = 200,
        HealthRegen = 50,
        ComboDeck = comboDeck,
        Deck = deck,
    };
}

List<Card> CreateDeck()
{
    return new List<Card> 
    {
        CreateCard("Body Jab", bodyAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Body Jab", bodyAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Body Jab", bodyAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Body Jab", bodyAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Body Jab", bodyAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Head Jab", headAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Head Jab", headAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Head Jab", headAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Head Jab", headAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Head Jab", headAttack: 10, staminaCost: 1, punchTypes: new List<PunchType> { PunchType.Jab }),
        CreateCard("Head Cross", headAttack: 20, staminaCost: 2, punchTypes: new List<PunchType> { PunchType.Cross }),
        CreateCard("Head Cross", headAttack: 20, staminaCost: 2, punchTypes: new List<PunchType> { PunchType.Cross }),
        CreateCard("Body Cross", bodyAttack: 20, staminaCost: 2, punchTypes: new List<PunchType> { PunchType.Cross }),
        CreateCard("Body Cross", bodyAttack: 20, staminaCost: 2, punchTypes: new List<PunchType> { PunchType.Cross }),
        CreateCard("Body Hook", bodyAttack: 30, staminaCost: 3, punchTypes: new List<PunchType> { PunchType.Hook }),
        CreateCard("Body Hook", bodyAttack: 30, staminaCost: 3, punchTypes: new List<PunchType> { PunchType.Hook }),
        CreateCard("Head Uppercut", headAttack: 40, staminaCost: 4, punchTypes: new List<PunchType> { PunchType.Uppercut }),
        
        CreateCard("Slip", bodyDefense: 10, staminaCost: 1),
        CreateCard("Slip", bodyDefense: 10, staminaCost: 1),
        CreateCard("Slip", bodyDefense: 10, staminaCost: 1),
        CreateCard("Weave", bodyDefense: 20, staminaCost: 2),
        CreateCard("Weave", bodyDefense: 20, staminaCost: 2),
        CreateCard("Weave", bodyDefense: 20, staminaCost: 2),
        CreateCard("Pull back", defense: 30, staminaCost: 4),
        CreateCard("Duck", headDefense: 10, staminaCost: 1),
        CreateCard("Dip", headDefense: 20, staminaCost: 2),
    };
}

List<Card> CreateComboDeck()
{
    return new List<Card> {};
}

Card CreateCard(
    string name,
    int bodyDefense = 0,
    int headDefense = 0,
    int defense = 0,
    int health = 0,
    int bodyAttack = 0,
    int headAttack = 0,
    int attack = 0,
    int trueDamage = 0,
    int staminaCost = 1,
    List<PunchType>? punchTypes = null)
{
    return new Card
    {
        Name = name,
        BodyDefense = bodyDefense,
        BodyAttack = bodyAttack,
        HeadDefense = headDefense,
        HeadAttack = headAttack,
        Defense = defense,
        Attack = attack,
        TrueDamage = trueDamage,
        Health = health,
        StaminaCost = staminaCost,
        Types = punchTypes ?? new(),
    };
}