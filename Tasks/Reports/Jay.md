# Report: PlantCare (Jay)

- Assets/Scripts/Office/PlantCare.cs: a plant whose leaves hang up to 6 degrees and get 3 percent shorter after two office days without water, and stand up again slowly after Water().
- Only the leaves Transform is moved, by localRotation and localScale; the mesh is not touched.
- Connection: [SerializeField] Transform leaves in the scene; a worker at the "plants" spot (Agents/Worker.cs) must call Water() on the plant, and nothing calls it yet.
- Not sure: the Euler tilt is around X, so the leaves may hang sideways or upward depending on how the model faces.
- Not sure: Water() must be called by whoever waters; the plant starts watered at Awake.
- Not compiled, not tested in Unity.

# Report: SnackRound (Jay)

- Assets/Scripts/Office/SnackRound.cs: a box of twelve biscuits on the snack-room island; each biscuit is one GameObject in the biscuits array, hidden when taken.
- Take(Transform hand) removes one biscuit when the hand is within 2.5 metres of the box and the box is not empty; it returns false otherwise.
- The box refills once per day, when the office day number changes and the hour is 7 or later (OfficeTime).
- Connection: the coffee code in Agents/Worker.cs does not call Take yet; a worker must call it when they pass with nothing to do.
- Not sure: the biscuits array must be wired in the scene or the prefab, and its length should match count.
- Not sure: a worker who walks past with nothing to do is not yet told to stop for a biscuit.
- Not compiled, not tested in Unity.

# Report: WindowRain (Jay)

RECONSTRUCTED, not verbatim: the original text could not be read back from git history with my tools, so this was rebuilt from a summary of commit 4896363.

- Assets/Scripts/Office/WindowRain.cs: one component per window pane; up to 300 drops run down the inside of the glass.
- The drops are drawn as one mesh with Graphics.RenderMeshInstanced.
- Pane fields: corner (bottom corner), across (bottom edge), height, inside (direction into the room).
- Kai's City/Rain.cs sets WindowRain.Amount from 0 to 1; the visible drops follow it.
- Not sure: pane fields have no default position, so each window needs values in the scene or from the builder.
- Not sure: drops assume world Y is up and the glass is vertical.
- Not compiled or tested in Unity.

# Report: NoticeBoard (Jay)

- Assets/Scripts/Office/NoticeBoard.cs: a pin board for the snack room with up to eight paper notes, newest first.
- Every 30 seconds it calls server.Life(); each note shows who, the text (shortened to 90 characters) and the day.
- When the server is offline, the notes keep what they had.
- Connection: [SerializeField] OfficeServer server, the notes (TMP_Text[]) and the papers (Renderer[], one per note) are wired in the scene; the papers get soft colours through a MaterialPropertyBlock on "_BaseColor".
- Not sure: the prefab must have as many papers as notes, and the paper material must be URP Lit, or the colour will not show.
- Not sure: the board itself is not sized here (1.6 by 1 metres is for the builder).
- Not compiled, not tested in Unity.
