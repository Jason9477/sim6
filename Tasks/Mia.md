# Mia: body language

People answer with a gesture that belongs to what they say. Write `Assets/Scripts/Agents/BodyLanguage.cs`, a MonoBehaviour next to `Worker` on the same person, that plays it with hands (IK), spine and head on top of the running animation. Nothing else calls the animator.

- `public void Play(string gesture)` with: nod, shake head, laugh, point, sigh, facepalm, cross arms, clap, thumbs up, high five, hug, bow, hands up, look away. Unknown words do nothing. `public bool Playing { get; }`, `public Vector3? LookAway { get; }` (a point to look at while looking away or during a facepalm).
- `public void Hands(Animator animator)`: called by `Worker` at the end of its `OnAnimatorIK`. Blends the hand goals from where they are to the gesture and back, so read the current goal and weight first.
- `public void Bones()`: called by `Worker` at the end of its `LateUpdate`. Adds small rotations to spine, chest, neck and head: a nod is two or three dips of 8 degrees, a laugh shakes the chest a little, a sigh lets chest and head sink.
- Everything is relative to this person's own bones (`animator.GetBoneTransform`), so it works for tall and short people, and both standing and seated. Hands never go through the body or the desk.
- `public static readonly Dictionary<string, float> Seconds` with natural lengths, 1.2 to 3.5 seconds, always easing in and out. No memory is allocated per frame.
