using UnityEngine;

// The outside and the night: the city, the night and the rain, quiet loops under one object, faded by Ambience.
public static class AmbienceBuilder
{
    public static Ambience Build(Transform root)
    {
        var owner = new GameObject("Ambience").transform;
        owner.SetParent(root, false);
        var city = Loop(owner, "City");
        var night = Loop(owner, "Night");
        var rain = Loop(owner, "Rain");
        // The four outer walls of glass: the corner, the way across, and the way into the room.
        var weather = new GameObject("Weather");
        weather.transform.SetParent(root, false);
        const float w = Building.Width, d = Building.Depth;
        var panes = new[]
        {
            Pane(weather, "South", new Vector3(0, 0, 0), new Vector3(w, 0, 0), Vector3.forward),
            Pane(weather, "North", new Vector3(0, 0, d), new Vector3(w, 0, 0), Vector3.back),
            Pane(weather, "West", new Vector3(0, 0, 0), new Vector3(0, 0, d), Vector3.right),
            Pane(weather, "East", new Vector3(w, 0, 0), new Vector3(0, 0, d), Vector3.left)
        };
        Wire.Set(weather.AddComponent<Weather>(), ("rain", weather.AddComponent<Rain>()), ("panes", panes));
        return Wire.Set(owner.gameObject.AddComponent<Ambience>(), ("city", city), ("night", night), ("rain", rain));
    }

    static WindowRain Pane(GameObject weather, string name, Vector3 corner, Vector3 across, Vector3 inside)
    {
        var pane = new GameObject("Rain " + name);
        pane.transform.SetParent(weather.transform, false);
        return Wire.Set(pane.AddComponent<WindowRain>(), ("corner", corner), ("across", across), ("inside", -inside));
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
