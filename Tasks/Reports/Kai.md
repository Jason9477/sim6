# Report: MeetingManners (Kai)

- File: `Assets/Scripts/Agents/MeetingManners.cs`, one new class, no other file changed.
- During a meeting, every 4 to 6 seconds, one listener nods (60%) or two listeners glance at each other for 1.5 seconds.
- Speaker is never picked; only seated listeners at the table who are not down are used.
- Uses `Worker.AtMeeting`, `IsSeated`, `IsDown`, `Express("nod")`, `Glance`, `HeadPosition`, and `OfficeFloor.Meeting`, `Speaker`, `Workers`.
- Connection: OfficeFloor.Start needs `gameObject.AddComponent<MeetingManners>().Initialize(this);`. Not added here, as the job said not to change other files.
- Not sure: the gap is set per tick, so the four-second minimum holds; the look may overlap a nod from the boss-greeting code.
- Not compiled or run in Unity; the calls were checked against the code only.
