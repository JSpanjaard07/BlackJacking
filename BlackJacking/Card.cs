namespace BlackJacking;

public class Card
{
    public Suit Suit { get; }
    public Rank Rank { get; }

    public Card(Suit suit, Rank rank)
    {
        Suit = suit;
        Rank = rank;
    }

    public int GetValue()
    {
        if (Rank == Rank.ACE) return 11;
        if (Rank == Rank.JACK || Rank == Rank.QUEEN || Rank == Rank.KING) return 10;

        return (int)Rank;
    }

    public override string ToString()
    {
        string suitSymbol = Suit switch
        {
            Suit.HEARTS => "♥",
            Suit.DIAMONDS => "♦",
            Suit.CLUBS => "♣",
            Suit.SPADES => "♠",
            _ => "?"
        };

        string rankText = Rank switch
        {
            Rank.ACE => "A",
            Rank.JACK => "J",
            Rank.QUEEN => "Q",
            Rank.KING => "K",
            _ => ((int)Rank).ToString()
        };

        return $"{rankText}{suitSymbol}";
    }
}