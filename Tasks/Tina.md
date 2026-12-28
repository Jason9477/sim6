# Tina: how the office sounds

Our sounds are made in code, see `Assets/Editor/OfficeBuilder/Sounds.cs` (`Save`, `Bell`, `Step`, `Air`). Write `Assets/Editor/OfficeBuilder/MoreSounds.cs` with `public static void Build()` that saves these as short, natural sounds at the same volume level as the others:

- `BatSwing` (a soft whoosh, 0.35 s), `BatThump` (a dull thud with a wooden knock), `GunShot` (a sharp crack, a low thump and a short room echo, 0.9 s), `GunClick`, `BodyFall` (a soft thud with cloth), `Jump`, `Land`.
- `City` (a 12 s seamless loop heard through closed windows: low traffic, now and then a faraway horn), `Birdsong` (10 s loop, sparse), `Night` (12 s loop: very quiet hum and faint crickets).
- `Murmur1` to `Murmur3`: 6 s loops of soft, unintelligible talking from another room, made from filtered pulses with a speech rhythm, with no words. `Clap`.
- `Assets/Scripts/Office/Ambience.cs`: a MonoBehaviour with `AudioSource city, birds, night`, `float window` (how close the boss is to the outer glass, computed from the camera position with the floor plan in RULES.md) and `public float Daylight { get; set; }` (0 at night, 1 in the day). It fades the three smoothly: city louder near the glass, birds only by day, night only when dark.
- `Assets/Editor/OfficeBuilder/AmbienceBuilder.cs`: `public static Ambience Build(Transform root)`.

Every sound must be free of clicks: start and end at zero, and loops must join seamlessly.
