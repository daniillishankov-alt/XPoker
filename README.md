# XPoker

XPoker is a single-player poker-inspired scoring game written in C#. Build poker hands, earn points, and reach the target score in each of three rounds.

## Requirements and running

- For the console game: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). If using a newer SDK, also install the .NET 8 runtime.
- For the Windows Forms project: Windows and the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

Clone the repository, open a terminal in its root directory, and start the playable console game:

```sh
git clone https://github.com/daniillishankov-alt/XPoker.git
cd XPoker
dotnet run --project XPoker/XPoker.csproj
```

The Windows Forms project can be started on Windows with:

```sh
dotnet run --project WF_XPoker/WF_XPoker.csproj
```

The Windows Forms project currently opens an empty window; gameplay is implemented in the console application. Alternatively, open `XPoker.sln` in Visual Studio and set the desired project as the startup project.

## How to play

Each round has a shop followed by up to five hands. Reach 300, 600, and 900 points in rounds 1, 2, and 3 respectively. If you run out of hands before reaching the target, the game ends.

In the shop, enter an item number to buy it or `s` to start the round. Each hand starts with eight cards and four discard actions:

- `s`: select up to five cards by their 1-based numbers, separated by spaces or commas. Enter an empty selection to clear it.
- `d`: enter card numbers to replace them. Each discard action consumes one of the four discards, regardless of how many cards are replaced.
- `p`: play the selected cards. With no selection, the best five-card hand is evaluated from all eight cards.
- `q`: quit the round.

After winning a round, enter `n` to continue. A new deck is shuffled for each hand.

## Scoring

The highest-ranked applicable hand determines its base chips and multiplier:

| Hand | Base chips | Base multiplier |
| --- | ---: | ---: |
| High Card | 5 | 1 |
| One Pair | 10 | 2 |
| Two Pair | 20 | 2 |
| Three of a Kind | 30 | 3 |
| Straight | 30 | 4 |
| Flush | 35 | 4 |
| Full House | 40 | 4 |
| Four of a Kind | 60 | 7 |
| Straight Flush | 100 | 8 |
| Royal Flush | 100 | 10 |

The score is **total chips × total multiplier**. Add the values of the cards contributing to the combination to its base chips. Only the matching cards count for pairs and other groups, and only the highest card counts for High Card; all five cards count for straights and flushes. Number cards are worth their face value, 10 and face cards are worth 10 chips, and aces are worth 11 chips.

For example, a pair of kings scores `(10 + 10 + 10) × 2 = 60` points before special-card effects. Aces can also be low in an A-2-3-4-5 straight.

Special cards affect the score when they contribute to the combination:

- **Bonus:** adds 10 chips to the card's value.
- **Mult:** adds 1 to the hand multiplier.
- **Glass:** has a 20% chance to double the hand multiplier; multiple triggers multiply together.
- **Wild:** matches any suit when evaluating a flush.

Glass effects are random, so the predicted score can differ from the score actually played.

The shop offers enhancements, but their advertised bonuses are not currently applied to hand scores. Purchases still cost money.

## Technologies

- C# and .NET 8 for the console game and game logic.
- Windows Forms and .NET 9 for the unfinished Windows desktop interface.
- xUnit, Microsoft.NET.Test.Sdk, and Coverlet for the test project.

Run the tests with the .NET 9 SDK:

```sh
dotnet test XPokerTest/XPokerTest.csproj
```
