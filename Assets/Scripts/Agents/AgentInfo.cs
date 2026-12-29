using System;

// One subagent, exactly as agent-office/server.py describes it.
[Serializable]
public class AgentInfo
{
    public string id = "";
    public string session = "";
    public string role = "";
    public string task = "";
    public string name = "";      // the employee's name, such as Emma
    public string look = "";      // female or male
    public string say = "";       // what they are saying right now
    public string state = "";     // arriving, working, thinking, error, waiting, idle, leaving
    public string activity = "";  // typing, reading, searching, terminal, browsing, delegating, other;
                                  // while idle: ready, chat, browse, coffee, serve, stretch, tidy, plants,
                                  // window, visit, talk, meeting, join, host, video, read
    public string where = "";     // in the boss's office: "office" waiting on the sofa, "desk" in front of the boss
    public string partner = "";   // visit and talk: id of the coworker
    public string seat = "";      // A1 to B6, or "front" for the secretary
    public string tool = "";
    public string detail = "";
    public string errand = "";    // what the body does while the work goes on, in the words of activity
    public string doing = "";     // while idle: what exactly, such as the video they watch
    public string holds = "";     // page: a title | the text. present: a title | what they say | more
    public string thought = "";   // what they think and do not say
    public string mood = "";      // happy, annoyed, scared and so on
    public string gesture = "";   // goes with what they say
    public bool talking;          // in a conversation, or looking for words
    public int toolCount;
    public double startedAt;
    public double updatedAt;
}

// Somebody who works here, at the office or at home, for the boss's computer.
[Serializable]
public class PersonInfo : AgentInfo
{
    public string want = "";      // what they would like to do today
    public string team = "";
    public string subject = "";
    public string nature = "";       // their character, in a few words
    public int trust;             // in the boss, 0 to 100
    public string[] friends = Array.Empty<string>();
    public string todo = "";
    public string[] lately = Array.Empty<string>();
}

// One line of the conversation between the boss and an employee.
[Serializable]
public class TalkLine
{
    public string who = "";       // boss or me
    public string text = "";
}

// A private conversation or a group in the company chat, as the boss sees it.
[Serializable]
public class ChatRoom
{
    public string id = "";
    public string kind = "";      // group or direct
    public string name = "";
    public string person = "";    // direct: id of the employee
    public string[] members = Array.Empty<string>();
    public ChatLine[] messages = Array.Empty<ChatLine>();
}

[Serializable]
public class ChatLine
{
    public string who = "";       // boss, or an employee's id
    public string name = "";
    public string text = "";
    public double at;
    public string when = "";      // on the office's own clock
    public int read;              // how many have read what the boss wrote
}

// Real figures of a team, drawn by ChartView.
[Serializable]
public class ChartInfo
{
    public string id = "";
    public string team = "";                            // tw, us or game
    public string[] who = Array.Empty<string>();        // the people it belongs to
    public string title = "";
    public string kind = "";                            // line or bar
    public string unit = "";
    public string note = "";                            // where the figures come from
    public string say = "";
    public ChartPoint[] points = Array.Empty<ChartPoint>();
}

[Serializable]
public class ChartPoint
{
    public string label = "";
    public float value;
}

[Serializable]
public class ChartInfos
{
    public ChartInfo[] charts;
}

// Something that goes on between people besides work.
[Serializable]
public class LifeLine
{
    public string day = "";       // such as: Tuesday, 14:20
    public string who = "";
    public string text = "";
}

[Serializable]
public class CardInfo
{
    public string id = "";
    public string name = "";
    public string[] lines = Array.Empty<string>();     // such as "Mia: Rest up, we need you."
}

[Serializable]
public class CardInfos
{
    public CardInfo[] cards = Array.Empty<CardInfo>();
}

[Serializable]
public class AgentMessage
{
    public string type = "";      // snapshot, update, leave, chat, message, meeting, translated, clock, notice
    public string @event = "";
    public string to = "";        // chat: id of whoever is spoken to, or "boss"
    public string say = "";       // chat, message and notice: the words
    public string room = "";      // message: where it was written in the company chat
    public string sender = "";    // message: name of whoever wrote it
    public double minutes;        // clock: since the first Monday began
    public float rain;            // clock: how hard it rains outside, 0 to 1
    public float rate;            // clock: how many times faster than a real one
    public AgentInfo[] agents = Array.Empty<AgentInfo>();
}
