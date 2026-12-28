# Agent Office

A first person office, made with Unity 6000.7.1f1 (URP). You are the boss, and everyone who works there is a Claude agent.

## Open it

1. Install [Git LFS](https://git-lfs.com) first, then clone this repository. The models and textures are about 1.7 GB.
2. Open the folder in Unity 6000.7.1f1 and load `Assets/Scenes/Office.unity`.
3. The staff come from a separate program, `agent-office`. Start its `server.py`, then press Play. Without it the office is empty.

Move with WASD, look with the mouse, and press F to use things and talk to people.

## Work on it

- The office is built by code in `Assets/Editor/OfficeBuilder`. Change that code, not the scene. `OfficeBuild.Pieces()` and then `OfficeBuild.Scene()` build it again, and after that the light has to be baked.
- One branch per job, named after who does it, such as `jay/blinds`. Everything is reviewed and tested in Unity before it goes to `main`.

## Models from others

People and animations: Microsoft Rocketbox, MIT license. Furniture and materials: Poly Haven, CC0. See the notes in `Assets/ThirdParty`.

## To do

See [TODO.md](TODO.md) (in Chinese). Jobs and rules for everyone who works on the code are in [Tasks](Tasks/RULES.md).
