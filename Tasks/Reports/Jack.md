# Report: StreetSteam (Jack)

- Assets/Scripts/City/StreetSteam.cs: soft white steam from three grates in the road, one mesh drawn instanced in one call (108 puffs).
- More steam in the early morning (about 4:30 to 10:00) and when OfficeTime.Rain is high; grates out of CityView.Seen are skipped, and nothing is drawn if none is seen.
- Connect with one line where the city is built: gameObject.AddComponent<StreetSteam>() on the same object as Rain.
- Alpha: OfficeRuntimeUnlit is a Resources asset that is not in my copy, so I could not read its blend settings. StreetSteam now sets its own material to transparent (alpha 0.5) in code, so it does not depend on that asset.
- Not tested: I cannot compile or run Unity here, so this has not been compiled or tested in Unity; RainWatchers has not been run in Unity either.
