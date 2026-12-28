# Jay: desk phone

- `DeskPhone.cs` is a Usable. It rings at random gaps of 20 to 60 s, for up to 15 s, and then waits again.
- With F the ringing stops and the handset rises 0.12 m, eased, and goes back after 4 s.
- `public event Action Answered` fires when the boss picks up.
- Prompt is "Answer" only while ringing, otherwise empty.
- Connection: add the script to a phone prefab, set `handset` to the handset transform and `ring` to an AudioSource (PhoneBuzz.wav, looped), and Life or Wire must attach it as a Usable.
- Not sure: the handset rise is in parent local space, so it is only right if the handset's parent is not rotated.
- Not sure: nothing else listens to `Answered` yet.
- Not compiled or tested.
