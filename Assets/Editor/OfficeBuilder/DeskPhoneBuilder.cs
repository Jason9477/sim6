using TMPro;
using UnityEngine;

// The boss's phone: a thin white plate on an aluminum stand, with a slim handset.
public static class DeskPhoneBuilder
{
    const float Tilt = -10f;

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // A point on the tilted plate; y is counted from its middle.
    static Vector3 On(float x, float y, float z) => Quaternion.Euler(Tilt, 0, 0) * V(x, y, z) + V(0, 0.026f, 0);

    // top: the desk top it stands on.
    public static void Build(Transform top, OfficeFloor floor)
    {
        Pieces();
        Ring();
        var phone = SitStandDeskBuilder.Put("BossPhone", top, V(-0.96f, 0, -0.3f), -25f);
        phone.name = "Phone";
        SitStandDeskBuilder.Trigger(phone, V(0, 0.03f, 0), V(0.22f, 0.08f, 0.2f));
        var signal = SitStandDeskBuilder.Put("BossPhoneLight", phone.transform, Vector3.zero);
        signal.SetActive(false);
        var display = Life.Words(phone.transform, "Display", On(0.032f, 0.0078f, 0.045f), new Vector2(0.104f, 0.04f), 0.13f, new Color(0.86f, 0.9f, 0.93f), TextAlignmentOptions.Center);
        display.transform.localRotation = Quaternion.Euler(90f + Tilt, 0, 0);
        Wire.Set(phone.AddComponent<DeskPhone>(), ("title", "Phone"), ("floor", floor), ("ring", Life.Sound(phone, "PhoneRing", 0.3f, 6f)),
            ("click", Life.Sound(phone, "Click", 0.4f, 5f)), ("signal", signal), ("display", display));
    }

    static void Pieces()
    {
        var tilt = V(Tilt, 0, 0);
        var phone = new Piece("BossPhone");
        phone.Box(Mats.White, On(0, 0, 0), V(0.2f, 0.012f, 0.17f), 0.005f, tilt);
        phone.Box(Mats.Aluminium, On(0, -0.004f, 0), V(0.203f, 0.006f, 0.173f), 0.0025f, tilt);
        phone.Box(Mats.Aluminium, V(0, 0.016f, 0.055f), V(0.15f, 0.032f, 0.012f), 0.003f);
        phone.Box(Mats.Aluminium, V(0, 0.0045f, -0.07f), V(0.15f, 0.009f, 0.012f), 0.002f);

        // The handset rests on two small aluminum pads.
        phone.Box(Mats.White, On(-0.068f, 0.017f, 0), V(0.044f, 0.014f, 0.168f), 0.0065f, tilt);
        foreach (var z in new[] { -0.058f, 0.058f })
        {
            phone.Box(Mats.Aluminium, On(-0.068f, 0.008f, z), V(0.036f, 0.008f, 0.036f), 0.002f, tilt);
        }

        phone.Box(Mats.ScreenOff, On(0.032f, 0.0062f, 0.045f), V(0.11f, 0.0016f, 0.055f), 0.0006f, tilt);
        var key = Shapes.Box(V(0.021f, 0.003f, 0.014f), 0.001f, 1);
        for (var i = 0; i < 12; i++)
        {
            phone.Add(key, Mats.LightGrey, On(0.004f + i % 3 * 0.028f, 0.0068f, -0.005f - i / 3 * 0.02f), tilt);
        }
        phone.Save(false, false);

        new Piece("BossPhoneLight")
            .Box(Mats.ExitSign, On(0.08f, 0.0062f, 0.0775f), V(0.012f, 0.0016f, 0.0025f), 0.0006f, tilt)
            .Save(false, false);
    }

    // Two rings of a second each, and a short wait before she answers.
    static void Ring()
    {
        const float seconds = 1.1f;
        var sound = new float[(int)(Sounds.Rate * 3.6f)];
        foreach (var start in new[] { 0.1f, 2f })
        {
            var first = (int)(start * Sounds.Rate);
            for (var i = 0; i < Sounds.Rate * seconds; i++)
            {
                var t = i / (float)Sounds.Rate;
                var edge = Mathf.Clamp01(t / 0.03f) * Mathf.Clamp01((seconds - t) / 0.06f);
                sound[first + i] = edge * (0.5f * Mathf.Sin(t * 440f * 6.283f) + 0.5f * Mathf.Sin(t * 480f * 6.283f));
            }
        }
        Sounds.Save("PhoneRing", sound);
    }
}
