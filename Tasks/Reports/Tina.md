# Tina: PhotoWall

- Assets/Scripts/Office/PhotoWall.cs, a MonoBehaviour for up to six picture frames on a wall, newest photo first.
- On each PhonePhoto.Taken it copies PhonePhoto.Last into a small texture (longest side 512 px, set by the longest field), since the phone destroys Last on the next shot.
- Frames with no photo are hidden (Renderer disabled); when a seventh photo arrives the oldest copy is destroyed; all copies are destroyed with the wall.
- Connection: a PhonePhoto reference and an array of six Renderers, set in the builder with Wire.Set.
- Not sure: photos are session-only, not reloaded from the Photos folder on the next play; the picture is not aspect-fixed to its frame.
- Not tested: not compiled, and not run in Unity. To test: take seven photos and check order, hidden empty frames, and that memory does not grow.
