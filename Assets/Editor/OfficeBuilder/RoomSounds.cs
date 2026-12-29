using UnityEngine;

// Four quiet room tones, eight seconds each: air and keyboards in the studio, almost nothing in the meeting room,
// a fridge and cups in the snack room, and soft air in the corridor. Each one wraps around, so the loop has no seam.
public static class RoomSounds
{
    const float Tau = Mathf.PI * 2f;
    const float Seconds = 8f;

    public static void Build()
    {
        Studio();
        Meeting();
        Snack();
        Corridor();
    }

    // Air through the vents, and a few keys tapped far away.
    static void Studio()
    {
        var random = new System.Random(110);
        var sound = Loop();
        Hiss(sound, random, 900f, 1f);
        for (var i = 0; i < 90; i++)
        {
            Tap(sound, (float)random.NextDouble() * Seconds, 0.05f + 0.03f * (float)random.NextDouble(), random);
        }
        Sounds.Save("ToneStudio", sound);
    }

    // Almost silent: a faint breath of air.
    static void Meeting()
    {
        var random = new System.Random(111);
        var sound = Loop();
        Hiss(sound, random, 300f, 0.2f);
        Sounds.Save("ToneMeeting", sound);
    }

    // A fridge humming and a few cups set down on the counter.
    static void Snack()
    {
        var random = new System.Random(112);
        var sound = Loop();
        Hum(sound, 50f, 0.12f);
        Hum(sound, 100f, 0.05f);
        Hiss(sound, random, 600f, 0.15f);
        for (var i = 0; i < 4; i++)
        {
            Clink(sound, (float)random.NextDouble() * Seconds, 0.12f + 0.08f * (float)random.NextDouble());
        }
        Sounds.Save("ToneSnack", sound);
    }

    // Soft air in the corridor.
    static void Corridor()
    {
        var random = new System.Random(113);
        var sound = Loop();
        Hiss(sound, random, 450f, 0.6f);
        Sounds.Save("ToneCorridor", sound);
    }

    // Filtered noise, like air. It runs twice around the loop, and keeps the second lap, as Rain does.
    static void Hiss(float[] sound, System.Random random, float hertz, float loud)
    {
        var pole = Pole(hertz);
        var level = 0f;
        for (var lap = 0; lap < 2; lap++)
        {
            for (var i = 0; i < sound.Length; i++)
            {
                level += (Noise(random) - level) * pole;
                if (lap == 1)
                {
                    sound[i] += loud * level;
                }
            }
        }
    }

    // A hum with whole cycles in eight seconds, so it joins up.
    static void Hum(float[] sound, float hertz, float loud)
    {
        for (var i = 0; i < sound.Length; i++)
        {
            sound[i] += loud * Mathf.Sin(i / (float)Sounds.Rate * hertz * Tau);
        }
    }

    // A key tap: a very short burst of noise that dies away quickly.
    static void Tap(float[] sound, float at, float loud, System.Random random)
    {
        var first = (int)(at * Sounds.Rate);
        var length = Sounds.Rate / 60;
        for (var j = 0; j < length; j++)
        {
            var t = j / (float)Sounds.Rate;
            sound[(first + j) % sound.Length] += loud * Mathf.Exp(-t * 300f) * Noise(random);
        }
    }

    // A cup touching a saucer: a short bright ring.
    static void Clink(float[] sound, float at, float loud)
    {
        var first = (int)(at * Sounds.Rate);
        var length = Sounds.Rate / 3;
        for (var j = 0; j < length; j++)
        {
            var t = j / (float)Sounds.Rate;
            sound[(first + j) % sound.Length] += loud * Mathf.Exp(-t * 40f) * Mathf.Sin(t * 2600f * Tau);
        }
    }

    static float[] Loop() => new float[Mathf.RoundToInt(Seconds * Sounds.Rate)];

    static float Noise(System.Random random) => (float)random.NextDouble() * 2f - 1f;

    // How far a simple low-pass filter moves with every sample.
    static float Pole(float hertz) => 1f - Mathf.Exp(-Tau * hertz / Sounds.Rate);
}
