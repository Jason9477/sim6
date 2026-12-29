# Report: MorningMeeting (Ryan)

It is a new class, Assets/Scripts/Boss/MorningMeeting.cs. Once a day, when the office is connected, OfficeTime.Hour reaches 9.5 and no meeting is on, it calls floor.Tell with "Morning meeting? Press M to call everybody.". If the boss presses M within 30 seconds, it calls floor.CallMeeting(). Without the key nothing is called.
Connection: it needs its OfficeFloor set in the inspector, and it reads the M key with the Input System like BossPaper does.
Clock check: the 30 seconds run on real time (Time.time), which is right for a key press. The office clock only sets when the question comes. Before the server sends the clock, OfficeTime shows 10:00, so the Connected check stops a question on start. The clock message may still arrive a moment after Connected, so this is not fully safe.
Not sure: pressing M does not check whether the boss is busy or choosing. If a meeting is running at half past nine, the question waits until it ends. I could not read the server to see the office clock rate. Nothing has been compiled or tested.
