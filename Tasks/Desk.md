# Everyone: your own desk

Read RULES.md first. In the game you sit at a desk in Studio A or B, and all desks look the same. Make yours yours, the way a real person would.

- One new file: `Assets/Editor/OfficeBuilder/Desks/<YourName>Desk.cs`, a public static class `<YourName>Desk` with `public static void Build(Transform desk)`. Nothing else, and no changes to other files: somebody else calls it.
- `desk` is the middle of the desk on the floor. The desk top is 1.8 m wide (x) and 0.8 m deep (z) at y 0.74. You sit at negative z, the monitor stands at (0, 0.74, 0.17), the keyboard in front of it. Read `Rooms.Desk` for what stands there already, and keep free: the keyboard and mouse, the name sign, and the space where hands and arms are.
- Three to five small things that fit you: for example a plant, a mug, a photo frame, a figure, a small stack of books, headphones on a stand, a puzzle cube, a cable tray, a tiny lamp. Calm colors, real sizes, no brand names, no text longer than two words.
- Build them with `Piece`, one piece per desk named `Desk<YourName>`, saved with `.Save(false, false)`. Under 6,000 triangles together, no scripts, no lights.
- Think for a second about who you are and what you would really have there. Not the same as your neighbour's.

When it is written and checked: commit, push, open a pull request, and tell the boss in one sentence what is on your desk.
