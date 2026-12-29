# Tina: GreetingCard

- Assets/Scripts/Office/GreetingCard.cs, a MonoBehaviour for the folded card in a light oak envelope.
- For(name) starts a new card for that person and clears old lines and signers.
- Sign(who, line) adds a trimmed line; returns false if who already signed, the line is blank, or the card has eight lines.
- Recipient and Lines are read-only, so a later script can show the text on the card.
- Connection: whoever places the card on the desk calls For, then Sign for each teammate.
- Not sure: the extra false cases (blank line, full card) go beyond the brief; the card is not yet placed in any scene or built as a prefab.
- Not compiled or tested in Unity.
