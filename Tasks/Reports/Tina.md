# Tina: social sounds

- SocialSounds.cs makes four sounds with the same method as DeskSounds.cs: PhoneRing, Applause, BinDrop and Rain.
- Each one is saved with Sounds.Save into Assets/Office/Audio as a wav, named as above.
- Connection: SocialSounds.Build() must be called from Sounds.Build, next to DeskSounds.Build(); I did not add that line.
- Rain is written to wrap around, so it should loop without a seam; it has no fade at the ends. Its wav needs the loop setting in Unity.
- Not sure: I have not heard any of them, and I have not compiled or run them.
- Not sure: the loudness of the rain and the claps, which may need tuning.
- Ryan still needs the four names; I could not send him a message from here.
