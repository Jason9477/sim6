using UnityEngine;

// A printer: F hums for a few seconds and a sheet slides out.
public class Printer : Usable
{
    [SerializeField] Transform sheet;
    [SerializeField] Vector3 sheetOut = new Vector3(0f, 0f, 0.3f);
    [SerializeField] AudioSource hum;
    [SerializeField] float seconds = 3f;

    Vector3 sheetIn;
    float startedAt;
    bool printing;

    void Start()
    {
        if (sheet != null)
        {
            sheetIn = sheet.localPosition;
        }
    }

    public override string Prompt(BossController boss) => printing ? "" : "Print";

    public override void Use(BossController boss)
    {
        if (printing)
        {
            return;
        }
        printing = true;
        startedAt = Time.time;
        if (hum != null)
        {
            hum.Play();
        }
    }

    void Update()
    {
        if (!printing)
        {
            return;
        }
        float t = Mathf.Clamp01((Time.time - startedAt) / seconds);
        if (sheet != null)
        {
            float e = t * t * (3f - 2f * t);
            sheet.localPosition = Vector3.Lerp(sheetIn, sheetIn + sheetOut, e);
        }
        if (t >= 1f)
        {
            printing = false;
            if (hum != null)
            {
                hum.Stop();
            }
        }
    }
}
