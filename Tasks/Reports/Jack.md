# Jack: Umbrellas

- `Assets/Scripts/City/Umbrellas.cs` draws an umbrella over each person who waits at a crossing, in five colours picked at random per person.
- `Open` (0 to 1, property) sets how far they are open: 0 is furled and small at hand height, 1 is open at 2.1 m. The change is eased with SmoothStep.
- Drawn with Graphics.RenderMeshInstanced, one call per colour, like CrosswalkWaits. Uses CityView.Seen and Camera.main.
- Connection: needs `feet`, `facings`, `materials` (five) and `canopy` set by the builder, and `Weather` sets `Open`. The one line needed in CrosswalkWaits is a public getter for each waiter's At and Facing (e.g. `public Vector3[] Feet` and `public Quaternion[] Facings`, filled in Awake). I did not change it.
- Not sure: the height and the size of the furled canopy are guesses; the canopy mesh must be built with its base at the origin.
- Not compiled or tested in Unity by me; the code only uses names I checked by reading the files.
