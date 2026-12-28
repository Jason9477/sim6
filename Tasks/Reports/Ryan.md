# Ryan: the bat and the handgun

## What it does
- Key 1 empties the right hand, key 2 takes the baseball bat, key 3 takes the handgun. A weapon takes the mug away first (`GiveMug`).
- Nothing happens while the boss is busy or sitting (`Busy`, `Seated`).
- Bat: left click swings it for 0.4 s. At the middle of the swing a sphere cast (0.35 m, 1.9 m) on `people` calls `Struck("bat")` and thumps. If nobody is touched but someone is within 2.4 m in front, `Struck("swing")`.
- Gun: left click fires at most three times a second. Kick, a flash for two frames, a dark hole on walls (pool of 24 quads). A 40 m ray on `people | blocks` calls `Struck("gun")`. Anyone within 1.2 m of the shot line gets `Struck("miss")`. Aiming at one person closer than 6 m for 0.7 s calls `Struck("aim")` once.
- Dry trigger presses during the cooldown play `click`.
- Both models hang from the camera at the lower right, sway while walking and slide in and out from below.

## Files
- `Assets/Scripts/Boss/BossWeapons.cs`: the behaviour. `Kind`, `Held`, `Grip`, `Changed`.
- `Assets/Editor/OfficeBuilder/WeaponBuilder.cs`: builds the bat (0.84 m, ash) and pistol (0.19 m), the muzzle light and the hole material, and wires the script.
- `Assets/Editor/OfficeBuilder/Life.cs`: one line after the boss is made, calling `WeaponBuilder.Build`.

## Where it stands
- Written, committed and pushed. Not compiled or run in Unity by me.
- Depends on `Worker.Struck(string, Vector3, Vector3)`, which another branch adds. Until it exists, the project will not compile.
- Sounds `BatSwing`, `BatThump`, `GunShot`, `GunClick` come from Tina. Until they exist, those sounds are silent.

## Unsure about
- `Grip` returns the weapon transform, not a hand bone. Tell me if the right-hand IK needs something else.
- `floor` is stored and wired but not used, because the task did not say what for.
- The "aim" memory holds one spent person at a time. If the gun moves to a second person, the first one may count again sooner than 5 s.
- Static flags are cleared on the placed instances, not on the prefab asset.
- Poses, sizes and the bat angles are guesses from the description. They need a look in Unity.
- Shots pass through walls to a person behind them for the "miss" check.
