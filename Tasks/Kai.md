# Kai: the city outside, standing still

Read RULES.md first. Look at `Building.City` in `Assets/Editor/OfficeBuilder/Building.cs`: the office is high up in a tower, and outside there are only plain white blocks. It must look like a real modern city by day.

Write `Assets/Editor/OfficeBuilder/CityBuilder.cs` with one entry, `CityBuilder.Build(Transform root)`, that would replace `Building.City`. Keep the same ground height as today.
- Street grid with asphalt, lane markings, zebra crossings, sidewalks and trees, down to the street right below our windows.
- About 60 towers in 8 to 10 different types: glass curtain wall, stone with rows of windows, stepped tops, roof machinery, a few lower buildings with roof gardens. Not all white: glass blue, warm stone, grey, some brick. Facades are textures drawn in code (color, smoothness and normal), with floors 3.6 m high, so that the sizes are right.
- Farther buildings simpler, fading into light haze.
- Under 400,000 triangles and under 40 draw calls together, everything static.

Also write a small static class `Assets/Scripts/City/CityMap.cs` with the center lines of the lanes, the sidewalks and the ground height. Jack uses it for traffic, so write it first.
