using TMPro;
using UnityEngine;

// The name card everyone wears around their neck.
public class Badge : MonoBehaviour
{
    [SerializeField] TMP_Text person;
    [SerializeField] TMP_Text team;

    void Awake()
    {
        person.font = OfficeFonts.Text;
        team.font = OfficeFonts.Text;
    }

    public void Write(string name, string role)
    {
        if (person.text != name || team.text != role)
        {
            person.text = name;
            team.text = role;
        }
    }
}
