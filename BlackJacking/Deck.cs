using System;
using System.Collections.Generic;

namespace BlackJacking;

public class Deck
{
    private List<Card> cards = new();
    private Random rng = new();

    public Deck()
    {
        foreach (Suit s in Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank r in Enum.GetValues(typeof(Rank)))
            {
                cards.Add(new Card(s, r));
            }
        }
    }

    public void Shuffle()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            int j = rng.Next(cards.Count);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }

    public Card Draw()
    {
        if (cards.Count == 0)
            throw new Exception("Deck empty");

        Card c = cards[0];
        cards.RemoveAt(0);
        return c;
    }
}