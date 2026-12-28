using UnityEngine;

// Anyone in the office who can say something above their head.
public interface ISpeaker
{
    string Name { get; }
    string Line { get; }
    string Thought { get; }     // what they think and do not say
    bool Urgent { get; }
    Vector3 HeadPosition { get; }
}
