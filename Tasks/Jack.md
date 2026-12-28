# Jack

## Review of your last job

The parked cars were not merged. They stood on the pavement, inside the street trees at 8.2 m. The road is 14 m wide and its four lanes fill it, so there is no room to park. That was our mistake in planning, not yours: you said it in your report, which helped. Your traffic fix is in the game.

## Your next job

Write `Assets/Scripts/City/StreetProps.cs`: small things on the pavement around our block that make a street look used: litter bins, a post box, bicycle stands with a few bicycles, a news stand. Between 9 m and 11.5 m from the middle of the street, never within `CityMap.StopLine` of a crossing. One mesh per kind, drawn with `Graphics.RenderMeshInstanced`. Read `CityMap.cs` and `TrafficLights.cs`.

One new file, committed and pushed to your branch. Your report goes into `Tasks/Reports/Jack.md`, at most ten lines: what it does, the one line that connects it, and what you are not sure about.
