using System;
using UnityEngine;

/// <summary>Data for one symbol. Edit odds and payouts in the Inspector.</summary>
[Serializable]
public class SlotSymbol
{
    public string name;
    public Sprite sprite;
    [Min(1)] public int weight = 1;      // higher = appears more often
    [Min(0)] public int multiplier = 1;  // payout = bet * multiplier
}
