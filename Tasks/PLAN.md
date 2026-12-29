# Plan: make the office feel alive and close

Written by Mia, 29 December 2026. Best first. Nothing here is built or run yet; each item is a proposal.

## 1. Who is with whom

What the boss sees: in the Chats list on the phone, each person's row says who they spent the last hour with ("With Jay, Tina at the snack room"). The Office Life page gets a short "Pairs today" section.

Starts from: `Office/OfficeSocial.cs` already pairs free workers who stand close and sends them to `Nearby`. It keeps the pair in `nextAvailable`. Record the pair for the day and pass it to `Boss/PhonePanel.cs` (`WriteList`, `Look`).

Work: small. A few lines in the server result and a label in PhonePanel. Changes two existing files, so keep the edit tight.

Who: Kai.

## 2. Show-and-tell on the phone

What the boss sees: two people standing close turn towards each other, one holds out a phone, the other leans in and laughs. Then both go back to work.

Starts from: `Agents/PocketPhone.cs`, `Pose`. It already puts the phone in the hand and looks at it. Add a second, short case: when a free worker has a neighbour within reach, the phone is shown to that neighbour instead of the worker's own eyes.

Work: medium. Needs the pairing from item 1 and `Agents/BodyLanguage.cs` for the lean.

Who: Ryan, because the phone photos are already his.

## 3. Rain at the glass

What the boss sees: when it rains, two or three free people walk to the outer glass and stand together looking out. A few of them talk for a moment, then drift back.

Starts from: `City/Weather.cs` (the `Clouds` and rain amount) and `Office/WindowRain.cs`. Use `Office/OfficeSocial.cs` to choose who walks there. The walk goes to the window spots, which must be placed by hand inside the floor plan (outer walls are glass, z 12 to 21 in Studio A and B).

Work: medium. Needs no new assets, only spots and a trigger from the weather.

Who: Jack. Umbrellas are already his, and rain is the same mood.

## 4. The snack round

What the boss sees: the boss puts a box of biscuits on the snack-room counter (the boss may already have that: check `Office/Snack.cs`). People come over one at a time, take one, stop, and talk. The box gets lighter over the day.

Starts from: `Office/Snack.cs` and `Office/Fridge.cs`. The counter already exists. Count the biscuits and let each worker take one when they pass with nothing to do.

Work: medium. Simple state (a count), plus the walk to the counter, which exists for coffee.

Who: Jay. The snack room is near the notice board Jay is already placing.

## 5. A card for a colleague

What the boss sees: once a week, one worker has a card on their desk. Others walk over, write one line with the pen, and walk back. The boss can write one too, from the phone or the desk.

Starts from: `Office/Handwriting.cs` (writing by hand already exists) and `Office/Seat.cs` for the desk. The week and the name come from `Office/OfficeTime.cs`. Keep the card as one flat piece built with `Piece.cs` and `Shapes.cs`, with white card and light oak.

Work: large. A new state for the card, the walk, and the text. Do it after 1 to 4, because the pairs help choose who writes.

Who: Tina.

## Order of work

1. Pairs (Kai), so that 2 and 4 can use it.
2. Snack round (Jay) and rain at the glass (Jack), in parallel. Both are small and do not share files.
3. Show-and-tell (Ryan), after pairs.
4. Card for a colleague (Tina), last.
