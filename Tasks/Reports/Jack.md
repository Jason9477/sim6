# Jack: life in the city

Branch: jack/work. Not compiled and not run in Unity: I have no way to do that here.

## What it does

- Cars: VehicleMeshes (Assets/Scripts/City) builds hatchback, saloon, SUV, van, taxi and bus as rounded
  meshes at runtime, two paints each. Body, glass, wheels and trim are submesh 0 (palette colour);
  lamps are submesh 1. No editor step is needed.
- Traffic: each car is drawn with the body and the lamp submesh. `Night` (0 to 1) makes the lamps glow.
  Only cars in view get a matrix; all cars keep moving so none of them jumps. Cars keep full size
  at the ends of the lanes; they are simply out of sight there (the lane ends are about 340 m away).
- People: four figures instead of six. Every second person can walk in a pair, side by side, same pace
  and steps. People out of view keep walking but are not drawn.
- Aircraft: the helicopter flies a loop of four streets at 16 m with no pause and no fade at the joins.
  The airliner leaves a faint trail (TrailRenderer, 12 s).
- Birds: flocks out of view are not drawn. The first flock circles closer to the tower, about 3 m
  from the glass, so it sometimes passes the windows.
- CityView: a stateless check (in front of the camera or just beside it, within reach).

## Where things stand

- Cars do not turn at corners yet. They still run along straight lanes, so the turn part of the brief
  is not done. Cars jump from one end of a lane to the other, out of sight.
- VehicleBuilder in Assets/Editor/City is now unused; it can be removed by whoever owns it.
- Nothing sets `Traffic.Night` yet; it stays at 0 (day).
- The airliner trail uses Shader.Find("Sprites/Default"); if that shader is stripped from the build the
  trail will fail. Needs checking.

## Unsure

- Per-instance cull: I only skip the matrices and the draw, not the car simulation. The 0.6 ms budget
  is not measured.
- RenderMeshInstanced with the count argument: I assumed the Unity 6 overload.
- Emission on the lamp material depends on the OfficeRuntimeLit shader having the emission keyword.
- Birds: the change to the flock radii is in Cityscape, not in Birds.cs (the commit message for Birds
  says otherwise).
- Cityscape.cs was touched in Motion, Person and MakeAircraft; Kai may need to merge around it.
