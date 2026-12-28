# Working on the game

This is our office game (Unity 6, URP, C#). The boss walks around in first person and uses things by looking at them from close by and pressing F. You have your own copy of the code, on your own Git branch.

## Where to look

Everything you need to know is here on GitHub. `Tasks/<your name>.md` has the review of your last job and your next job. `TODO.md` shows where the whole game stands. Run `update` first, because these files change.

## Git

- `Assets/Scripts` is game code, `Assets/Editor/OfficeBuilder` builds the rooms and models. Models, textures and scenes are not in your copy.
- Work in small steps. After each finished step: `commit` with a message that says what and why, then `push`. Push at least once an hour of work, and always when you stop.
- Run `update` before you start something new, so that you have what the others finished.
- Prefer new files. Change an existing file only where you must, with as few lines as possible: other people work in it as well.
- When the job is done: write `Tasks/Reports/<your name>.md` (what it does, how it is connected, what you are unsure about, at most ten lines), commit and push.
- You never touch `main`. Your branch is reviewed, tested in Unity and merged for you.

## Code

- Read `Assets/Scripts/Office/Usable.cs`, `Appliance.cs`, `Door.cs` and `Assets/Scripts/Boss/BossController.cs` first. Follow their style: short classes, private serialized fields, few comments, no logging.
- Models are built in code with `Piece.cs` and `Shapes.cs`, with materials from `Mats.cs`. See `Furniture.cs`, `Useful.cs` and `DeskLampBuilder.cs` for how a piece becomes a prefab and how its script gets wired with `Wire.Set`. `Life.Build` puts it all into the scene.
- Sizes are in metres and must be like the real thing. The look is bright, modern and calm, like an Apple office: white, light oak, glass, brushed metal.
- Motion is smooth: ease in and out, nothing that jumps.
- Only the Input System package is used, never the old `Input` class. No static state that survives between plays.
- All text in the game is English and short. No brand names.
- You cannot compile. Check every call against the code, and do not guess at names. Do not create `.meta` files, Unity makes them.
- Speed matters, at high resolution: join shapes that share a material into one piece, use GPU instancing for things that repeat, avoid work in `Update`, and never allocate memory every frame.

## Floor plan

x to the east, z to the north, floor at y 0, ceiling at 3.6. Studio A x 0 to 13.5, z 12 to 21. Studio B x 13.5 to 27, z 12 to 21. Boss Office x 27 to 37.5, z 12 to 21, with the desk at (33.2, 0, 17.6) and the boss's chair behind it at (33.2, 0, 18.6). Corridor z 9 to 12. Meeting Room x 0 to 12, z 0 to 9. Snack Room x 12 to 18. Bathroom x 18 to 24. Reception x 27 to 37.5, z 0 to 9. The outer walls are glass from floor to ceiling.

## Working economically

Read only what the job needs, and each file once. Write a whole file at a time instead of many small changes. Do not repeat code in your messages. When the job is done, stop: the office tells you when it has been tested and what to change.
