# Ryan: paper ball

- `Assets/Scripts/Boss/PaperBall.cs`: a MonoBehaviour for a crumpled sheet the boss throws.
- `Throw(Vector3 to, float flightSeconds)` flies it from where it is, in an arc, to a point (a person, a bin or the floor).
- The flight is checked with `Physics.Linecast` against `people` and `blocks`. It stops at the first one it meets.
- `event Action<Worker> Hit` fires when it strikes a person. After that it drops to the floor.
- `event Action Landed` fires when it comes to rest. It plays `bounce` (`AudioSource sound`, optional) and is destroyed after 6 s.
- Connects to the boss through `BossWeapons`: the owner holds the ball at `Grip` and calls `Throw`, and listens to `Hit`.
- Not done: no crumple look, no mesh or prefab, and it does not call `Worker.Struck`, so the owner decides the reaction.
- Unsure: the arc height is fixed at 0.9 m and the bin is just a target point; the mesh and the wiring are still to do.
- Tina's four sounds are in `Tasks/Reports/Tina.md`; I read them there, I did not get them from her directly.
- Not compiled or tested.
