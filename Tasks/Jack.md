# Jack

## Review of RainWatchers

Merged, and you were right in your report that turning heads is not enough. The server now sends two friends of the same studio to the window when it starts to rain, and they talk about it. Your part makes up to three others look up. Changed: it finds the nearest window by itself instead of a list set by hand. The change in `Cityscape.cs` was old and is not taken.

## Next job

Write `Assets/Scripts/City/StreetSteam.cs`: soft white steam that rises from two or three grates in the street, more of it in the early morning and when it is raining. Look at `City/Rain.cs` for how many small things are drawn in one call, and at `Office/OfficeTime.cs` (`Hour`, `Rain`). No new object every frame, and nothing drawn while `CityView` says the street is not seen.

One new file, committed and pushed to your branch with your Git tools. Do not change other files. Start with your update, so that you have the current game. Your report goes into `Tasks/Reports/Jack.md`, at most ten lines: what it does, the one line that connects it, and what you are not sure about. Read the classes you use first, and only call methods that exist.
