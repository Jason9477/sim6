# Tina: how the office sounds

What it does: the city through the glass, birdsong by day, and a quiet night hum with crickets. `Ambience` fades the three loops. `AmbienceBuilder` builds them into the scene. `MoreSounds` makes the sound clips in code.

Fixed in this step: nothing ever set `Daylight`. It stayed at 1 from Awake, so the night loop never played and nights were silent. `Ambience.Update` now sets it from the computer's clock: it eases up from 6 to 8 and down from 17 to 19, checked every 5 seconds, and it is smoothed like the other volumes.

Checked by reading only: the Night clip in `MoreSounds.cs` is a 12 s loop made with `Loop`, which turns the start to near zero, and its level is set in `Sounds.Save`. Night volume is 0.2 at full dark.

Where things stand: the branch is ready for review. Nothing has been compiled or played in Unity.

Unsure about: the clock uses the computer's time, not the office time that Jay's `OfficeTime` will give. When that exists, switch to it. The hours 6 to 8 and 17 to 19 are a guess. The night volume may need a listen in the game.
