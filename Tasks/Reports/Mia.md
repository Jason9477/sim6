# Mia: speech to gesture

## What it does
- BodyLanguage.Speak(words) checks what a worker says against a short list of word patterns and plays the matching gesture (laugh, sigh, shake head, nod, thumbs up, clap, point, and so on). The first match wins.
- It fires on about 70% of lines, so not every line gestures.
- Worker.Say calls body.Speak(words) once the line is actually shown, so queued lines gesture when they come up. Lines from the server, TalkTo, passing talk and the boss's own orders all go through Say.
- Nothing else changed. Wave and Shrug still use Worker's own gesture field.

## Where things stand
- Code is written, not compiled and not run in Unity.
- Before this, BodyLanguage.Play was never called anywhere, so no gesture ever played.

## Needs a Unity run
- Scene compiles: the Regex tuple array and the foreach deconstruction in BodyLanguage.cs.
- Say a few lines from a worker at their desk and at the meeting table: the right gesture plays, hands and head move smoothly, and it ends after its time.
- Check that a gesture never leaves hands or head stuck when it stops (Hands and Bones both use the Envelope).
- Check that the word patterns do not fire on ordinary words (for example "no" inside other words, "bye" in greetings).
- Check that gestures do not fight the seated typing pose or the coffee mug.
- Check that the frame cost is fine: Speak runs only when a line starts, nothing per frame.

## Unsure about
- The word list and the 70% chance are guesses; they need tuning by eye. The chance is right in code (about 70% of lines are checked). "again" was removed from the sigh words because it is neutral. Sarcasm is not caught, and when a line has two matches the first in the list wins (for example "No, great idea" shakes the head).
- Some gestures (look away, facepalm) also move the head toward a point. Their effect with a worker who is talking to someone is not checked.
