using System.Collections.Generic;

namespace BlackJacking;

public class Hand
{
    private List<Card> cards = new();

    public List<Card> Cards => cards;

    // NEW: track elimination
    public bool IsOut { get; set; } = false;

    public void Add(Card card)
    {
        cards.Add(card);
    }

    // NEW: clear hand between rounds
    public void Clear()
    {
        cards.Clear();
    }

    public int GetValue()
    {
        int total = 0;
        int aceCount = 0;

        foreach (var c in cards)
        {
            total += c.GetValue();

            if (c.Rank == Rank.ACE)
                aceCount++;
        }

        while (total > 21 && aceCount > 0)
        {
            total -= 10;
            aceCount--;
        }

        return total;
    }

    public override string ToString()
    {
        if (cards.Count == 0)
            return "(empty)";

        return string.Join("\n", cards);
    }

    public string GetFirstCardString()
    {
        return cards.Count > 0 ? cards[0].ToString() : "";
    }
}