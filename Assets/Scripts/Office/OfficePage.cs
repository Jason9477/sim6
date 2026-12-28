using TMPro;
using UnityEngine;

// A printed sheet with words on it.
public static class OfficePage
{
    static Material paper;

    public static Transform Create(string title, string text)
    {
        var sheet = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sheet.name = "Printed page";
        Object.Destroy(sheet.GetComponent<Collider>());
        if (paper == null)
        {
            paper = OfficeMaterials.Lit();
            paper.color = Color.white;
            paper.EnableKeyword("_EMISSION");
            paper.SetColor("_EmissionColor", new Color(0.22f, 0.22f, 0.215f));     // light comes through thin paper
        }
        sheet.GetComponent<Renderer>().sharedMaterial = paper;
        var root = new GameObject("Page").transform;
        sheet.transform.SetParent(root, false);
        sheet.transform.localScale = new Vector3(0.21f, 0.297f, 0.0015f);
        var words = new GameObject("Words").AddComponent<TextMeshPro>();
        words.transform.SetParent(root, false);
        words.transform.localPosition = new Vector3(0f, 0f, -0.0012f);
        words.rectTransform.sizeDelta = new Vector2(0.176f, 0.255f);
        words.font = OfficeFonts.Text;
        words.color = new Color(0.1f, 0.11f, 0.12f);
        words.enableAutoSizing = true;
        words.fontSizeMin = 0.05f;
        words.fontSizeMax = 0.17f;
        words.alignment = TextAlignmentOptions.TopLeft;
        words.text = $"<b><size=130%>{title}</size></b>\n\n{text}";
        return root;
    }
}
