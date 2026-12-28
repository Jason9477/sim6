using UnityEngine;

// Anyone in the office who can say something above their head.
public interface ISpeaker
{
    string Name { get; }
    string Line { get; }
    bool Urgent { get; }
    Vector3 HeadPosition { get; }
}
