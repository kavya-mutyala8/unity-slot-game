using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Game flow: take the bet, pick results, spin, pay out.</summary>
public class SlotMachine : MonoBehaviour
{
    [SerializeField] private SlotSymbol[] symbols;
    [SerializeField] private Reel[] reels;
    [SerializeField] private Button spinButton, betDownButton, betUpButton, refillButton;
    [SerializeField] private Text coinsText, betText, messageText;
    [SerializeField] private GameObject refillPopup;
    [SerializeField] private Image lever;
    [SerializeField] private Sprite leverUp, leverDown;
    [SerializeField] private Animation winAnimation;

    private readonly Wallet wallet = new Wallet();
    private bool spinning;

    private void Start()
    {
        foreach (var reel in reels) reel.Setup(symbols);
        spinButton.onClick.AddListener(() => StartCoroutine(SpinRound()));
        betDownButton.onClick.AddListener(() => { wallet.ChangeBet(-1); Refresh(); });
        betUpButton.onClick.AddListener(() => { wallet.ChangeBet(1); Refresh(); });
        refillButton.onClick.AddListener(() => { wallet.Refill(); refillPopup.SetActive(false); Refresh(); });
        refillPopup.SetActive(false);
        messageText.text = "Press SPIN";
        Refresh();
    }

    private IEnumerator SpinRound()
    {
        if (spinning || !wallet.CanSpin) yield break;
        spinning = true;
        wallet.PlaceBet();
        messageText.text = "Spinning...";
        Refresh();
        lever.sprite = leverDown;

        var results = new int[reels.Length];
        Coroutine last = null;
        for (int i = 0; i < reels.Length; i++)
        {
            results[i] = SymbolPicker.Pick(symbols);
            // Each reel travels further and longer, so they stop left to right.
            last = StartCoroutine(reels[i].Spin(symbols, results[i], 20 + i * 6, 1.6f + i * 0.45f));
        }

        yield return new WaitForSeconds(0.25f);
        lever.sprite = leverUp;
        yield return last;

        Pay(results);
        spinning = false;
        Refresh();
        refillPopup.SetActive(wallet.IsBroke);
    }

    // Win only when every reel shows the same symbol.
    private void Pay(int[] results)
    {
        foreach (int r in results)
        {
            if (r != results[0]) { messageText.text = "No win. Try again!"; return; }
        }
        SlotSymbol symbol = symbols[results[0]];
        int prize = wallet.Bet * symbol.multiplier;
        wallet.Add(prize);
        messageText.text = $"{symbol.name} x3! You win {prize}";
        winAnimation.Play();
    }

    private void Refresh()
    {
        coinsText.text = $"COINS\n{wallet.Coins}";
        betText.text = $"BET\n{wallet.Bet}";
        spinButton.interactable = !spinning && wallet.CanSpin;
        betDownButton.interactable = betUpButton.interactable = !spinning;
    }
}
