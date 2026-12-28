using UnityEngine;

// Three small sounds from a desk, made from scratch: a phone buzzing on wood, a chair creaking, a pen clicking.
public static class DeskSounds
{
    const float Tau = Mathf.PI * 2f;

    public static void Build()
    {
        PhoneBuzz();
        ChairCreak();
        PenClick();
        PaperRustle();
        Printer();
    }

    // A sheet being crumpled: many tiny cracks close together.
    static void PaperRustle()
    {
        var random = new System.Random(94);
        var sound = Empty(0.32f);
        for (var i = 0; i < 46; i++)
        {
            var at = (float)random.NextDouble();
            Tick(sound, at * at * 0.28f, 0.15f + 0.45f * (float)random.NextDouble() * (1f - at), random);
        }
        Save("PaperRustle", sound);
    }

    // Rollers turning, and the paper hissing through.
    static void Printer()
    {
        var random = new System.Random(95);
        var sound = Empty(3f);
        var band = new Band();
        float phase = 0f;
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            var on = Mathf.Clamp01(t * 6f) * Mathf.Clamp01((3f - t) * 4f);
            phase += (92f + 14f * Mathf.Sin(t * 2.1f * Tau)) / Sounds.Rate;
            var motor = 0.35f * Mathf.Sin(phase * Tau) + 0.18f * Mathf.Sin(phase * Tau * 3f);
            var roll = 0.6f + 0.4f * Mathf.Sin(t * 7f * Tau);
            sound[i] = on * 0.6f * (motor + roll * band.Next(Noise(random), 1800f, 0.5f));
        }
        Save("Printer", sound);
    }

    // A motor buzzes in two short bursts, and the wood under the phone rings a little.
    static void PhoneBuzz()
    {
        var random = new System.Random(91);
        var sound = Empty(0.9f);
        float phase = 0f, rattle = 0f;
        var rattlePole = Pole(2500f);
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            var on = Gate(t, 0f, 0.28f) + Gate(t, 0.4f, 0.68f);
            phase += (150f + 20f * Mathf.Sin(t * 9f * Tau)) / Sounds.Rate;
            var buzz = Mathf.Sin(phase * Tau) + 0.5f * Mathf.Sin(phase * Tau * 2f) + 0.3f * Mathf.Sin(phase * Tau * 3f);
            rattle += (Noise(random) - rattle) * rattlePole;
            var wood = 0.12f * Mathf.Sin(t * 620f * Tau) * Mathf.Exp(-t * 18f);
            sound[i] = 0.6f * on * (buzz + 0.4f * rattle) + wood;
        }
        Save("PhoneBuzz", sound);
    }

    // The seat sticks and slips as the chair turns, so the creak comes in pulses and swells away.
    static void ChairCreak()
    {
        var random = new System.Random(92);
        var sound = Empty(0.9f);
        var band = new Band();
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            var along = t / 0.9f;
            var bow = Mathf.Sin(along * Mathf.PI);
            var pitch = 260f + 180f * Mathf.Sin(along * Mathf.PI * 1.5f);
            var stick = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 13f * Tau + 0.6f * Mathf.Sin(t * 5f * Tau))), 4f);
            sound[i] = 0.8f * bow * (0.3f + 0.7f * stick) * band.Next(Noise(random), pitch, 0.3f);
        }
        Save("ChairCreak", sound);
    }

    // A spring snaps shut and open again: two short clicks, the second a little softer.
    static void PenClick()
    {
        var random = new System.Random(93);
        var sound = Empty(0.06f);
        Tick(sound, 0f, 1f, random);
        Tick(sound, 0.035f, 0.5f, random);
        Save("PenClick", sound);
    }

    static void Tick(float[] sound, float start, float loud, System.Random random)
    {
        var first = (int)(start * Sounds.Rate);
        for (var i = first; i < sound.Length; i++)
        {
            var t = (i - first) / (float)Sounds.Rate;
            sound[i] += loud * Mathf.Exp(-t * 260f) * (Mathf.Sin(t * 2600f * Tau) + 0.6f * Mathf.Sin(t * 4100f * Tau));
            sound[i] += loud * 0.8f * Mathf.Exp(-t * 500f) * Noise(random);
        }
    }

    // Starts and ends at zero.
    static void Save(string name, float[] sound)
    {
        for (var i = 0; i < sound.Length; i++)
        {
            sound[i] *= Mathf.Min(1f, i / 24f) * Mathf.Min(1f, (sound.Length - 1 - i) / 441f);
        }
        Sounds.Save(name, sound);
    }

    // Full level between two times, with a soft edge of 10 milliseconds at each end.
    static float Gate(float t, float from, float to) => Mathf.Clamp01((t - from) / 0.01f) * Mathf.Clamp01((to - t) / 0.01f);

    static float[] Empty(float seconds) => new float[Mathf.RoundToInt(seconds * Sounds.Rate)];

    static float Noise(System.Random random) => (float)random.NextDouble() * 2f - 1f;

    // How far a simple low-pass filter moves with every sample.
    static float Pole(float hertz) => 1f - Mathf.Exp(-Tau * hertz / Sounds.Rate);

    // Lets through what lies around one pitch, which may move. A larger width lets through more.
    struct Band
    {
        float low, band;

        public float Next(float sample, float hertz, float width)
        {
            var step = 2f * Mathf.Sin(Mathf.PI * hertz / Sounds.Rate);
            low += step * band;
            band += step * (sample - low - width * band);
            return band * width;
        }
    }
}
