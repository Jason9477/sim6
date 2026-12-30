# PLAN3: people with a life of their own

Five small things. Each starts from something that already exists, so nothing new is needed underneath.

1. Plant at nine
What the boss sees: every morning one person walks to the plant by the snack room window, waters it, and says a few words to it. The next day someone else does it.
Starts from: Worker.Say(string words), which already makes a worker speak above their head. A break spot in Spot.cs can be the place.
Build: Mia.

2. Coffee for a friend
What the boss sees: two people who sat together in the last hour, one of them walks to the coffee machine and makes a second cup for the other.
Starts from: CoffeeMachine.Brew(), which makes one cup. CompanyKept.Note(Worker one, Worker other) already records who talked with whom, so the favour follows from it.
Build: Mia.

3. The chair kept warm
What the boss sees: a late arrival at a meeting finds a chair that a friend has kept for them, and the friend moves a bag off it when they arrive.
Starts from: Seat.Take(Worker worker) and Seat.Free(), which give and release a chair.
Build: Ryan, with the morning meeting.

4. Yoghurt that is not yours
What the boss sees: a running joke on the fridge. A note on one snack says "not yours", and each day the note is different, written by someone who has taken it.
Starts from: Snack.Finish(), which removes a snack once it is eaten, and Snack.Show(), which changes how it looks.
Build: Mia.

5. Printed favour
What the boss sees: someone prints a page for a friend, a joke or a recipe, and leaves it face down in the printer tray with a name on it. The friend finds it and smiles at their screen.
Starts from: Printer.Print(), which makes a sheet slide out, and OfficePage, the printed sheet with words on it.
Build: Mia.
