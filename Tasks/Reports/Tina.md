# Tina: more office sounds and ambience

What it does
- MoreSounds.cs (Editor/OfficeBuilder) makes, in code, BatSwing, BatThump, GunShot, GunClick, BodyFall, Jump, Land, Clap, City (12 s loop), Birdsong (10 s loop), Night (12 s loop) and Murmur1 to Murmur3 (6 s loops, no words). It is called from OfficeBuild.Pieces, after Sounds.Build.
- Ambience.cs (Scripts/Office) fades three loops: city louder near the outer glass, birds only by day, night only when dark. Daylight is a property, 1 by default.
- AmbienceBuilder.cs builds it as one object with three child sources. OfficeBuild.Scene calls it once, after Life.Build.

Where things stand
- Written, committed and pushed on tina/work. Nothing has been compiled or run in Unity by me.
- Loops end at zero or join by blending (City, Night, Birdsong use Sounds.Save or Loop, Murmur uses its own fade).

Unsure about
- Nothing sets Daylight yet. Until a lighting or blinds script sets it, birds play and night is silent.
- Glass distance uses the bounding box of the floor plan (x 0 to 37.5, z 0 to 21), not the exact outline of each room.
- Ambience finds the boss camera with Camera.main. Life.Build tags the eye as MainCamera, so this should hold.
- Levels (cityVolume 0.35, birdVolume 0.25, nightVolume 0.2) are guesses to be tuned by ear.
- Murmur is made from filtered pulses and may sound like a buzz rather than speech.
