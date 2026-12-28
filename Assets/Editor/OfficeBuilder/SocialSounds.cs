using UnityEngine;

// Four social sounds made from scratch: a desk phone ringing twice, a few people clapping,
// a paper ball dropping into a metal bin, and soft rain on glass that loops without a seam.
public static class SocialSounds
{
    const float Tau = Mathf.PI * 2f;

    public static void Build()
    {
        PhoneRing();
        Applause();
        BinDrop();
        Rain();
    }

    // Two rings of a desk phone: two tones together, switched on and off twenty-five times a second.
    static void PhoneRing()
    {
        var sound = Empty(1.3f);
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            var on = Gate(t, 0f, 0.4f) + Gate(t, 0.6f, 1f);
            var flutter = Mathf.Clamp01(Mathf.Sin(t * 25f * Tau) * 4f + 0.5f);
            sound[i] = 0.4f * on * flutter * (Mathf.Sin(t * 480f * Tau) + Mathf.Sin(t * 620f * Tau));
        }
        Save("PhoneRing", sound);
    }

    // A few people clapping at the end of a meeting: short bursts of noise, scattered over two seconds.
    static void Applause()
    {
        var random = new System.Random(96);
        var sound = Empty(2.6f);
        for (var i = 0; i < 22; i++)
        {
            var at = 0.1f + 2.2f * (float)random.NextDouble();
            var loud = 0.25f + 0.35f * (float)random.NextDouble();
            Clap(sound, at, loud, random);
        }
        Save("Applause", sound);
    }

    // A crumpled ball hits the rim and bounces twice, then the metal bin rings for a moment.
    static void BinDrop()
    {
        var random = new System.Random(97);
        var sound = Empty(1.2f);
        Thump(sound, 0f, 0.5f, random);
        Thump(sound, 0.11f, 0.3f, random);
        Thump(sound, 0.17f, 0.15f, random);
        Ring(sound, 0.19f, 0.35f);
        Save("BinDrop", sound);
    }

    // Rain on glass: a soft hiss with drops ticking on it. It is made to wrap around, so the loop has no seam.
    static void Rain()
    {
        var random = new System.Random(98);
        var length = Sounds.Rate * 4;
        var hiss = new float[length];
        var pole = Pole(3000f);
        var level = 0f;
        for (var lap = 0; lap < 2; lap++)
        {
            for (var i = 0; i < length; i++)
            {
                level += (Noise(random) - level) * pole;
                if (lap == 1)
                {
                    hiss[i] = level;
                }
            }
        }
        var peak = 0f;
        for (var i = 0; i < length; i++)
        {
            peak = Mathf.Max(peak, Mathf.Abs(hiss[i]));
        }
        var drops = Sounds.Rate / 50;
        for (var d = 0; d < 60; d++)
        {
            var at = random.Next(length);
            var loud = 0.1f + 0.2f * (float)random.NextDouble();
            for (var j = 0; j < drops; j++)
            {
                var t = j / (float)Sounds.Rate;
                var drop = loud * Mathf.Exp(-t * 250f) * (0.5f * Mathf.Sin(t * 3200f * Tau) + 0.5f * Noise(random));
                hiss[(at + j) % length] += drop;
            }
        }
        for (var i = 0; i < length; i++)
        {
            hiss[i] *= 0.25f / peak;
        }
        Sounds.Save("Rain", hiss);
    }

    // One pair of hands: a short burst of bright noise.
    static void Clap(float[] sound, float start, float loud, System.Random random)
    {
        var first = Start(sound, start);
        var last = Mathf.Min(sound.Length, first + Sounds.Rate / 10);
        var previous = 0f;
        for (var i = first; i < last; i++)
        {
            var t = (i - first) / (float)Sounds.Rate;
            var sample = Noise(random);
            sound[i] += loud * Mathf.Exp(-t * 70f) * (sample - previous);
            previous = sample;
        }
    }

    // A soft thud of paper hitting the rim.
    static void Thump(float[] sound, float start, float loud, System.Random random)
    {
        var first = Start(sound, start);
        for (var i = first; i < sound.Length; i++)
        {
            var t = (i - first) / (float)Sounds.Rate;
            sound[i] += loud * (Mathf.Exp(-t * 80f) * Noise(random) + 0.5f * Mathf.Exp(-t * 40f) * Mathf.Sin(t * 180f * Tau));
        }
    }

    // The metal bin ringing after the impact.
    static void Ring(float[] sound, float start, float loud)
    {
        var first = Start(sound, start);
        for (var i = first; i < sound.Length; i++)
        {
            var t = (i - first) / (float)Sounds.Rate;
            sound[i] += 0.5f * loud * Mathf.Exp(-t * 9f) * (Mathf.Sin(t * 1400f * Tau) + 0.6f * Mathf.Sin(t * 2350f * Tau));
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

    static int Start(float[] sound, float seconds) => Mathf.Min(sound.Length, (int)(seconds * Sounds.Rate));

    static float[] Empty(float seconds) => new float[Mathf.RoundToInt(seconds * Sounds.Rate)];

    static float Noise(System.Random random) => (float)random.NextDouble() * 2f - 1f;

    // How far a simple low-pass filter moves with every sample.
    static float Pole(float hertz) => 1f - Mathf.Exp(-Tau * hertz / Sounds.Rate);
}
