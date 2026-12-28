# Tina: evening

Read RULES.md first.

The office only knows day today. Add a calm evening.

1. `Assets/Scripts/Office/DayTime.cs`: one place that knows how light it is outside, from day to evening, and changes it over about 8 seconds: sun, sky, ambient light, exposure, city windows if they exist. Read `Lighting.cs` and `OfficeArt.cs` first. The light in the rooms is baked, so be clear in your report about what follows and what does not, and find an honest way that still looks right.
2. A wall panel by the door of the Boss Office: F changes between Day and Evening, with a soft click.
3. In the evening the desk lamps matter: each desk in the studios gets a small lamp like yours on the boss's desk, but without its own real light (glow and a cheap fake light pool on the desk only), switched on while somebody sits there.
