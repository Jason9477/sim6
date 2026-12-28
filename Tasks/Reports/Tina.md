# Tina: desk sounds

DeskSounds.cs makes three short sounds in code, saved with Sounds.Save: PhoneBuzz (a motor in two bursts on wood), ChairCreak (stick-slip creak that swells and fades) and PenClick (two spring clicks).
It follows MoreSounds.cs: same Band filter, Noise and Pole helpers, and a fade at each end.
Connection: call DeskSounds.Build() in OfficeBuild.cs right after MoreSounds.Build().
Not done yet: that call line is not in OfficeBuild.cs; I did not change it.
Not checked: the loudness and the sound of the clips, since I cannot run Unity.
