# Jack: life in the city

`Assets/Scripts/City` has traffic, crossings, pedestrians, aircraft and birds, drawn as boxes seen from 42 m above. Make them look and move like the real thing. Kai works on the buildings and streets at the same time: only use the public members of `CityMap`, and do not change that file.

- Cars: 5 bodies (hatchback, saloon, SUV, van, taxi) and a bus, with rounded shapes, dark windows, wheels, lights. Meshes are built in the Editor by `Assets/Editor/City/VehicleBuilder.cs`, one mesh and few materials each, drawn with GPU instancing (`Graphics.RenderMeshInstanced`) and a colour per car. They keep their distance, brake softly before crossings and red lights, turn at corners along a curve and never jump or overlap.
- `public float Night { get; set; }` on `Traffic`: headlights and red tail lights glow when it is dark, as small emissive quads in the mesh.
- People: 4 simple but well-proportioned figures, 1.7 m, with legs that swing by a vertex offset or by two alternating meshes, walking on both pavements at different speeds, waiting at crossings, some in pairs.
- One airliner high up with a faint trail every few minutes, one helicopter with a turning rotor on a wide loop, a flock of birds that turns together and sometimes passes close to the windows.
- Less than 0.6 ms on the main thread in all: fixed arrays, no memory per frame, nothing updated that is behind the camera or hidden.
