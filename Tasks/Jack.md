# Jack: the city outside, everything that moves

Read RULES.md first, then Kai.md. Kai is making the streets and writes the lanes and sidewalks into `Assets/Scripts/City/CityMap.cs`. If it is not there yet, start with the aircraft and birds and read it later. Do not change Kai's files.

Write in `Assets/Scripts/City/`, with the models built in code in `Assets/Editor/OfficeBuilder/CityLifeBuilder.cs`:
- `Traffic.cs`: about 80 cars, taxis, vans and buses that keep their lane and distance, and stop at red lights. Drawn with instancing.
- `Pedestrians.cs`: about 150 very simple walking people on the sidewalks and crossings. They are 60 m or more away, so few triangles.
- `Aircraft.cs`: now and then an airliner high up, and a helicopter that flies past between the towers with turning rotors and a soft sound.
- `Birds.cs`: two or three small flocks that circle and glide, and sometimes pass close to the windows.

Everything together under 1 ms per frame on the main thread. No physics.
