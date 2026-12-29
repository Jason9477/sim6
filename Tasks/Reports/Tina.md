# Tina: RoomSounds

Note: this commit replaced my earlier RoomTone report by mistake. That text is still in commit a052a00, under Tasks/Reports/Tina.md.

- RoomSounds.Build() makes four 8-second loops with Sounds.Save: ToneStudio, ToneMeeting, ToneSnack, ToneCorridor.
- Air is filtered noise run around the loop twice, as in SocialSounds.Rain, so it joins with no seam.
- Hums use whole cycles in 8 seconds, so they join too. Keys and cups are placed with wrap-around.
- Connection: the names match the clip names RoomTone's Room entries need, once the clips are loaded with Sounds.Load.
- Not sure: Sounds.Save scales every clip to the same peak, so ToneMeeting may be as loud as the others; only RoomTone's volume controls it.
- Not sure: the mix levels between hiss, keys and cups were set by ear-free estimates and have not been heard.
- Not tested: I cannot run Unity here.
