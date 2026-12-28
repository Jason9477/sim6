# Jack: CrosswalkWaits

- `Assets/Scripts/City/CrosswalkWaits.cs` puts a few still people on the pavement at the kerb of each crossing, about one in three per corner and way of crossing, at most 500.
- They stand facing across the road they wait to cross, and turn their heads (yaw, up to 12 degrees) while the light is red for them. When it is green they look straight at the road.
- Drawn with Graphics.RenderMeshInstanced: bodies and legs, like Pedestrians.cs. Uses Crossings.GreenLeft, middles and halves, CityView.Seen, CityMap.Ground and Kerb.
- Connection: needs `crossings`, `material`, `bodies` and `legs` set by whoever builds the city, the same way as Pedestrians; nothing else is changed.
- Not sure: they never walk off when the light turns green, they just look at the road; the kerb positions are estimated from halves, not checked against the sidewalk lines.
- Not compiled or tested in Unity by me; the code only uses names I checked with grep.
