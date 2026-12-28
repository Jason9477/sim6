using System.Collections;
using UnityEngine;

// The lamp on the boss's desk. Its light and its glowing strip fade in and out together.
public class DeskLamp : Usable
{
    static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    [SerializeField] Light bulb;
    [SerializeField] Renderer strip;
    [SerializeField] AudioSource click;
    [SerializeField] float brightness = 0.5f;
    [SerializeField] float seconds = 0.7f;
    [SerializeField] bool on;

    MaterialPropertyBlock look;
    Color glow;
    float shown;

    void Awake()
    {
        look = new MaterialPropertyBlock();
        glow = strip.sharedMaterial.GetColor(Emission);
        shown = on ? 1f : 0f;
        Show();
    }

    public override string Prompt(BossController boss) => on ? "Turn off" : "Turn on";

    public override void Use(BossController boss)
    {
        on = !on;
        click.Play();
        StopAllCoroutines();
        StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        var goal = on ? 1f : 0f;
        while (shown != goal)
        {
            shown = Mathf.MoveTowards(shown, goal, Time.deltaTime / seconds);
            Show();
            yield return null;
        }
    }

    void Show()
    {
        var amount = Mathf.SmoothStep(0f, 1f, shown);
        bulb.intensity = brightness * amount;
        bulb.enabled = shown > 0f;
        // As a plain vector: the color on the material is a finished light value already.
        look.SetVector(Emission, glow * amount);
        strip.SetPropertyBlock(look);
    }
}
