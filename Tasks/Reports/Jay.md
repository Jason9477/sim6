# Jay: meeting room screen and wall clocks

## What it does
- MeetingScreen.cs: outside a meeting the pages stay, and "Today" shows OfficeTime.Clock and OfficeTime.Day. In a meeting it shows the slide (title, then up to four points that appear one after another, speaker name and team at the bottom). Without a slide it shows the agenda (everybody in the meeting, speaker marked with a triangle) and "Next steps" from floor.Actions on the right. A slim bar and a "N of M have spoken" line show the turns.
- The quad and texture that ChatGPT's code made in play are gone. Nothing is created while playing.
- MeetingScreenBuilder.cs makes all the text and the bar once. The new text shrinks to fit its area.
- WallClock.cs and WallClockBuilder.cs: a 0.34 m round clock, white face, metal rim, 12 marks, dark hour and minute hands, red second hand. Hour and minute follow OfficeTime.Minutes, the second hand follows real seconds. Six clocks at 2.35 m: Studio A, Studio B, Meeting Room, Reception, Boss Office, Corridor. Each sits on a solid wall face (cladding included), never on glass.
- Life.cs has one new line that calls WallClockBuilder.Build(office).

## Where things stand
- Not compiled. Nothing has been run in Unity.
- The code uses names that someone else adds: OfficeTime.Clock, OfficeTime.Day, OfficeTime.Minutes, floor.Slide, floor.Speaker, floor.Turns, floor.TurnsDone, floor.Actions. None of them exist on this branch yet, so the build will fail until those land.
- Usable has a serialized "title" field, so the meeting screen uses slideTitle for the slide title to avoid a clash.

## Not sure about
- "Next steps" sits in the right column of the agenda view. The task says "at the end", which I read as the end of the reading order. If it should appear only after the slide ends, it needs a change.
- Clock positions were taken from Building.cs wall lines. Studio A and Studio B clocks use the same wall line (x 13.5) on opposite sides. Desks, the whiteboard, the reception desk and the snack room were not checked, so a clock could sit behind a monitor or a sign.
- The second hand is read with DateTime.Now every frame. It should be cheap, but it is a call per frame.
- The meeting room clock sits on the front of the wall panels at x 11.905; this was read from Building.cs, not seen.
- Prompt on the meeting screen is empty during a meeting, so F does nothing there.
