# Ryan

## Review of HeadBob

Not merged: `BossController` already has a step rhythm and a landing dip (look for `stride` and `dip`), and two of them would add up. The code itself was fine. Search for what exists first.

## Next job

Write `Assets/Scripts/Boss/PhonePhoto.cs`: while the boss holds the phone, a public method `Take()` hides the interface for one frame, saves what the camera sees as a PNG under `Application.persistentDataPath/Photos`, and shows a short white flash on a CanvasGroup. Read `Boss/PhonePanel.cs` and `Boss/BossController.cs` (`PhoneOut`) first.

One new file, committed and pushed to your branch with your Git tools. Do not change other files. Your report goes into `Tasks/Reports/Ryan.md`, at most ten lines: what it does, the one line that connects it, and what you are not sure about.
