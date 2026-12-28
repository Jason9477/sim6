using UnityEngine;

// A fridge with a glass door. F swings it open and shut, and the light inside fades with it.
// Once the boss has walked away, the door falls shut by itself.
public class Fridge : Usable
{
    static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    [SerializeField] Transform door;        // turns on its hinge
    [SerializeField] Collider doorShape;
    [SerializeField] Renderer inside;       // the walls and light strips that glow
    [SerializeField] Light lamp;
    [SerializeField] AudioSource sound;
    [SerializeField] float openAngle = 100f;
    [SerializeField] float seconds = 0.8f;
    [SerializeField] float leftAlone = 4f;  // metres

    MaterialPropertyBlock block;
    Color[] glow;
    Transform user;
    float brightness;
    float lit;
    float angle;
    float target;
    float speed;

    public bool IsOpen => target > 0f && angle > 30f;

    void Awake()
    {
        block = new MaterialPropertyBlock();
        var materials = inside.sharedMaterials;
        glow = new Color[materials.Length];
        for (var i = 0; i < glow.Length; i++)
        {
            glow[i] = materials[i].GetColor(Emission);
        }
        brightness = lamp.intensity;
        Shine(0f);
        enabled = false;
    }

    public override string Prompt(BossController boss) => target == 0f ? "Open" : "Close";

    public override void Use(BossController boss)
    {
        user = boss.transform;
        Swing(target == 0f ? openAngle : 0f);
    }

    void Swing(float to)
    {
        target = to;
        enabled = true;
        if (sound != null)
        {
            sound.pitch = Random.Range(1.05f, 1.15f);
            sound.Play();
        }
    }

    // Only runs while the door is open or moving.
    void Update()
    {
        if (target > 0f && (user.position - transform.position).sqrMagnitude > leftAlone * leftAlone)
        {
            Swing(0f);
        }
        if (angle == target)
        {
            return;
        }
        angle = Mathf.SmoothDamp(angle, target, ref speed, seconds * 0.4f);
        if (Mathf.Abs(angle - target) < 0.05f && Mathf.Abs(speed) < 1f)
        {
            angle = target;
            speed = 0f;
            enabled = target > 0f;
        }
        door.localRotation = Quaternion.Euler(0f, angle, 0f);
        // Like the other doors: closed it stops the boss, moving or open it never pushes anybody.
        doorShape.isTrigger = angle > 3f;
        var light = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(2f, 25f, angle));
        if (light != lit)
        {
            Shine(light);
        }
    }

    void Shine(float amount)
    {
        lit = amount;
        lamp.enabled = amount > 0f;
        lamp.intensity = brightness * amount;
        for (var i = 0; i < glow.Length; i++)
        {
            block.SetVector(Emission, glow[i] * amount);    // not SetColor, which would convert the glow once more
            inside.SetPropertyBlock(block, i);
        }
    }
}
