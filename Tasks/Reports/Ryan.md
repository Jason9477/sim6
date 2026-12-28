# Ryan: HeadBob

- `Assets/Scripts/Boss/HeadBob.cs` gives the boss's view a small step rhythm (at most 1 cm) while walking, and a 3 cm dip on landing after a jump.
- Public bool `On` switches it. Nothing happens while seated or while a conversation partner is set.
- Connection: put it on the camera object (the head with the Camera), so it finds `BossController` and its `CharacterController` in its parents.
- It only changes the local position, in LateUpdate, and never the rotation.
- Not sure: `BossController` lerps the head position in Update from the value it last saw, so the offset leaks in a little (about 2 mm at most). Fixing that needs a hook in BossController.
- Not sure: the step and dip sizes and the rhythm (0.9 m per cycle) are guesses, to be checked in Unity.
- Not compiled or tested.
