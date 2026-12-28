using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// What an employee does with the boss, hand to hand: brings a coffee or a printed page, shows
// their work on their own screen, presents on the big one, and minds the reception desk.
public partial class Worker
{
    static readonly string[] CoffeeWords = { "Here's your coffee, boss.", "One coffee. Careful, it's hot.", "Here you go, fresh one.", "Coffee's here." };
    static readonly string[] CoffeeWordsGrumpy = { "Your coffee.", "Here. Coffee.", "There you go." };
    static readonly string[] PageWords = { "Here's the page you wanted.", "Fresh from the printer.", "Here, have a look at this." };

    const float ArmsLength = 0.95f;

    bool offering;          // holds something out to the boss
    bool handedOver;
    float touching;
    bool showing;           // explains something on a screen
    Vector3 pointAt;
    float pointing;
    Transform page;         // a printed sheet in the hand
    float visitorUntil;

    bool Grumpy => Info.mood == "angry" || Info.mood == "annoyed" || Info.mood == "hurt";
    static string Pick(string[] words) => words[UnityEngine.Random.Range(0, words.Length)];

    // ---- Room for everybody ----

    public Vector3? Goal { get; private set; }          // where they are walking to
    public bool OnFeet => seated <= 0f && !IsDown && !onFloor;
    public bool Offering => offering;
    public bool WithBoss => touch != null;

    public void Nudge(Vector3 step)
    {
        if (walker.enabled)
        {
            walker.Move(step);
        }
        else if (OnFeet && NavMesh.SamplePosition(transform.position + step, out var hit, 0.15f, NavMesh.AllAreas))
        {
            transform.position = new Vector3(hit.position.x, transform.position.y, hit.position.z);
        }
    }

    // ---- From hand to hand ----

    Vector3 BetweenUs()
    {
        var mine = transform.position + Vector3.up * 1.24f;
        var theirs = new Vector3(boss.position.x, boss.position.y - 0.3f, boss.position.z);
        return Vector3.Lerp(mine, theirs, 0.5f) + transform.right * 0.06f;
    }

    // Walks up to the boss and holds it out until the boss, with a free hand, takes it.
    IEnumerator HandOver(string words, Func<bool> cancel, float patience, Action<Vector3> give)
    {
        handedOver = false;
        touching = 0f;
        var said = false;
        var tries = 0;
        while (!cancel() && patience > 0f && tries < 8)
        {
            if (BossDistance() > ArmsLength + (offering ? 0.45f : 0.15f) && Beside(ArmsLength, out var place) && Apart(place, transform.position) > 0.12f)
            {
                offering = false;
                reachGoal = 0f;
                tries++;
                var began = boss.position;
                yield return WalkTo(place, () => cancel() || Apart(boss.position, began) > 0.8f);
                continue;
            }
            var to = boss.position - transform.position;
            to.y = 0f;
            StandStill(Quaternion.LookRotation(to), "Stand");
            Glance(boss.position);
            var free = !bossSelf.HandsFull && !bossSelf.AtComputer && !bossSelf.Paused;
            offering = FacesBoss && BossDistance() < 1.6f;
            reachFor = BetweenUs();
            reachGoal = offering ? 1f : 0f;
            if (offering && !said)
            {
                said = true;
                Say(words);
            }
            var sees = Vector3.Angle(Vector3.ProjectOnPlane(boss.forward, Vector3.up), -to) < 65f;
            if (free && sees && reach > 0.9f)
            {
                bossSelf.ReachFor(reachFor);
                touching += Time.deltaTime;
                if (touching > 0.35f)
                {
                    handedOver = true;
                    give(reachFor);
                    break;
                }
            }
            else
            {
                touching = 0f;
                patience -= Time.deltaTime;
            }
            yield return null;
        }
        offering = false;
        reachGoal = 0f;
        for (var time = 0f; handedOver && time < 1.4f; time += Time.deltaTime)
        {
            Glance(boss.position);
            yield return null;
        }
    }

    // Makes a coffee and puts it right into the boss's hand, or on the desk when the hands are not free.
    IEnumerator Serve()
    {
        yield return GetUp();
        if (served)
        {
            while (Wanted() == "serve")
            {
                StandStill(transform.rotation, "Stand");
                yield return null;
            }
            yield break;
        }
        Func<bool> cancel = () => Wanted() != "serve";
        if (!mug.gameObject.activeSelf)
        {
            yield return MakeCoffee(floor.FindSpot("coffee", transform.position), cancel);
        }
        if (!cancel())
        {
            yield return HandOver(Pick(Grumpy ? CoffeeWordsGrumpy : CoffeeWords), cancel, 14f, at =>
            {
                mug.gameObject.SetActive(false);
                bossSelf.TakeMug(BossController.FullMug, at);
            });
        }
        if (cancel())
        {
            yield break;
        }
        if (!handedOver)
        {
            Say("I'll put it on your desk.");
            var cup = floor.BossCup;
            yield return WalkTo(cup.Stand.position, cancel);
            for (var time = 0f; !cancel() && time < 0.5f; time += Time.deltaTime)
            {
                StandStill(cup.Stand.rotation, "Stand");
                yield return null;
            }
            if (cancel())
            {
                yield break;
            }
            reachFor = cup.transform.position;
            reachGoal = 1f;
            yield return new WaitForSeconds(0.8f);
            mug.gameObject.SetActive(false);
            cup.Fill();
            reachGoal = 0f;
        }
        served = true;
        floor.Server.Did(Info.id, "serve");
    }

    // The boss gives them the coffee in his hand.
    public void TakeCoffee()
    {
        if (OnFeet && !mug.gameObject.activeSelf && bossSelf.HasMug)
        {
            StartCoroutine(Receive());
        }
    }

    IEnumerator Receive()
    {
        Listen(true);
        for (var time = 0f; time < 3f && reach < 0.9f; time += Time.deltaTime)
        {
            reachFor = BetweenUs();
            reachGoal = FacesBoss ? 1f : 0f;
            yield return null;
        }
        reachGoal = 0f;
        if (bossSelf.HasMug && BossDistance() < 2f)
        {
            bossSelf.GiveMug();
            mug.gameObject.SetActive(true);
            floor.Server.Touch(Info.id, "gift");
        }
        yield return new WaitForSeconds(0.8f);
        Listen(false);
    }

    // Prints what the boss asked for and brings it.
    IEnumerator BringPage()
    {
        yield return GetUp();
        Func<bool> cancel = () => Wanted() != "page";
        var printer = floor.Printer;
        var parts = Info.holds.Split(new[] { '|' }, 2);
        var title = parts[0].Trim();
        var text = parts.Length > 1 ? parts[1].Trim() : "";
        if (printer != null)
        {
            yield return WalkTo(printer.Stand, cancel);
            var facing = Quaternion.LookRotation(Vector3.ProjectOnPlane(printer.transform.position - transform.position, Vector3.up));
            for (var time = 0f; !cancel() && time < 0.6f; time += Time.deltaTime)
            {
                StandStill(facing, "Stand");
                yield return null;
            }
            printer.Print();
            while (!cancel() && printer.Printing)
            {
                StandStill(facing, "Stand");
                yield return null;
            }
            reachFor = printer.Sheet;
            reachGoal = 1f;
            yield return new WaitForSeconds(0.7f);
            printer.TakeSheet();
        }
        mug.gameObject.SetActive(false);
        page = OfficePage.Create(title, text);
        reachGoal = 0f;
        yield return HandOver(Pick(PageWords), cancel, 40f, at =>
        {
            bossSelf.TakePage(page, at);
            page = null;
        });
        if (page != null)
        {
            Destroy(page.gameObject);
            page = null;
        }
        floor.Server.Did(Info.id, "page");
        while (!cancel())
        {
            StandStill(transform.rotation, "Stand");
            yield return null;
        }
    }

    void PlacePage()
    {
        if (page != null)
        {
            palms.Palm(true, out var at, out _);
            var tilt = transform.rotation * Quaternion.Euler(offering ? 35f : 62f, 180f, 0f);
            page.SetPositionAndRotation(at + tilt * new Vector3(0f, 0.12f, 0f), tilt);
        }
    }

    // ---- On a screen ----

    // "Look, this is where I am": at their own desk, pointing at the screen.
    IEnumerator ShowWork()
    {
        Func<bool> cancel = () => Wanted() != "show";
        var place = home != null ? home : floor.ReceptionSeat;
        if (seat != place || !IsSeated)
        {
            if (BossDistance() < 5f)
            {
                Say("Come with me, I'll show you.");
            }
            together = true;
            waited = 0f;
            yield return SitDownAt(place, cancel);
            together = false;
        }
        var shown = 0f;
        var waiting = 0f;
        while (!cancel())
        {
            if (seat.Screen != null)
            {
                seat.Screen.Show(Info);
            }
            showing = BossDistance() < 2.7f;
            if (showing)
            {
                shown += Time.deltaTime;
                var atScreen = shown % 5.5f < 3.4f;
                PointAt(atScreen ? ScreenSpot(seat.Gaze, shown) : (Vector3?)null);
                Glance(atScreen ? pointAt : boss.position);
            }
            else
            {
                PointAt(null);
                waiting += Time.deltaTime;
                Glance(boss.position);
            }
            Play("Rest", 0.5f);
            TurnChair();
            if (shown > 16f || waiting > 40f)
            {
                shown = waiting = 0f;
                floor.Server.Did(Info.id, "show");
            }
            yield return null;
        }
        showing = false;
        PointAt(null);
    }

    static Vector3 ScreenSpot(Transform screen, float time) =>
        screen.position + screen.right * (Mathf.PerlinNoise(time * 0.35f, 3f) - 0.5f) * 0.3f + Vector3.up * (Mathf.PerlinNoise(7f, time * 0.35f) - 0.5f) * 0.14f;

    // On the big screen in the meeting room, for a boss who comes along.
    IEnumerator Present()
    {
        yield return GetUp();
        Func<bool> cancel = () => Wanted() != "present" || floor.Meeting;
        var lines = Info.holds.Split('|');
        Say("Let's go to the meeting room.");
        together = true;
        waited = 0f;
        yield return WalkTo(floor.HostSpot.position, cancel);
        together = false;
        for (var time = 0f; !cancel() && time < 45f && BossDistance() > 7.5f; time += Time.deltaTime)
        {
            StandStill(floor.HostSpot.rotation, "Stand");
            yield return null;
        }
        if (!cancel() && BossDistance() <= 7.5f)
        {
            floor.Present(this, lines);
            showing = true;
            for (var i = 1; i < lines.Length && !cancel(); i++)
            {
                var words = lines[i].Trim();
                Say(words);
                for (var time = 0f; !cancel() && time < 2.4f + words.Length * 0.065f; time += Time.deltaTime)
                {
                    var atScreen = time < 1.8f;
                    PointAt(atScreen ? floor.ScreenPoint + Vector3.up * (0.25f - i * 0.16f) : (Vector3?)null);
                    Glance(atScreen ? floor.ScreenPoint : boss.position);
                    var to = boss.position - transform.position;
                    to.y = 0f;
                    Face(Quaternion.LookRotation(to));
                    if (!stepping)
                    {
                        Play("Chat", 0.5f);
                    }
                    yield return null;
                }
            }
            PointAt(null);
            yield return new WaitForSeconds(2f);
        }
        showing = false;
        floor.Present(null, null);
        floor.Server.Did(Info.id, "present");
        while (Wanted() == "present")
        {
            StandStill(floor.HostSpot.rotation, "Stand");
            yield return null;
        }
    }

    void PointAt(Vector3? at)
    {
        pointAt = at ?? pointAt;
        pointGoal = at.HasValue ? 1f : 0f;
    }

    float pointGoal;

    // The arm goes towards the screen, never through it. For OnAnimatorIK.
    void PointPose()
    {
        pointing = Mathf.MoveTowards(pointing, pointGoal, Time.deltaTime * 2.2f);
        if (pointing <= 0f)
        {
            return;
        }
        var from = Shoulder;
        var way = pointAt - from;
        var at = from + way.normalized * Mathf.Min(0.52f, way.magnitude - 0.12f);
        palms.Reach(true, at, Quaternion.LookRotation(way, Vector3.up - transform.right), Mathf.SmoothStep(0f, 1f, pointing));
    }

    // ---- The reception desk ----

    bool HasVisitor()
    {
        if (BossDistance() < 3.4f)
        {
            visitorUntil = Time.time + 3.5f;
        }
        foreach (var other in floor.Workers)
        {
            if (other.OnFeet && Apart(other.transform.position, post.position) < 2f)
            {
                visitorUntil = Time.time + 2f;
            }
        }
        return Time.time < visitorUntil;
    }

    // Sits at the reception desk with whatever she likes to do, and gets up when somebody comes.
    IEnumerator MindReception()
    {
        var place = floor.ReceptionSeat;
        if (place == null || HasVisitor())
        {
            yield return StandAt(post, "Stand", "desk", () => place != null && !HasVisitor());
            yield break;
        }
        if (seat != place || !IsSeated)
        {
            yield return SitDownAt(place, () => Wanted() != "desk" || HasVisitor());
            yield break;
        }
        while (Wanted() == "desk" && !HasVisitor())
        {
            if (Time.time >= fidgetUntil)
            {
                Act(0.5f);
            }
            TurnChair();
            yield return null;
        }
    }
}
