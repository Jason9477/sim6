# Report: ShowPhone (Ryan)

It is a new class, Assets/Scripts/Agents/ShowPhone.cs. Begin(Transform other) starts a five-second scene: the holder's PocketPhone is called with Look(), the other person's spine and chest lean forward over one second, the other's BodyLanguage plays "laugh", then the lean eases back. Showing is true while the scene runs.
Connection: the phone shows only through the PocketPhone that Worker adds to the same object, which needs the person to be free, so the holder must be a Worker with a free hand.
Not sure: the lean is applied in LateUpdate and the order against Worker's LateUpdate is not known, so the bend may be overwritten or jitter. The phone drops on its own about half a second after the lean ends. Nobody is moved, so "stand close" depends on the placement of the two people. Nothing has been compiled or tested.
