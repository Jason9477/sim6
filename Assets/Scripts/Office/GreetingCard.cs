using System.Collections.Generic;
using UnityEngine;

// A folded white card in a light oak envelope, with short handwritten lines from the team.
public class GreetingCard : MonoBehaviour
{
    const int MaxLines = 8;

    readonly List<string> lines = new List<string>();
    readonly HashSet<string> signed = new HashSet<string>();
    string recipient = "";

    public string Recipient => recipient;
    public IReadOnlyList<string> Lines => lines;

    // Starts a new card for this person and clears the old lines.
    public void For(string name)
    {
        recipient = name;
        lines.Clear();
        signed.Clear();
    }

    // Adds one line for this person. False if they already signed, the line is empty or the card is full.
    public bool Sign(string who, string line)
    {
        if (signed.Contains(who) || string.IsNullOrWhiteSpace(line) || lines.Count >= MaxLines)
        {
            return false;
        }
        signed.Add(who);
        lines.Add(line.Trim());
        return true;
    }
}
