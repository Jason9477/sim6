# Mia: speech to gesture

**Status: NOT RUN in Unity. Not done until someone runs the steps below.**

## What it does
- BodyLanguage.Speak(words) checks what a worker says against a short list of word patterns and plays the matching gesture (laugh, sigh, shake head, nod, thumbs up, clap, point, and so on). The first match wins.
- It fires on about 70% of lines, so not every line gestures.
- Worker.Say calls body.Speak(words) once the line is actually shown, so queued lines gesture when they come up. Lines from the server, TalkTo, passing talk and the boss's own orders all go through Say.
- Nothing else changed. Wave and Shrug still use Worker's own gesture field.

## Where things stand
- Code is written, not compiled and not run in Unity.
- Before this, BodyLanguage.Play was never called anywhere, so no gesture ever played.

## How to run it in Unity
1. Pull branch mia/work (this branch) into a Unity 6 project that has the Input System, URP and TextMeshPro set up.
2. Open the office scene, and wait for the console to finish compiling. Look for errors in Assets/Scripts/Agents/BodyLanguage.cs and Worker.cs.
3. Press Play. Walk to a worker at a desk, look at them from close by and press F to talk, or wait for passing talk above a desk.
4. Watch the speech bubble. When a line has a matching word (for example "haha" for laugh, "no" for shake head, "great" for thumbs up), the worker should gesture within about a second, in about 7 out of 10 lines.
5. Watch the gesture: it should ease in and out, and end with the hands and head back at rest. Repeat for a worker at the meeting table.
6. Stop Play, and note in this file what happened: which words gave which gesture, anything stuck, and any console errors.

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
