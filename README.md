# Unity Slot Game

## Game Overview
A 3-reel slot machine. You start with 500 coins and bet 10, 50 or 100. You win when all three reels match.

| Match | Pays (bet x) |
|---|---|
| 7 7 7 | 100 |
| BAR x3 | 40 |
| Bell x3 | 12 |
| Cherry x3 | 3 |

With the default weights the expected return is 93.6% of each bet.

## Run the WebGL Build
From the `Build/WebGL` folder run `python -m http.server 8000`, then open http://localhost:8000. Opening index.html directly will not work.

## Bonus Features
Bet selection, pull-lever animation, win pulse, coin refill popup.

## Approach
- Results are chosen with a weighted random pick before the reels animate, so animation cannot change the outcome.
- `SlotMachine` controls the game flow, `Reel` animates, `Wallet` holds coins, `SymbolPicker` picks, `SlotSymbol` stores symbol data.
- An editor script builds the scene and the reel prefab.

## AI Assistance
The code was written with help from an AI assistant (Claude).
