# Kai: the city outside

The view through the glass is the weakest part of the game. It is made while playing by `Assets/Scripts/City/Cityscape.cs` from boxes. Replace it with a city that is built once in the Editor and looks real from the office, which is the 12th floor: the street lies 42 m below.

- `Assets/Editor/City/CityBuilder.cs`, `public static void Build(Transform root)`, with as many helper files next to it as you like. Meshes are saved as assets and joined per block, so that the whole city needs fewer than 60 draw calls. Use `CityMap` for where streets, pavements and buildings are, and keep its public members, because traffic and pedestrians use them.
- Three rings. Near (up to 120 m): 12 to 18 buildings in 5 types with real depth: window frames set back 0.25 m, ledges, a ground floor with shop fronts and awnings, roofs with parapets, air conditioning, water tanks, stairs and gardens. Middle (to 350 m): simpler fronts whose windows come from a texture. Far (to 900 m): a skyline of towers of different heights that fades into the haze.
- Windows need variety: draw facade textures in code (base colour, smoothness, and a second one for lit windows at night), 1024 px, tiling, 5 types: glass tower, white stone, brick, concrete, dark metal. Per building a slightly different tint. `public Material[] windows` on a small component `CityLights` with `public float Night { get; set; }` that raises the glow of the lit windows and street lamps smoothly (material property, no per-building objects).
- On the ground: asphalt with lane marks and zebra crossings, kerbs, pavements with slabs, trees with trunks and clustered leaves in two shades, street lamps, benches, bus stop, a small park with paths and a pond, a river or a wide avenue in the distance.
- Nothing flat and single coloured, nothing that repeats visibly, and no shape that floats. Colours are calm and natural.
- Delete `Cityscape.cs` in the end, and say in your report what `OfficeBuild` has to call.
