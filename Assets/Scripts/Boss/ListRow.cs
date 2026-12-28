using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One line in a list on the boss's computer: a person, or a chat.
[RequireComponent(typeof(Button))]
public class ListRow : MonoBehaviour
{
    [SerializeField] Image back;
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text detail;
    [SerializeField] TMP_Text side;
    [SerializeField] Color normal = new Color(0f, 0f, 0f, 0.025f);
    [SerializeField] Color chosen = new Color(0.83f, 0.91f, 1f, 1f);

    public string Key { get; private set; } = "";
    public event Action<string> Clicked;

    void Awake() => GetComponent<Button>().onClick.AddListener(() => Clicked?.Invoke(Key));

    public void Show(string key, string name, string about, string mark, bool isChosen)
    {
        Key = key;
        title.text = name;
        detail.text = about;
        side.text = mark;
        back.color = isChosen ? chosen : normal;
        gameObject.SetActive(true);
    }
}
