# Plan 2: showing the Taiwan and US stock research

Written by Mia, 29 December 2026. Facts and research only, no advice on buying or selling. Nothing here is built or run yet; each item is a proposal.

## 1. A screen in Studio A that shows today's briefs

What the boss sees: the big screen in Studio A cycles through the day's briefs, one page each: Taiwan first (Chloe, Sophie, Ken), then US (Emma, Claire, Amy). Each page has the team's name, the date, and three short lines. A worker standing in front of it reads it aloud to a colleague.

Starts from: `Office/MeetingScreen.cs` (it already changes pages) and `Office/ScreenPictures.cs` (pages from pictures). The date comes from `Office/OfficeTime.cs`. The text is written by hand by each team, so the screen only shows what they printed.

Work: medium. Two new pages per day, one per market, and a timer that turns them. Changes no shared file if the pages are new.

Who: Jay, who already works with the screens in the meeting room.

## 2. Notes on the notice board

What the boss sees: the notice board by the snack room gets a new strip, "Markets today", with one line from each team: "Taiwan: ...", "US: ...". Old lines are taken down at the end of the day, so the board always shows today.

Starts from: `Office/NoticeBoard.cs`, which already writes short lines on paper notes for the "office news" section. The source lines come from the same brief pages as item 1, so the two always match.

Work: small. A few more lines in NoticeBoard and one list of today's lines.

Who: Tina, because the notice board is where her cards also go.

## 3. Five-minute morning meeting

What the boss sees: at half past nine, the group chat says "start meeting" and the three teams walk to the meeting room. Each team gives its brief in turn: one slide, one minute, then questions from the boss. The meeting ends with "散會", as the other meetings do.

Starts from: the existing meeting flow: the group chat command "start meeting", the slides, and the report order in `Boss/PhonePanel.cs`. The three briefs become three slides on the meeting screen.

Work: medium. New slide content and a time limit per team. It reuses the meeting code and needs no new state.

Who: Ryan, who handles the group chat and the phone.

## Order of work

1. Notice board strip (Tina) and screen pages (Jay), in parallel, both fed by the same brief text.
2. Morning meeting (Ryan), after the brief text is fixed in item 1.

## Not sure

Whether the Studio A screen is a `MeetingScreen` or a separate screen: I did not find a Studio A screen by name in the scripts, so item 1 may need a new script. The brief text format is not yet agreed between the three teams.
