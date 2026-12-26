/// <summary>Keeps the player's coins and the selected bet.</summary>
public class Wallet
{
    private static readonly int[] Bets = { 10, 50, 100 };
    private int betIndex;

    public const int StartingCoins = 500;
    public int Coins { get; private set; } = StartingCoins;
    public int Bet => Bets[betIndex];
    public bool CanSpin => Coins >= Bet;
    public bool IsBroke => Coins < Bets[0];

    public void ChangeBet(int direction)
    {
        betIndex = (betIndex + direction + Bets.Length) % Bets.Length;
    }

    public void PlaceBet() => Coins -= Bet;
    public void Add(int amount) => Coins += amount;
    public void Refill() { Coins = StartingCoins; betIndex = 0; }
}
