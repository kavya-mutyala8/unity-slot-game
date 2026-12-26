using UnityEngine;

/// <summary>Weighted random choice. Every spin is independent of earlier spins.</summary>
public static class SymbolPicker
{
    public static int Pick(SlotSymbol[] symbols)
    {
        int total = 0;
        foreach (var s in symbols) total += s.weight;

        int roll = Random.Range(0, total); // 0 to total-1
        for (int i = 0; i < symbols.Length; i++)
        {
            roll -= symbols[i].weight;
            if (roll < 0) return i;
        }
        return symbols.Length - 1;
    }
}
