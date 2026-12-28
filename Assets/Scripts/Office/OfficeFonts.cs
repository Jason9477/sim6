using TMPro;
using UnityEngine;

// Fonts taken from this computer while the game runs. The office is in English; the Chinese
// font is there for what the boss types. Falls back to the built-in font.
public static class OfficeFonts
{
    static TMP_FontAsset text;
    static TMP_FontAsset code;
    static TMP_FontAsset hand;

    public static TMP_FontAsset Text => text ? text : text = Load(("Helvetica Neue", "Medium"), ("Segoe UI", "Regular"), ("Arial", "Regular"));
    public static TMP_FontAsset Code => code ? code : code = Load(("Menlo", "Regular"), ("Consolas", "Regular"), ("Courier New", "Regular"));
    public static TMP_FontAsset Hand => hand ? hand : hand = Load(("Noteworthy", "Bold"), ("Segoe Print", "Regular"), ("Comic Sans MS", "Regular"));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        text = null;
        code = null;
        hand = null;
    }

    static TMP_FontAsset Load(params (string family, string style)[] choices)
    {
        var font = First(choices);
        if (font == null)
        {
            return TMP_Settings.defaultFontAsset;
        }
        font.boldSpacing = 1f;
        var chinese = First(("PingFang TC", "Regular"), ("Heiti TC", "Light"), ("Hiragino Sans GB", "W3"), ("Microsoft JhengHei", "Regular"), ("Noto Sans CJK TC", "Regular"));
        if (chinese != null)
        {
            font.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { chinese };
        }
        return font;
    }

    static TMP_FontAsset First(params (string family, string style)[] choices)
    {
        foreach (var (family, style) in choices)
        {
            var font = TMP_FontAsset.CreateFontAsset(family, style, 60);
            if (font != null)
            {
                font.name = family;
                return font;
            }
        }
        return null;
    }
}
