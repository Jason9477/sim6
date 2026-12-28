# Mia: ThrowBack

- What it does: `ThrowBack.Hit(boss, ball)` gives a 40% chance that the person hit throws a copy of the ball back.
- The throw starts 1 to 2 seconds later from the right hand and lands just beside the boss's head.
- Nobody throws while they are down, in a meeting, or talking; the check is made when the throw is due.
- Connection: in `BossPaper.cs`, the hit handler should call `worker.GetComponent<ThrowBack>()?.Hit(transform, paper)`. Nothing calls it yet.
- Not done: `ThrowBack` is not yet added to the worker prefab, and `BossPaper.cs` is not changed.
- Not sure: the copy shares the sound source of the original ball, as `BossPaper` already does.
- Not sure: the throw ignores whether the boss is busy or far away.
- Not run: I could not run the scene in Unity, so this is untested.
