using System;
using UnityEngine;

// The quiet background of each room. The room the boss is in is heard; the others fade out over a second.
public class RoomTone : MonoBehaviour
{
    [Serializable]
    struct Room
    {
        public string name;
        public Rect floor;      // x and z on the floor plan
        public AudioClip clip;
        public float loud;      // 1 is as loud as volume says
    }

    [SerializeField] Room[] rooms;
    [SerializeField] float volume = 0.25f;
    [SerializeField] float fadeSeconds = 1f;

    AudioSource[] tones;
    Camera view;

    void Awake()
    {
        view = Camera.main;
        tones = new AudioSource[rooms.Length];
        for (var i = 0; i < rooms.Length; i++)
        {
            var child = new GameObject(rooms[i].name);
            child.transform.SetParent(transform, false);
            var tone = child.AddComponent<AudioSource>();
            tone.clip = rooms[i].clip;
            tone.loop = true;
            tone.spatialBlend = 0f;
            tone.volume = 0f;
            tone.Play();
            tones[i] = tone;
        }
    }

    void Update()
    {
        var at = view != null ? view.transform.position : Vector3.zero;
        var here = new Vector2(at.x, at.z);
        var step = volume * Time.deltaTime / fadeSeconds;
        for (var i = 0; i < tones.Length; i++)
        {
            var target = rooms[i].floor.Contains(here) ? volume * rooms[i].loud : 0f;
            tones[i].volume = Mathf.MoveTowards(tones[i].volume, target, step);
        }
    }
}
