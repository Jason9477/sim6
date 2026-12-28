# Jack: city check (not done)

## What I checked
- Merge conflict in Assets/Scripts/City/Cityscape.cs (Vehicle function): kept the runtime version, VehicleMeshes.Make(name). The Resources load from main is gone from this branch.
- Read the code only. I could not open Unity, so nothing here was compiled or tested in Unity.

## Meshes without the build menu step
- Cityscape asks VehicleMeshes.Make for all 12 names (hatchback, saloon, suv, van, taxi, bus, each _0 and _1). The names match the Models table in VehicleMeshes.cs.
- No code loads City/Vehicles from Resources any more. The editor tool VehicleBuilder.cs still exists but the game does not need it.
- Unverified: that the meshes show in Unity.

## Cars turning at corners: NOT implemented
- Traffic.cs drives each car along a straight lane from From to To. Lanes come from CityMap.Lanes, which are straight lines across the whole grid. Nothing turns a car.
- A car at the end of a lane wraps back to the start of the same lane (At -= Length). It does not go round a corner.
- The rounded Loop() in Cityscape.cs is used only for the helicopter route, not for cars.
- To fix: build lanes that turn at each crossing, or hand cars from one lane to the next at the corners.

## Unsure
- Whether the wrap jump is hidden: lane ends are about 4 blocks out, beyond the 300 m sight distance, so it should not show.
- Whether the merge conflict fix matches what the others expect.
