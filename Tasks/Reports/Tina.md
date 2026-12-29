# Tina: PhotoWall

- Assets/Scripts/Office/PhotoWall.cs, a MonoBehaviour for up to six picture frames on a wall, newest photo first.
- On each PhonePhoto.Taken it copies PhonePhoto.Last into its own texture, since the phone destroys Last on the next shot.
- Frames with no photo are hidden (Renderer disabled); when a seventh photo arrives the oldest copy is destroyed.
- All copies are destroyed when the wall is destroyed.
- Connection: a Renderer array (six pictures) and a PhonePhoto reference, set in the builder with Wire.Set.
- Not sure: copies are full screen size, so six of them use a lot of memory; photos are session-only, not reloaded from the Photos folder on the next play; the picture is not aspect-fixed to its frame.
- Not compiled or tested in Unity.
