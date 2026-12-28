# Kai: Rain

- Rain.cs in Assets/Scripts/City draws soft streaks around the camera, falling in a loop.
- One mesh of two crossed thin quads, drawn with Graphics.RenderMeshInstanced, 900 drops, at most 1023 per call.
- Drops whose x and z lie inside the office footprint (x 0 to 37.5, z 0 to 21) are shrunk to nothing.
- public float Amount (0 to 1) fades the rain in and out over about two seconds, by drawing fewer drops.
- Connection: add Rain to an object in the city scene and set Amount from the weather code (for example Cityscape).
- Not sure: Shader.Find for the URP Unlit shader, and that the RenderMeshInstanced overload with count exists in our Unity 6 version.
- Not sure: rain falls from y 0 to 6 only, because the city ground is at y -42; it may look wrong from high floors.
- Not sure: the camera is taken from Camera.main when no eye is set.
- Not tested in Unity.
