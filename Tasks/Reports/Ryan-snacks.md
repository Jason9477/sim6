# Ryan: the snack room

Not compiled and not tried in Unity. Checked by reading only.
Files: `New/Scripts/Fridge.cs` (door, light), `Snack.cs` (a bottle, can or apple), `SnackHand.cs` (the hand that holds it) to `Assets/Scripts/`; `New/Editor/FridgeBuilder.cs`, `FruitBuilder.cs` to `Assets/Editor/OfficeBuilder/`.
F takes a drink or an apple, 4 more presses finish it. It comes back once the boss is 12 m away. The fridge shuts itself when the boss is 4 m away.

## Placing (line numbers are those of the untouched files; work from the bottom up)
- `Rooms.cs` 191: `Put("SnackFridge", 17.59f, 0, 7.4f, 90);` It replaces the closed `DrinksFridge` in the same spot. The hinge is on the corridor side.
- `Rooms.cs` 207: `Put("SnackBowl", 14.9f, 0.93f, 5.2f, 30);` It replaces `FruitBowl` on the island. The wall counter has no free place.
- `OfficeBuild.cs`, after 28: `FridgeBuilder.Build(); FruitBuilder.Build();`
- `Life.cs`, after 101: `FridgeBuilder.Install(office, boss); FruitBuilder.Install(office);`
- `Sounds.cs` 10 and 206: `public const int Rate`, `public static void Save` (Tina needs the same).
- The old pieces in `Fixtures.cs` 80-88 and 111-135 can go. Then run Office > Rebuild Office, which also bakes the light.

## `BossController.cs` (needed, or the new scripts do not compile)
- after 76: `public Snack Snack { get; private set; }     // never together with the mug`
  and `public bool HandsFull => HasMug || Snack != null;`
- after 174: `public void HoldSnack(Snack snack) => Snack = snack;`
- 192: `else if (Thing != null && (Snack == null || Thing.Prompt(this).Length > 0))`
- after 203: `else if (Snack != null) { Sipped?.Invoke(); }`

## `BossBody.cs`
- 56: `void OnSipped() => sipSince = boss.HasMug ? Time.time : sipSince;`
- 69: `!boss.HasMug` becomes `!boss.HandsFull`
- after 75: `if (boss.Snack != null) { return; }     // SnackHand has the hand`

## So that mug and snack never meet
- `CoffeeMachine.cs` 49: `boss.HasMug` becomes `boss.HandsFull`
- `CupPlace.cs` 27: `return boss.Snack != null ? "" : boss.HasMug ? ...` (the rest stays)
- `BossHud.cs` 198: `boss.HasMug` becomes `boss.HandsFull`; after 243: `else if (boss.Snack != null) { Card(boss.Snack.Title, "", boss.Snack.Taste); }`

## Unsure
- How the hand sits on the bottle, can and apple. Tune `held`, `lip`, `grip` on `Snack` and `gripTurn` on `SnackHand` in play mode.
- Brightness: lamp 0.8 and lining 0.45 in `FridgeBuilder` are estimates.
- The door swings through a boss who stands closer than about 0.8 m, like the other doors do.
- From 2 m away the arm is too short, so the bottle glides the last bit into the hand.
- 40 drinks and 6 apples are separate objects with shared meshes and instanced materials; the 80 drinks behind are one piece.
- RULES.md says the ceiling is at 3.4, `Building.Height` says 3.6. The cabinet follows `Building.Height`.
