# Jack: parked cars

ParkedCars.cs puts parked cars along both kerbs of the four streets around our block.
Cars stop one stop line (12.5 m) short of each crossing, leave random gaps, and face the way traffic runs on their side.
Drawn with RenderMeshInstanced, only when in sight, like Traffic.
Connection: call `ParkedCars.Make(moving.transform, palette);` in Cityscape.Motion.
Not compiled and not tested in Unity.
Unsure: with four lanes filling the 14 m road, the cars sit on the pavement edge, and street trees at 8.2 m may poke into them.
