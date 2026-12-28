# Jay: WindowRain

- Adds `Assets/Scripts/Office/WindowRain.cs`, one component per window pane.
- Up to 300 drops run down the inside of the glass, drawn with one mesh and `Graphics.RenderMeshInstanced`.
- Set the pane with the serialized fields: `corner` (bottom corner), `across` (bottom edge), `height`, `inside` (into the room).
- Connection: Kai's `City/Rain.cs` sets `WindowRain.Amount` (0 to 1); the number of drops shown follows it.
- Not sure: the pane fields have no default position, so each window needs its values set in the scene or by the builder.
- Not sure: the drops assume the up axis is world Y and the glass is vertical.
- Not sure: drops are not tied to real rain streaks; they fall at a constant speed and start shown only once Amount rises.
- Not compiled or tested in Unity.
