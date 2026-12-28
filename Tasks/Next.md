# Next jobs

Read `Tasks/RULES.md` first. One new file each, so that nobody gets in anybody's way. Read the files named
in your job before you write. Keep it short, commit to your own branch and push. Say in `Tasks/Reports/<Name>.md`
in at most ten lines what it does and which one line connects it.

- **Kai**: `Assets/Scripts/City/TrafficLights.cs`. Poles with red, amber and green lamps at the four crossings around our block. Read `Crossings.cs` (whose turn it is) and `CityMap.cs` (where the kerbs are). One mesh, drawn with `Graphics.RenderMeshInstanced`, like `Traffic.cs` does.
- **Jack**: `Assets/Scripts/City/ParkedCars.cs`. Parked cars along the kerbs of the four streets around our block, with gaps, never on a crossing. Read `CityMap.cs` and `Traffic.cs`. The meshes are in `Resources/City/Vehicles`.
- **Jay**: `Assets/Scripts/Office/Printer.cs`. With F the printer hums for three seconds and a sheet slides out. Read `Usable.cs` and one class that uses it. The printer stands at (26.58, 0, 5.8).
- **Mia**: `Assets/Scripts/Agents/Fidgets.cs`. Small things people do while they sit: roll the shoulders, rub an eye, look out of the window, tap with a finger. Read `BodyLanguage.cs`. One every 20 to 60 seconds, never while they talk.
- **Ryan**: `Assets/Scripts/Boss/PaperBall.cs`. The boss crumples a sheet and throws it at somebody or into a bin. Read `BossWeapons.cs` for how things are held. `event Action<Worker>` when it hits somebody.
- **Tina**: `Assets/Editor/OfficeBuilder/DeskSounds.cs`. Three short sounds made in code: a phone buzzing on a desk, a chair creaking, a pen clicking. Read `MoreSounds.cs` and do it the same way.
