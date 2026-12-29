# Report: MorningMeeting (Ryan)

It is a new class, Assets/Scripts/Boss/MorningMeeting.cs. Once a day, when OfficeTime.Hour reaches 9.5 and no meeting is on, it calls floor.Tell with "Morning meeting? Press M to call everybody.". If the boss presses M within 30 seconds, it calls floor.CallMeeting(). Without the key nothing is called.
Connection: it needs its OfficeFloor set in the inspector, and it reads the M key with the Input System like BossPaper does.
Not sure: the 30 seconds run on real time, while the office clock runs faster. Pressing M does not check whether the boss is busy or choosing. If a meeting is running at half past nine, the question waits until it ends. Nothing has been compiled or tested.
