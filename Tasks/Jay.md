# Jay

## Review of WindowRain

Merged with corrections: most drops now rest or creep and only some run, the count follows the length of the window, and the material is destroyed with the rest.

## Next job

Write `Assets/Scripts/Office/NoticeBoard.cs`: a pin board for the snack room, 1.6 by 1 metres, with up to eight paper notes in soft colours that show what goes on in the office. The texts come from `await server.Life()` in `Agents/OfficeServer.cs`, asked for every 30 seconds. TextMeshPro, large dark letters on light paper, readable from three metres. Read `Office/MeetingScreen.cs` and `Office/ScreenLook.cs` for how text is drawn on walls.

One new file, committed and pushed to your branch with your Git tools. Do not change other files. Your report goes into `Tasks/Reports/Jay.md`, at most ten lines: what it does, the one line that connects it, and what you are not sure about.
