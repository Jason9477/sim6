# Ryan report

- BinShot.cs: counts paper balls that come to rest within 0.25 m of an object named "Bin".
- Bins are found once at Start; no static state.
- Watch(PaperBall) subscribes to the ball's Landed event; Check runs on landing.
- Scored(int) fires on every landing: the running streak on a bin, 0 on a miss.
- Connection: BossPaper must call BinShot.Watch(paper) after Instantiate, which is not yet wired (one line in BossPaper.cs).
- Not sure: the ball is not moved into the bin, it stays where it landed within 0.25 m.
- Not sure: a ball that hits a person and then drops to the floor counts as a miss if it lands outside a bin.
- Not sure: Scored fires with 0 on each miss, so listeners that only want hits must ignore zeros.
- Not compiled or tested.
