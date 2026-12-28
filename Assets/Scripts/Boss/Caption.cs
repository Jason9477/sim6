using TMPro;
using UnityEngine;

// A fixed label on the screen, written with a font from this computer that has
// Chinese characters. The words appear when the game runs.
[RequireComponent(typeof(TMP_Text))]
public class Caption : MonoBehaviour
{
    [SerializeField, TextArea] string words = "";

    void Awake()
    {
        var label = GetComponent<TMP_Text>();
        label.font = OfficeFonts.Text;
        label.text = words;
    }
}
