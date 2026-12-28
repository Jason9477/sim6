# Ryan

## Review of your last job

`BinShot.cs` is in the game: a ball in the bin is counted and shown. `FindObjectsSortMode` is out of date in this Unity version; leave it out next time.

## Your next job

Write `Assets/Scripts/Boss/HeadBob.cs`: a very small camera movement for the boss: a step rhythm of at most 1 cm while walking, a short dip on landing after a jump, nothing while sitting or talking. A public bool `On`. Read `BossController.cs`, and move only a local offset, never the camera's own rotation.

One new file, committed and pushed to your branch. Do not change other files. Your report goes into `Tasks/Reports/Ryan.md`, at most ten lines: what it does, the one line that connects it, and what you are not sure about.
