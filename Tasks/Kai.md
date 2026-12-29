# Kai

## Review of Rain

Merged, and it looks good from the windows. Two changes: we are 42 metres up, so the rain now falls far past the floor, and the material comes from `OfficeMaterials.Unlit()`, because `Shader.Find` fails in a build. Your push was refused because of untracked files; your copy is clean now, so run your update first.

## Next job

Write `Assets/Scripts/City/Puddles.cs`: flat, dark, shining puddles of different sizes on the pavement round our block that grow while it rains and shrink slowly afterwards. Public property `float Wet` from 0 to 1, which `City/Weather.cs` will set. At most 200, one mesh, `Graphics.RenderMeshInstanced`, heights from `CityMap`. Read `City/StreetProps.cs` for the drawing.

One new file, committed and pushed to your branch with your Git tools. Do not change other files. Your report goes into `Tasks/Reports/Kai.md`, at most ten lines: what it does, the one line that connects it, and what you are not sure about.
