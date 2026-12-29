using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Makes a coffee for a coworker, carries it over and puts it on their desk.
public partial class Worker
{
    const float CoffeeStays = 420f;
    static readonly Vector3 DeskMug = new Vector3(0.6f, 0.745f, -0.2f);       // from the middle of the desk; the other side is mirrored

    GameObject gift;        // the mug that somebody put on this one's desk

    IEnumerator Treat()
    {
        Func<bool> cancel = () => Wanted() != "treat";
        yield return GetUp();
        var other = floor.Find(Info.partner);
        if (other == null || other.home == null)
        {
            floor.Server.Did(Info.id, "treat");
            yield break;
        }
        if (!mug.gameObject.activeSelf)
        {
            yield return MakeCoffee(floor.FindSpot("coffee", transform.position), cancel);
        }
        if (cancel())
        {
            yield break;
        }
        var stand = other.BesideDesk(this, out var side);
        yield return WalkTo(stand, cancel);
        var place = other.home.transform.TransformPoint(new Vector3(side * DeskMug.x, DeskMug.y, DeskMug.z));
        var towards = Quaternion.LookRotation(Vector3.ProjectOnPlane(place - transform.position, Vector3.up));
        for (var time = 0f; !cancel() && time < 0.5f; time += Time.deltaTime)
        {
            StandStill(towards, "Stand");
            yield return null;
        }
        if (cancel())
        {
            yield break;
        }
        Glance(other.HeadPosition, 2.5f);
        other.Glance(HeadPosition, 2.5f);
        reachFor = place;
        reachGoal = 1f;
        yield return new WaitForSeconds(0.9f);
        mug.gameObject.SetActive(false);
        other.Receive(mug.gameObject, place);
        reachGoal = 0f;
        yield return new WaitForSeconds(0.5f);
        floor.Server.Did(Info.id, "treat");
        for (var time = 0f; !cancel() && time < 6f; time += Time.deltaTime)     // until the server knows
        {
            StandStill(towards, "Stand");
            yield return null;
        }
    }

    void Receive(GameObject cup, Vector3 place)
    {
        if (gift != null)
        {
            Destroy(gift);
        }
        gift = Instantiate(cup, place, Quaternion.Euler(0f, 42f, 0f), home.transform);
        gift.SetActive(true);
        Destroy(gift, CoffeeStays);
    }

    // The free side of this one's desk that is nearest to a visitor.
    Vector3 BesideDesk(Worker visitor, out float side)
    {
        var best = home.ApproachPosition;
        var nearest = float.MaxValue;
        side = 1f;
        foreach (var way in new[] { -1f, 1f })
        {
            var spot = home.transform.TransformPoint(new Vector3(way * 0.98f, 0f, -0.95f));
            var far = (spot - visitor.transform.position).sqrMagnitude;
            if (far < nearest && NavMesh.SamplePosition(spot, out var hit, 0.35f, NavMesh.AllAreas) && floor.IsFree(hit.position, visitor))
            {
                nearest = far;
                best = hit.position;
                side = way;
            }
        }
        return best;
    }
}
