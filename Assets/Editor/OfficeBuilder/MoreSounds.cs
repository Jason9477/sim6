using System.Collections.Generic;
using UnityEngine;

// The second set of sounds made from scratch: the bat and the gun, falling and jumping, a clap,
// people talking in another room, and what is heard of the world outside.
public static class MoreSounds
{
    const float Tau = Mathf.PI * 2f;

    public static void Build()
    {
        BatSwing();
        BatThump();
        GunShot();
        GunClick();
        BodyFall();
        Jump();
        Land();
        Clap();
        City();
        Birdsong();
        Night();
        Murmur("Murmur1", 41, 108f);
        Murmur("Murmur2", 42, 196f);
        Murmur("Murmur3", 43, 132f);
    }

    static void BatSwing()
    {
        var random = new System.Random(71);
        var sound = Empty(0.35f);
        var air = new Band();
        for (var i = 0; i < sound.Length; i++)
        {
            var bell = Mathf.Sin(Mathf.Pow(i / (float)sound.Length, 1.4f) * Mathf.PI);
            var speed = bell * bell;
            sound[i] = speed * air.Next(Noise(random), 260f + 620f * speed, 0.7f);
        }
        Save("BatSwing", sound);
    }

    static void BatThump()
    {
        var sound = Empty(0.4f);
        Thud(sound, 0f, 1f, 95f, 17f, new System.Random(72));
        Knock(sound, 0f, 0.35f, 55f, 410f, 880f, 1370f);
        Save("BatThump", sound);
    }

    static void GunShot()
    {
        var random = new System.Random(73);
        var dry = Empty(0.9f);
        float low = 0f, phase = 0f, dull = Pole(700f);
        for (var i = 0; i < dry.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            var noise = Noise(random);
            low += (noise - low) * dull;
            phase += (45f + 75f * Mathf.Exp(-t * 25f)) / Sounds.Rate;
            var crack = (noise - low) * Mathf.Exp(-t * 150f);
            var body = low * 2.2f * Mathf.Exp(-t * 32f);
            var thump = 0.9f * Mathf.Sin(phase * Tau) * Mathf.Exp(-t * 15f);
            dry[i] = (float)System.Math.Tanh(1.6f * (crack + body + thump));
        }

        // The walls send it back a few times, duller, and then the room dies away.
        var walls = new[] { (0.021f, 0.35f), (0.037f, 0.28f), (0.058f, 0.2f), (0.089f, 0.13f) };
        var sound = new float[dry.Length];
        float echo = 0f, tail = 0f, echoPole = Pole(1800f), tailPole = Pole(900f);
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            var back = 0f;
            foreach (var (delay, loud) in walls)
            {
                var from = i - (int)(delay * Sounds.Rate);
                back += from >= 0 ? loud * dry[from] : 0f;
            }
            echo += (back - echo) * echoPole;
            tail += (Noise(random) - tail) * tailPole;
            sound[i] = dry[i] + echo + 0.5f * tail * Mathf.Min(1f, t * 40f) * Mathf.Exp(-t * 7.5f);
        }
        Save("GunShot", sound);
    }

    static void GunClick()
    {
        var random = new System.Random(74);
        var sound = Empty(0.14f);
        Knock(sound, 0f, 0.4f, 190f, 2300f, 3700f, 5200f);
        Burst(sound, 0f, 0.5f, 400f, 3000f, random);
        Knock(sound, 0.055f, 0.7f, 150f, 1700f, 2900f, 4600f);
        Burst(sound, 0.055f, 0.8f, 350f, 2500f, random);
        Save("GunClick", sound);
    }

    static void BodyFall()
    {
        var random = new System.Random(75);
        var sound = Empty(0.7f);
        Thud(sound, 0f, 1f, 68f, 14f, random);
        Thud(sound, 0.14f, 0.5f, 82f, 18f, random);
        Cloth(sound, 0f, 0.5f, 0.6f, random);
        Save("BodyFall", sound);
    }

    static void Jump()
    {
        var random = new System.Random(76);
        var sound = Empty(0.3f);
        Thud(sound, 0f, 0.5f, 105f, 30f, random);
        Cloth(sound, 0.02f, 0.24f, 0.5f, random);
        Save("Jump", sound);
    }

    // Two feet, not quite together.
    static void Land()
    {
        var random = new System.Random(77);
        var sound = Empty(0.4f);
        Thud(sound, 0f, 1f, 80f, 20f, random);
        Thud(sound, 0.028f, 0.75f, 92f, 24f, random);
        Burst(sound, 0f, 0.25f, 90f, 1200f, random);
        Cloth(sound, 0.03f, 0.25f, 0.3f, random);
        Save("Land", sound);
    }

    static void Clap()
    {
        var random = new System.Random(78);
        var sound = Empty(0.3f);
        Burst(sound, 0f, 1f, 120f, 1100f, random);
        Burst(sound, 0.004f, 0.7f, 200f, 2400f, random);
        Burst(sound, 0.012f, 0.12f, 18f, 900f, random);
        Save("Clap", sound);
    }

    // Traffic far below, through closed windows. Cars swell and fade across the seam of the loop.
    static void City()
    {
        const int seconds = 12;
        var random = new System.Random(81);
        var rumble = Air(random, seconds, 45f, 140f);
        var tyres = Air(random, seconds, 180f, 650f);
        var cars = new[] { (1.2f, 1.1f, 0.5f), (3.9f, 1.5f, 0.8f), (6.1f, 0.9f, 0.4f), (8.6f, 1.6f, 0.7f), (11.3f, 1.2f, 0.55f) };
        var sound = new float[rumble.Length];
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            var passing = 0.5f;
            foreach (var (at, wide, loud) in cars)
            {
                var apart = (Mathf.Repeat(t - at + seconds / 2f, seconds) - seconds / 2f) / wide;
                passing += loud * Mathf.Exp(-apart * apart);
            }
            sound[i] = 0.15f * rumble[i] * (0.8f + 0.2f * passing) + 0.1f * tyres[i] * passing;
        }

        // One horn a long way off, and its echo between the houses.
        const float blow = 0.45f;
        foreach (var (start, loud) in new[] { (5.2f, 0.05f), (5.55f, 0.018f), (5.95f, 0.007f) })
        {
            var first = (int)(start * Sounds.Rate);
            for (var i = 0; i < blow * Sounds.Rate; i++)
            {
                var t = i / (float)Sounds.Rate;
                var edge = Mathf.Clamp01(t / 0.05f) * Mathf.Clamp01((blow - t) / 0.12f);
                sound[first + i] += loud * edge * (Mathf.Sin(t * 392f * Tau) + 0.8f * Mathf.Sin(t * 494f * Tau) + 0.15f * Mathf.Sin(t * 784f * Tau));
            }
        }
        Loop("City", sound);
    }

    // Four short songs with long rests. It is silent at both ends, so it loops by itself.
    static void Birdsong()
    {
        var random = new System.Random(82);
        float Some() => (float)random.NextDouble();
        var sound = Empty(10f);
        foreach (var (start, notes, pitch, loud) in new[] { (0.7f, 4, 3900f, 0.6f), (3.4f, 6, 4700f, 0.35f), (6.2f, 3, 3300f, 0.5f), (8.1f, 5, 4300f, 0.3f) })
        {
            var at = start;
            for (var n = 0; n < notes; n++)
            {
                var seconds = 0.07f + 0.08f * Some();
                var from = pitch * (0.9f + 0.25f * Some());
                var to = from * (0.75f + 0.5f * Some());
                Chirp(sound, at, seconds, from, to, loud);
                Chirp(sound, at + 0.13f, seconds, from, to, loud * 0.12f);
                at += seconds + 0.04f + 0.09f * Some();
            }
        }
        Save("Birdsong", sound);
    }

    // The hum fits a whole number of waves into the loop, and the crickets keep their beat over the seam.
    static void Night()
    {
        const int seconds = 12;
        var sound = Air(new System.Random(83), seconds, 40f, 170f);
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            sound[i] = 0.1f * sound[i] + 0.04f * Mathf.Sin(t * 100f * Tau) + 0.015f * Mathf.Sin(t * 200f * Tau);
        }
        foreach (var (start, every, pitch, loud) in new[] { (0.2f, 0.75f, 4300f, 0.05f), (0.5f, 1f, 3950f, 0.025f) })
        {
            for (var at = start; at < seconds - 0.2f; at += every)
            {
                var swell = 0.7f + 0.3f * Mathf.Sin(at / seconds * 2f * Tau);
                for (var n = 0; n < 3; n++)
                {
                    Chirp(sound, at + n * 0.032f, 0.024f, pitch, pitch * 0.98f, loud * swell);
                }
            }
        }
        Loop("Night", sound);
    }

    // Somebody talks behind a wall. Voice pulses go through two moving resonances in the rhythm of
    // syllables and sentences, and the wall keeps back everything bright. There are no words in it.
    static void Murmur(string name, int seed, float voice)
    {
        var random = new System.Random(seed);
        float Some() => (float)random.NextDouble();
        var syllables = new List<(float start, float seconds, float loud, float pitch, float low, float high)>();
        var at = 0.2f;
        while (at < 5.1f)
        {
            var count = random.Next(4, 9);
            for (var n = 0; n < count && at < 5.2f; n++)
            {
                var seconds = 0.11f + 0.11f * Some() + (n == count - 1 ? 0.08f : 0f);
                var pitch = voice * (1.14f - 0.24f * n / count + 0.1f * (Some() - 0.5f));
                syllables.Add((at, seconds, 0.55f + 0.45f * Some(), pitch, 300f + 380f * Some(), 850f + 850f * Some()));
                at += seconds + 0.015f + 0.03f * Some();
            }
            at += 0.35f + 0.45f * Some();
        }

        var sound = Empty(6f);
        Band throat = new Band(), mouth = new Band();
        float phase = 0f, tone = voice, low = 450f, high = 1200f, near = 0f, far = 0f;
        float glide = Pole(6f), wall = Pole(750f);
        var now = 0;
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            while (now < syllables.Count - 1 && t >= syllables[now + 1].start)
            {
                now++;
            }
            var part = syllables[now];
            var along = Mathf.Clamp01((t - part.start) / part.seconds);
            var loud = part.loud * Mathf.Sin(along * Mathf.PI);
            tone += (part.pitch - tone) * glide;
            low += (part.low - low) * glide;
            high += (part.high - high) * glide;
            phase = Mathf.Repeat(phase + tone / Sounds.Rate, 1f);
            var pulse = loud * (Mathf.Pow(0.5f + 0.5f * Mathf.Cos(phase * Tau), 16f) + 0.04f * Noise(random));
            var speech = throat.Next(pulse, low, 0.35f) + 0.5f * mouth.Next(pulse, high, 0.25f);
            near += (speech - near) * wall;
            far += (near - far) * wall;
            sound[i] = far;
        }
        Save(name, sound);
    }

    // Something heavy and soft hits the floor: a tone that sinks, and dull noise.
    static void Thud(float[] sound, float start, float loud, float hertz, float decay, System.Random random)
    {
        var first = (int)(start * Sounds.Rate);
        float phase = 0f, soft = 0f;
        for (var i = first; i < sound.Length; i++)
        {
            var t = (i - first) / (float)Sounds.Rate;
            phase += hertz * (0.6f + 0.6f * Mathf.Exp(-t * 30f)) / Sounds.Rate;
            soft += (Noise(random) - soft) * 0.05f;
            sound[i] += loud * Mathf.Min(1f, t * 400f) * Mathf.Exp(-t * decay) * (0.6f * Mathf.Sin(phase * Tau) + 2f * soft);
        }
    }

    // Something hard rings for a moment, the high pitches shortest.
    static void Knock(float[] sound, float start, float loud, float decay, params float[] pitches)
    {
        var first = (int)(start * Sounds.Rate);
        for (var i = first; i < sound.Length; i++)
        {
            var t = (i - first) / (float)Sounds.Rate;
            for (var n = 0; n < pitches.Length; n++)
            {
                sound[i] += loud / (n + 1) * Mathf.Exp(-t * decay * (1f + n * 0.5f)) * Mathf.Sin(t * pitches[n] * Tau);
            }
        }
    }

    // A short slap of noise around one pitch.
    static void Burst(float[] sound, float start, float loud, float decay, float hertz, System.Random random)
    {
        var first = (int)(start * Sounds.Rate);
        var band = new Band();
        for (var i = first; i < sound.Length; i++)
        {
            var t = (i - first) / (float)Sounds.Rate;
            sound[i] += loud * Mathf.Min(1f, t * 2000f) * Mathf.Exp(-t * decay) * band.Next(Noise(random), hertz, 0.9f);
        }
    }

    // Clothes rustle: high noise that comes in small strokes.
    static void Cloth(float[] sound, float start, float seconds, float loud, System.Random random)
    {
        var first = (int)(start * Sounds.Rate);
        var count = (int)(seconds * Sounds.Rate);
        var band = new Band();
        for (var i = 0; i < count && first + i < sound.Length; i++)
        {
            var strokes = 0.45f + 0.55f * Mathf.PerlinNoise(i * 0.0007f, 5.3f);
            sound[first + i] += loud * strokes * Mathf.Sin(i / (float)count * Mathf.PI) * band.Next(Noise(random), 1700f, 1.1f);
        }
    }

    // One note of a bird or a cricket.
    static void Chirp(float[] sound, float start, float seconds, float from, float to, float loud)
    {
        var first = (int)(start * Sounds.Rate);
        var count = (int)(seconds * Sounds.Rate);
        var phase = 0f;
        for (var i = 0; i < count && first + i < sound.Length; i++)
        {
            var along = i / (float)count;
            var bell = Mathf.Sin(along * Mathf.PI);
            phase += (Mathf.Lerp(from, to, along) + 120f * Mathf.Sin(along * seconds * 28f * Tau)) / Sounds.Rate;
            sound[first + i] += loud * bell * bell * Mathf.Sin(phase * Tau);
        }
    }

    // Noise between two pitches as a loop, its end blended into its start. The average level is 1.
    static float[] Air(System.Random random, int seconds, float from, float to)
    {
        const int blend = Sounds.Rate;
        var raw = new float[Sounds.Rate * seconds + blend];
        float first = 0f, second = 0f, low = 0f, top = Pole(to), bottom = Pole(from);
        for (var i = 0; i < raw.Length; i++)
        {
            first += (Noise(random) - first) * top;
            second += (first - second) * top;
            low += (second - low) * bottom;
            raw[i] = second - low;
        }
        var loop = new float[Sounds.Rate * seconds];
        var power = 0.0;
        for (var i = 0; i < loop.Length; i++)
        {
            var turn = Mathf.Min(1f, i / (float)blend) * Mathf.PI / 2f;
            loop[i] = i < blend ? raw[i] * Mathf.Sin(turn) + raw[i + loop.Length] * Mathf.Cos(turn) : raw[i];
            power += loop[i] * loop[i];
        }
        var level = Mathf.Sqrt((float)(power / loop.Length));
        for (var i = 0; i < loop.Length; i++)
        {
            loop[i] /= level;
        }
        return loop;
    }

    // Starts and ends at zero.
    static void Save(string name, float[] sound)
    {
        const float rise = 24f, fall = 880f;
        for (var i = 0; i < sound.Length; i++)
        {
            sound[i] *= Mathf.Min(1f, i / rise) * Mathf.Min(1f, (sound.Length - 1 - i) / fall);
        }
        Sounds.Save(name, sound);
    }

    // A loop that never rests is turned to begin where it is nearest to zero. The seam stays whole.
    static void Loop(string name, float[] sound)
    {
        var start = 0;
        for (var i = 1; i < Sounds.Rate / 10; i++)
        {
            if (Mathf.Abs(sound[i]) < Mathf.Abs(sound[start]))
            {
                start = i;
            }
        }
        var turned = new float[sound.Length];
        for (var i = 0; i < turned.Length; i++)
        {
            turned[i] = sound[(i + start) % sound.Length];
        }
        Sounds.Save(name, turned);
    }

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
