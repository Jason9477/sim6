using TMPro;
using UnityEngine;

// Makes whiteboard notes look handwritten.
[RequireComponent(typeof(TMP_Text))]
public class Handwriting : MonoBehaviour
{
    void Start()
    {
        GetComponent<TMP_Text>().font = OfficeFonts.Hand;
    }
}
