using TMPro;
using UnityEngine;
using UnityEngine.UI;

// What is on an employee's computer right now, beside the conversation with them.
public class LiveScreen : MonoBehaviour
{
    const float Every = 1f;

    [SerializeField] OfficeServer server;
    [SerializeField] CanvasGroup group;
    [SerializeField] RawImage image;
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text note;

    Texture2D picture;
    string person = "";
    float next;
    bool loading;

    void OnDestroy() => Destroy(picture);

    // Nobody: an empty id.
    public void Show(string id, string name)
    {
        person = id;
        next = 0f;
        image.enabled = false;
        title.text = $"{name}'s screen";
        note.text = "Connecting\u2026";
    }

    void Update()
    {
        group.alpha = Mathf.MoveTowards(group.alpha, person.Length > 0 ? 1f : 0f, Time.unscaledDeltaTime * 4.5f);
        if (person.Length > 0 && !loading && Time.unscaledTime >= next)
        {
            Load(person);
        }
    }

    async void Load(string id)
    {
        loading = true;
        var jpeg = await server.Picture(id, true);
        loading = false;
        if (this == null || id != person)
        {
            return;
        }
        next = Time.unscaledTime + Every;
        picture ??= new Texture2D(2, 2, TextureFormat.RGB24, false);
        if (jpeg != null && picture.LoadImage(jpeg))
        {
            image.texture = picture;
            image.enabled = true;
            note.text = "";
        }
        else if (!image.enabled)
        {
            note.text = "This screen cannot be shown";
        }
    }
}
