# Report: PhonePhoto (Ryan)

- New file Assets/Scripts/Boss/PhonePhoto.cs, nothing else changed.
- Take() does nothing unless boss.PhoneOut is true, and ignores a second call while a photo is being taken.
- It sets the interfaces CanvasGroup to alpha 0, waits for the end of the frame, reads the screen into a texture, and restores the alpha.
- The PNG goes to Application.persistentDataPath/Photos, named Photo_yyyyMMdd_HHmmss_fff.png.
- Then the flash CanvasGroup goes from white to clear over flashSeconds, using unscaled time.
- Connection: it checks BossController.PhoneOut, the same flag PhonePanel uses to show the phone.
- Unsure: the scene must wire interfaces to the phone root, and flash must be a separate full-screen white CanvasGroup on top.
- Unsure: ReadPixels on the screen works with URP, but I could not test it in Unity.
- Unsure: the capture is the whole screen, so the phone frame is hidden only if it is inside interfaces.
- Not done: nothing calls Take() yet; a key or button still needs to be wired to it.
