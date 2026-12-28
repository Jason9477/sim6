# Jay: blinds and meeting room screen

Not compiled and not tested in Unity. I only checked the code by reading it against this folder.

Files, and where they go:
- `New/Scripts/Blinds.cs`, `New/Scripts/MeetingScreen.cs` to `Assets/Scripts/Office/`
- `New/Editor/BlindsBuilder.cs`, `New/Editor/MeetingScreenBuilder.cs` to `Assets/Editor/OfficeBuilder/`

Changes in `Life.cs`, in `Build` (then run Office > Rebuild Office):
1. After `Useful.LightSwitches(office);` add `BlindsBuilder.Build(office);`
2. In the wall screen `foreach`, remove `("Meeting Wall Screen", 1.905f, 9, 26), `
3. After that loop add `MeetingScreenBuilder.Build(Find(office, "Meeting Wall Screen"), floor);`

Placement: the builders place everything themselves, in floor plan coordinates.
- Boss Office switches on the oak wall, between sideboard and display wall, yaw 270: windows (27.101, 1.15, 17.17), corridor (27.101, 1.15, 17.33).
- Meeting Room switches on the wall by the door, yaw 90: windows (11.899, 1.15, 8.17), corridor (11.899, 1.15, 8.33).
- Boss Office cloth: windows at z 20.945 and x 37.445, corridor glass at z 12.07.
- Meeting Room cloth: windows at z 0.055 and x 0.055, corridor glass at z 8.93.
- The screen stays where it is, (11.86, 1.78, 4.5), yaw 90. It replaces the status board there.

How it works:
- 3 seconds each way. F during the movement turns the blinds round smoothly.
- One box, one cloth and one bar per row: 24 objects for all 8 rows. `Blinds` is switched off while nothing moves.
- The cloth has a collider, so nobody is seen or called through a closed blind.
- The Team counts like the status in the boss's view: not idle = working. Vicky is not counted.

My choices, please check:
- RULES.md says the ceiling is at 3.4, but `Building.Height` is 3.6. I used `Building.Height`.
- I made two groups per room, windows and corridor. To drop one, delete its `Switch(...)` call in `BlindsBuilder.Build`.
- The glass doors have no blind, so you can still see in through them.
- The words on Welcome and Ideas are mine. The task gave only the page names.

Unsure about:
- The trees in the corners (36.65, 20.15) and (0.85, 0.85) may push leaves through the closed cloth.
- The window cloth glows a little (0.2) to look like daylight. This needs a look in the real light.
- Closed blinds stop direct sun, but the baked light stays, so the room gets only a bit darker.
- The screen works from 2.6 m at most (`farthest` in `BossController.FindThing`), so not from the head of the table.
