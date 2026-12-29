# Report: RainWatchers (Jack)

- Assets/Scripts/Office/RainWatchers.cs: when OfficeTime.Rain goes above 0.2, two or three free people look at the glass for 25 to 45 seconds, then it rests for 90 seconds.
- Free means idle, ready, no errand, no partner, not talking, not in a meeting, not with the boss, not the secretary, not down.
- Connect with one line in OfficeFloor.Start: gameObject.AddComponent<RainWatchers>().Initialize(this); and set the glass transforms by hand in the inspector.
- Not done: people do not walk to the glass; they only turn their heads (Worker.Glance). Walking needs a server errand "window" or a public walk method on Worker.
- Not done: no talking for a moment at the glass.
- Not tested: I cannot compile or run Unity here, so this has not been compiled or tested in Unity.
- Not sure: the glass transforms need to be at eye height, and the trigger is the edge of rain above 0.2.
