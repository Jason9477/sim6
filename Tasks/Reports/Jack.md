# Report: StreetSteam (Jack)

- Assets/Scripts/City/StreetSteam.cs: soft white steam from three grates in the road, one mesh drawn instanced in one call (108 puffs).
- More steam in the early morning (about 4:30 to 10:00) and when OfficeTime.Rain is high; grates out of CityView.Seen are skipped, and nothing is drawn if none is seen.
- Connect with one line where the city is built: gameObject.AddComponent<StreetSteam>() on the same object as Rain.
- Not done: the material is OfficeRuntimeUnlit, and I did not check that it blends, so the puffs may look solid white instead of soft.
- Not tested: I cannot compile or run Unity here, so this has not been compiled or tested in Unity; RainWatchers has not been run in Unity either.
