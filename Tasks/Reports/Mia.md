# Mia: body language

## What it does
- `Assets/Scripts/Agents/BodyLanguage.cs`, a MonoBehaviour on each person next to `Worker`.
- `Play(string)` plays one of 14 gestures: nod, shake head, laugh, point, sigh, facepalm, cross arms, clap, thumbs up, high five, hug, bow, hands up, look away. Unknown words do nothing.
- `Hands(Animator)` is called at the end of `OnAnimatorIK`. It reads each hand goal and weight Worker has just set, and blends towards the gesture and back.
- `Bones()` is called at the end of `LateUpdate`. It adds small world-space rotations to spine, chest, neck and head (nod dips, shake, laugh shake, sigh, bow, point turn, look-away aim).
- Hand and bone offsets are scaled from the distance between the two upper arm bones, so tall and short people both work.
- `Seconds` holds the natural length of each gesture (1.6 to 3.2 s). Each gesture eases in and out over a quarter of its length.
- `Playing` and `LookAway` are public. `LookAway` is a point for the head to face while looking away or during a facepalm.

## Changes to Worker.cs
- `RequireComponent` now also asks for `BodyLanguage`.
- One field and one line in `Awake` to get it.
- The old `OnAnimatorIK` body moved to `Pose()` unchanged. The new `OnAnimatorIK` calls `Pose()` and then `body.Hands(animator)`, so `Hands` runs on every path.
- `body.Bones()` is the last line of `LateUpdate`.

## Where it stands
- Written, committed and pushed. Not compiled or run in Unity.
- Nothing in Worker calls `Play` yet. Speech and activity do not trigger gestures; that wiring is still to do.
- `LookAway` is only used inside `BodyLanguage`; Worker's own look-at does not read it.

## Unsure
- Palm rotation for hand gestures is a guess (a fixed Euler offset per side). Check in Unity that palms face forward.
- Hand clamp uses a fixed desk line (chest height minus 0.18 m scaled). Check seated gestures for hands going into the desk.
- Head aim assumes the head bone's forward axis points at the face.
- Clap and laugh timing are approximate.
- Chest or spine bones missing on some rigs would throw in `Cache`; not guarded.
