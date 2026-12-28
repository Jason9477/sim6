using System.Linq;
using UnityEngine;

// Fetches real pictures of the monitors the boss can see. The server opens a
// browser tab per screen, so only the closest few are asked for.
public class ScreenPictures : MonoBehaviour
{
    [SerializeField] OfficeServer server;
    [SerializeField] OfficeFloor floor;
    [SerializeField] BossController boss;
    [SerializeField] Seat[] seats;
    [SerializeField] float range = 5.5f;
    [SerializeField] int most = 5;
    [SerializeField] float secondsBetween = 0.35f;

    int turn;
    bool busy;
    float next;

    void Update()
    {
        if (busy || Time.time < next || !floor.Connected || boss.AtComputer || Camera.main == null)
        {
            return;
        }
        var eye = Camera.main.transform;
        var visible = floor.Workers.Select(w => w.ActiveScreen).Where(s => s != null && s.Agent != null
                && CanSee(eye, s.transform))
            .Distinct().OrderBy(s => (s.transform.position - eye.position).sqrMagnitude)
            .Take(Mathf.Max(most, 8)).ToArray();
        next = Time.time + secondsBetween;
        if (visible.Length > 0)
        {
            Fetch(visible[turn++ % visible.Length]);
        }
    }

    bool CanSee(Transform eye, Transform screen)
    {
        // A screen faces the person sitting at it, which is its -Z side.
        var to = screen.position - eye.position;
        return to.magnitude < Mathf.Max(range, 9f) && Vector3.Dot(to, eye.forward) > 0f && Vector3.Dot(to, screen.forward) > 0f;
    }

    async void Fetch(DeskScreen screen)
    {
        busy = true;
        var agent = screen.Agent.id;
        var revision = screen.Revision;
        var jpeg = await server.Picture(agent);
        busy = false;
        if (this == null)
        {
            return;
        }
        if (jpeg == null)
        {
            next = Time.time + 4f;
        }
        else if (screen != null && screen.Agent != null && screen.Agent.id == agent && screen.Revision == revision)
        {
            screen.ShowPicture(jpeg);
        }
    }
}
