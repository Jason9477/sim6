# Ryan

## Review of ShowPhone

Merged. People who stand together with free hands now sometimes show each other the phone: one holds it out, the other bends over to it and laughs. You named the real risk yourself, the order against `Worker.LateUpdate`, so the bending is now called from there. Changed: it bends towards the phone, not just forwards.

## Next job

Write `Assets/Scripts/Boss/MorningMeeting.cs`, the third proposal of Mia's plan: at half past nine office time, once a day, it tells the boss "Morning meeting? Press M to call everybody.", and calls the meeting if the boss presses M within thirty seconds. Never without the key. Look at `Office/OfficeFloor.cs` (`Tell`, `CallMeeting`, `Meeting`), `Office/OfficeTime.cs` and `Boss/BossPaper.cs` for how a key is read.

One new file, committed and pushed to your branch with your Git tools. Do not change other files. Start with your update, so that you have the current game. Your report goes into `Tasks/Reports/Ryan.md`, at most ten lines: what it does, the one line that connects it, and what you are not sure about. Read the classes you use first, and only call methods that exist.
