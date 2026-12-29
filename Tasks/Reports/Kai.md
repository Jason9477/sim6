# Kai: Puddles

- Puddles.cs in Assets/Scripts/City draws up to 200 flat, dark, shining puddles on the pavement round our block.
- Each puddle has its own size and starts to show at its own level of Wet; they grow as Wet rises and shrink slowly after.
- Public property float Wet (0 to 1, clamped), one disc mesh, drawn with Graphics.RenderMeshInstanced.
- Heights come from CityMap.Height plus a small lift; spots keep clear of the crossings.
- Connection: Weather.cs sets Wet on a Puddles component in the city scene.
- Not sure: the disc uses the Lit material with smoothness 0.9, and the winding is correct for an upward face.
- Not sure: the random spots are placed beside the street lines, so a puddle may sit on a wider lot edge.
- Not tested in Unity.
