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
                                  // window, visit, talk, meeting
    public string where = "";     // in the boss's office: "office" waiting on the sofa, "desk" in front of the boss
    public string partner = "";   // visit and talk: id of the coworker
    public string seat = "";      // A1 to B6, or "front" for the secretary
    public string tool = "";
    public string detail = "";
    public int toolCount;
    public double startedAt;
    public double updatedAt;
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
}

[Serializable]
public class AgentMessage
{
    public string type = "";      // snapshot, update, leave, chat, message, meeting, translated
    public string @event = "";
    public string to = "";        // chat: id of whoever is spoken to, or "boss"
    public string say = "";       // chat and message: the words
    public string room = "";      // message: where it was written in the company chat
    public string sender = "";    // message: name of whoever wrote it
    public AgentInfo[] agents = Array.Empty<AgentInfo>();
}
