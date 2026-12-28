using UnityEngine;

// The outside and the night: three quiet loops under one object, faded by Ambience.
public static class AmbienceBuilder
{
    public static Ambience Build(Transform root)
    {
        var owner = new GameObject("Ambience").transform;
        owner.SetParent(root, false);
        var city = Loop(owner, "City");
        var birds = Loop(owner, "Birdsong");
        var night = Loop(owner, "Night");
        return Wire.Set(owner.gameObject.AddComponent<Ambience>(), ("city", city), ("birds", birds), ("night", night));
    }

    static AudioSource Loop(Transform parent, string clip)
    {
        var child = new GameObject(clip).transform;
        child.SetParent(parent, false);
        var source = child.gameObject.AddComponent<AudioSource>();
        source.clip = Sounds.Load(clip);
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0f;
        return source;
    }
}
