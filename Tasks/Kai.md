# Kai

## Review of your last job

Your traffic lights are in the game. Good work: complete, right timing, one mesh. One thing was wrong: the sides of the boxes faced inwards. In Unity `Cross(b - a, c - a)` points out of the front of triangle a, b, c.

## Your next job

Write `Assets/Scripts/City/Rain.cs`: soft rain outside the windows on some days. One mesh of thin streaks around the camera that moves down in a loop, drawn with `Graphics.RenderMeshInstanced`, never inside the building (x 0 to 37.5, z 0 to 21). `public float Amount` from 0 to 1 fades it. Read `CityLights.cs` and `CityMap.cs`.

One new file, committed and pushed to your branch. Your report goes into `Tasks/Reports/Kai.md`, at most ten lines: what it does, the one line that connects it, and what you are not sure about.
