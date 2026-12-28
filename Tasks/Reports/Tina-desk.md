# Tina: the boss's desk

Written and read through twice. Not compiled, not seen in Unity.

Files: `New/Scripts/` DeskPhone.cs, DeskLamp.cs, SitStandDesk.cs. `New/Editor/` DeskPhoneBuilder.cs, DeskLampBuilder.cs, SitStandDeskBuilder.cs.

## Changes in existing files
The first three are needed to compile and run, the fourth is only nice to have.
1. `Life.cs`, end of `Build`, after `Hud.Build(...)`:
   `var top = SitStandDeskBuilder.Build(office);`
   `DeskPhoneBuilder.Build(top, floor);`
   `DeskLampBuilder.Build(top);`
2. `Sounds.cs`: line 10 `public const int Rate = 44100;`, line 206 `public static void Save(string name, float[] samples)`.
3. `BossController.cs`, so that the boss does not stare through the walls at Vicky, and she can walk during a call:
   - after line 79: `public bool OnPhone { get; private set; }      // and they are somewhere else`
   - line 129: `public void StartTalking(Worker worker, bool byPhone = false)`
   - line 132: `worker.Listen(!byPhone);` and below it `OnPhone = byPhone;`
   - line 143, after `Partner = null;`: `OnPhone = false;`
   - line 303: `if (Partner != null && !OnPhone)`
   - line 315: `var angle = Partner != null && !OnPhone ? talkAngle : ...` (the rest stays)
4. `TalkPanel.cs`, after the `foreach` that ends on line 117: `if (boss.OnPhone) { Write(false, "Front desk, Vicky speaking."); }`

## Where things stand (the builders do this)
- Desk: (33.2, 0, 17.6), yaw 180. It replaces `BossDesk`. Everything on the old top and the cup place move to the new top, 3 cm lower (0.77 to 0.74).
- Control: (33.8, 0.73, 18.14), yaw 180, front edge, left of the chair when seated.
- Phone: (34.16, 0.74, 17.9), yaw 155, turned to the chair.
- Lamp: (34.3, 0.74, 17.2), yaw 106, back corner, arm over the desk.

## How they behave
- Phone: loudspeaker, the handset stays down. F again, Esc or walking 3.5 m away ends the ringing. No call when Vicky is within 4.5 m.
- Desk: F on the way turns it around. When seated there is no prompt, so F stands the boss up as usual.

## Unsure
- Lamp brightness (`brightness` 0.5) and strip glow (3) by daylight are guesses. The light has no shadows, for speed.
- The top moves, so it is lit by light probes and leaves no baked shadow on the rug. Please bake again and look.
- Text size on the phone display, and how loud the ring and motor are.
- The boss can sit at the raised desk. It looks high, and he has to stand up to lower it.

Seen on the way: `CoffeeMachine.Use` starts again if F is pressed while it is brewing, because `Detail` still makes it usable. `if (Prompt(boss).Length == 0) return;` at the top of `Use` would fix it.
