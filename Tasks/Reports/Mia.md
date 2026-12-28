# Mia: Greeting

Greeting.cs: when two people on their feet pass within 1.8 m in the corridor (z 9 to 12), both glance at each other and either nod or wave (wave 40% of the time).
Each pair greets at most once every 180 seconds.
Connection: add `gameObject.AddComponent<Greeting>().Initialize(this);` in OfficeFloor.Start, next to the PersonalSpace line. Not added, as I was not to change other files.
Not run in Unity. Not compiled.
Not sure: a wave from someone who is walking has no visible wave, so only the glance shows. Greeting.cs lives in Agents, while PersonalSpace.cs is in Office; it exposes nothing public, so I used only Worker's public members.
