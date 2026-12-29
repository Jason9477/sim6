using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Puts the cards that the server knows of on the desks, and takes them away when their time is over.
public class DeskCards : MonoBehaviour
{
    const int Seconds = 20;

    static readonly Vector3 Place = new Vector3(0.72f, 0.742f, -0.16f);

    OfficeFloor floor;
    readonly Dictionary<string, GreetingCard> cards = new Dictionary<string, GreetingCard>();

    public async void Initialize(OfficeFloor office)
    {
        floor = office;
        while (this != null)
        {
            var now = floor.Connected ? await floor.Server.Cards() : null;
            if (this == null)
            {
                return;
            }
            if (now != null)
            {
                Show(now);
            }
            await Task.Delay(Seconds * 1000);
        }
    }

    void Show(CardInfo[] now)
    {
        foreach (var id in cards.Keys.Where(id => now.All(c => c.id != id)).ToArray())
        {
            Destroy(cards[id].gameObject);
            cards.Remove(id);
        }
        foreach (var info in now)
        {
            var worker = floor.Find(info.id);
            if (!cards.TryGetValue(info.id, out var card))
            {
                if (worker == null || worker.Home == null)
                {
                    continue;
                }
                cards[info.id] = card = GreetingCard.Create(worker.Home.transform, Place);
            }
            card.Write(info.name, info.lines);
        }
    }
}
