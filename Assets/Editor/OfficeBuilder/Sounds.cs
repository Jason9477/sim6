using System.IO;
using UnityEditor;
using UnityEngine;

// Office sounds made from scratch: keyboards, footsteps, the elevator bell,
// doors, and the quiet hum of the air conditioning.
public static class Sounds
{
    public const string Folder = "Assets/Office/Audio";
    public const int Rate = 44100;

    public static AudioClip Load(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}/{name}.wav");

    public static void Build()
    {
        Directory.CreateDirectory(Folder);
        Typing();
        for (var i = 0; i < 4; i++)
        {
            var step = new float[(int)(Rate * 0.22f)];
            Step(step, 0, new System.Random(i + 50), 1f);
            Save("Step" + (i + 1), step);
        }
        var walk = new float[(int)(Rate * 1.12f)];
        var random = new System.Random(60);
        Step(walk, 0, random, 0.8f);
        Step(walk, Rate * 56 / 100, random, 0.72f);
        Save("Walking", walk);
        Bell();
        Door();
        Air();
        Coffee();
        Water();
        Small();
    }

    // Grinding, then pouring under pressure.
    static void Coffee()
    {
        var random = new System.Random(12);
        var sound = new float[Rate * 5];
        float low = 0f, mid = 0f;
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Rate;
            var noise = (float)random.NextDouble() * 2f - 1f;
            low += (noise - low) * 0.05f;
            mid += (noise - mid) * 0.35f;
            var grind = Mathf.Clamp01(t / 0.1f) * Mathf.Clamp01((1.5f - t) / 0.12f);
            var pour = Mathf.Clamp01((t - 1.6f) / 0.4f) * Mathf.Clamp01((5f - t) / 0.6f);
            sound[i] = grind * (mid * 0.4f + 0.16f * Mathf.Sin(t * 128f * 6.283f) + 0.1f * Mathf.Sin(t * 257f * 6.283f + low * 4f))
                + pour * (low * 0.7f + mid * 0.1f + 0.07f * Mathf.Sin(t * 50f * 6.283f) + 0.05f * Mathf.Sin(t * 100f * 6.283f));
        }
        Save("Coffee", sound);
    }

    static void Water()
    {
        const int blend = Rate / 2;
        var random = new System.Random(14);
        var raw = new float[Rate * 3 + blend];
        float soft = 0f, softer = 0f;
        for (var i = 0; i < raw.Length; i++)
        {
            var noise = (float)random.NextDouble() * 2f - 1f;
            soft += (noise - soft) * 0.45f;
            softer += (noise - softer) * 0.08f;
            raw[i] = (soft - softer) * (0.8f + 0.2f * Mathf.PerlinNoise(i * 0.0011f, 3f));
        }
        var sound = new float[Rate * 3];
        for (var i = 0; i < sound.Length; i++)
        {
            var mix = i < blend ? i / (float)blend : 1f;
            sound[i] = raw[i] * mix + (i < blend ? raw[i + sound.Length] * (1f - mix) : 0f);
        }
        Save("WaterTap", sound);
    }

    // A light switch, a new message, and a sip of coffee.
    static void Small()
    {
        var random = new System.Random(16);
        var click = new float[(int)(Rate * 0.08f)];
        for (var i = 0; i < click.Length; i++)
        {
            var t = i / (float)Rate;
            click[i] = Mathf.Exp(-t * 260f) * (0.6f * Mathf.Sin(t * 1500f * 6.283f) + 0.5f * ((float)random.NextDouble() * 2f - 1f));
        }
        Save("Click", click);

        var message = new float[(int)(Rate * 0.7f)];
        foreach (var (start, note) in new[] { (0f, 987.8f), (0.11f, 1318.5f) })
        {
            for (var i = (int)(start * Rate); i < message.Length; i++)
            {
                var t = i / (float)Rate - start;
                message[i] += Mathf.Min(1f, t * 500f) * Mathf.Exp(-t * 9f) * (0.4f * Mathf.Sin(t * note * 6.283f) + 0.08f * Mathf.Sin(t * note * 2f * 6.283f));
            }
        }
        Save("Message", message);

        var sip = new float[(int)(Rate * 0.55f)];
        var air = 0f;
        for (var i = 0; i < sip.Length; i++)
        {
            var t = i / (float)Rate;
            air += (((float)random.NextDouble() * 2f - 1f) - air) * Mathf.Lerp(0.15f, 0.4f, t / 0.4f);
            sip[i] = air * Mathf.Sin(Mathf.Clamp01(t / 0.4f) * Mathf.PI) * (0.7f + 0.3f * Mathf.Sin(t * 60f * 6.283f));
        }
        Save("Sip", sip);
    }

    static void Typing()
    {
        var random = new System.Random(8);
        var sound = new float[Rate * 11];
        var at = 0.1f;
        while (at < 10.7f)
        {
            Key(sound, (int)(at * Rate), random, random.NextDouble() < 0.12 ? 1f : 0.45f + 0.35f * (float)random.NextDouble());
            at += random.NextDouble() < 0.1 ? 0.35f + 0.7f * (float)random.NextDouble() : 0.075f + 0.12f * (float)random.NextDouble();
        }
        Save("Typing", sound);
    }

    static void Key(float[] sound, int start, System.Random random, float loud)
    {
        var tone = 1900f + 900f * (float)random.NextDouble();
        var body = 210f + 90f * (float)random.NextDouble();
        for (var i = 0; i < Rate * 0.07f && start + i < sound.Length; i++)
        {
            var t = i / (float)Rate;
            var noise = (float)random.NextDouble() * 2f - 1f;
            sound[start + i] += loud * (noise * 0.3f * Mathf.Exp(-t * 420f) + Mathf.Sin(t * tone * 6.283f) * 0.1f * Mathf.Exp(-t * 260f) + Mathf.Sin(t * body * 6.283f) * 0.28f * Mathf.Exp(-t * 75f));
        }
    }

    static void Step(float[] sound, int start, System.Random random, float loud)
    {
        var low = 0f;
        var pitch = 78f + 22f * (float)random.NextDouble();
        for (var i = 0; i < Rate * 0.2f && start + i < sound.Length; i++)
        {
            var t = i / (float)Rate;
            low += (((float)random.NextDouble() * 2f - 1f) - low) * 0.12f;
            var heel = Mathf.Exp(-t * 42f);
            var toe = t > 0.07f ? 0.4f * Mathf.Exp(-(t - 0.07f) * 55f) : 0f;
            sound[start + i] += loud * (low * 0.75f * (heel + toe) + Mathf.Sin(t * pitch * 6.283f) * 0.45f * Mathf.Exp(-t * 34f)) * Mathf.Min(1f, t * 900f);
        }
    }

    static void Bell()
    {
        var sound = new float[Rate * 2];
        foreach (var (start, note) in new[] { (0f, 880f), (0.28f, 659.3f) })
        {
            for (var i = (int)(start * Rate); i < sound.Length; i++)
            {
                var t = i / (float)Rate - start;
                sound[i] += Mathf.Min(1f, t * 400f) * Mathf.Exp(-t * 3.4f) * (0.24f * Mathf.Sin(t * note * 6.283f) + 0.09f * Mathf.Sin(t * note * 2.01f * 6.283f) + 0.04f * Mathf.Sin(t * note * 3.9f * 6.283f));
            }
        }
        Save("ElevatorBell", sound);
    }

    static void Door()
    {
        var random = new System.Random(4);
        var sound = new float[(int)(Rate * 0.75f)];
        var low = 0f;
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Rate;
            low += (((float)random.NextDouble() * 2f - 1f) - low) * 0.05f;
            var latch = Mathf.Exp(-t * 130f) * 0.4f * Mathf.Sin(t * 520f * 6.283f);
            sound[i] = latch + low * 0.55f * Mathf.Sin(Mathf.Clamp01(t / 0.7f) * Mathf.PI);
        }
        Save("Door", sound);
    }

    static void Air()
    {
        const int seconds = 14;
        const int blend = Rate * 2;
        var random = new System.Random(2);
        var raw = new float[Rate * seconds + blend];
        float slow = 0f, soft = 0f;
        for (var i = 0; i < raw.Length; i++)
        {
            var noise = (float)random.NextDouble() * 2f - 1f;
            slow += (noise - slow) * 0.012f;
            soft += (noise - soft) * 0.09f;
            var t = i / (float)Rate;
            raw[i] = slow * 2.2f + soft * 0.1f + 0.012f * Mathf.Sin(t * 100f * 6.283f) + 0.006f * Mathf.Sin(t * 200f * 6.283f);
        }
        // Blend the end into the start, so the loop has no click.
        var sound = new float[Rate * seconds];
        for (var i = 0; i < sound.Length; i++)
        {
            var mix = i < blend ? i / (float)blend : 1f;
            sound[i] = raw[i] * mix + (i < blend ? raw[i + sound.Length] * (1f - mix) : 0f);
        }
        Save("AirConditioning", sound);
    }

    public static void Save(string name, float[] samples)
    {
        var peak = 0.001f;
        foreach (var sample in samples)
        {
            peak = Mathf.Max(peak, Mathf.Abs(sample));
        }
        var path = $"{Folder}/{name}.wav";
        using (var file = new BinaryWriter(File.Create(path)))
        {
            file.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            file.Write(36 + samples.Length * 2);
            file.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            file.Write(16);
            file.Write((short)1);
            file.Write((short)1);
            file.Write(Rate);
            file.Write(Rate * 2);
            file.Write((short)2);
            file.Write((short)16);
            file.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            file.Write(samples.Length * 2);
            foreach (var sample in samples)
            {
                file.Write((short)(sample / peak * 0.8f * short.MaxValue));
            }
        }
        AssetDatabase.ImportAsset(path);
    }
}
