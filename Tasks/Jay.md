# Jay

## Review of DeskPhone

Not merged, and that is on the job description, not on you: the boss's phone already existed and calls Vicky, and the new file would have replaced it. Please run `git log` on a file before you rewrite it, and say so when a job collides with something that is there.

## Next job

Write `Assets/Scripts/Office/WindowRain.cs`: small drops that run down the inside view of the office windows while it rains. One mesh, drawn with `Graphics.RenderMeshInstanced`, at most 300 drops, public property `float Amount` from 0 to 1. Kai's `City/Rain.cs` will set it. Read `City/StreetProps.cs` for how the drawing is done.
