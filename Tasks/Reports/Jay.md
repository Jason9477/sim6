# Report: NoticeBoard (Jay)

- Assets/Scripts/Office/NoticeBoard.cs: a pin board for the snack room with up to eight paper notes, newest first.
- Every 30 seconds it calls server.Life(); each note shows who, the text (shortened to 90 characters) and the day.
- When the server is offline, the notes keep what they had.
- Connection: [SerializeField] OfficeServer server, the notes (TMP_Text[]) and the papers (Renderer[], one per note) are wired in the scene; the papers get soft colours through a MaterialPropertyBlock on "_BaseColor".
- Not sure: the prefab must have as many papers as notes, and the paper material must be URP Lit, or the colour will not show.
- Not sure: the board itself is not sized here (1.6 by 1 metres is for the builder).
- Not compiled, not tested in Unity.
