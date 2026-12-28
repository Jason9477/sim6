# Report: RoomTone (Tina)

- Assets/Scripts/Office/RoomTone.cs: a looping quiet background per room (studio, meeting room, snack room, corridor).
- It finds the room from the camera's floor position (x, z) and crossfades to it over one second; rooms with no entry (boss office, bathroom, reception) fade to silence.
- Connection: add RoomTone to a persistent object in the scene and fill its Rooms array in the inspector, with the same clips as Ambience (Ambience has no room tone clip field of its own, so I could not read its clips in code).
- Not sure: the floor rectangles (studio x 0 to 27, z 12 to 21; meeting room x 0 to 12, z 0 to 9; snack room x 12 to 18, z 0 to 9; corridor x 0 to 37.5, z 9 to 12) follow the floor plan; the crossfade is linear, not eased; the Rooms array must be wired or Update will fail.
- Not compiled or tested in Unity.
