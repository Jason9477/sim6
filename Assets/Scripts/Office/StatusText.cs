// The words and colours used for an employee's state, on every screen.
public static class StatusText
{
    public static string Words(AgentInfo info)
    {
        if (info.where.Length > 0 && (info.state == "idle" || info.state == "thinking"))
        {
            return info.where == "desk" ? "One-to-one with you" : "Waiting on your sofa";
        }
        switch (info.state)
        {
            case "waiting": return "Needs your approval";
            case "error": return "Something went wrong";
            case "thinking": return "Thinking";
            case "arriving": return "Arriving";
            case "leaving": return "Going home";
            case "home": return "At home";
        }
        switch (info.errand)
        {
            case "coffee": return "Getting a coffee";
            case "visit": return "Off to see a coworker";
            case "talk": return "Chatting with a coworker";
            case "join": return "Having a coffee with you";
            case "meeting": return "In a meeting";
        }
        switch (info.activity)
        {
            case "typing": return "Editing a file";
            case "reading": return "Reading a file";
            case "searching": return "Searching files";
            case "terminal": return "Running a command";
            case "browsing": return "Searching the web";
            case "delegating": return "Asking for help";
            case "ready": return "Available";
            case "chat": return "On the company chat";
            case "treat": return "Making a coworker a coffee";
            case "serve": return "Getting you a coffee";
            case "show": return "Showing you their work";
            case "page": return "Bringing you a page";
            case "present": return "Presenting to you";
            case "visit": return "Off to see a coworker";
            case "talk": return "Chatting with a coworker";
            case "meeting": return "In a meeting";
            case "browse": return info.doing.Length > 0 ? $"Reading about {Short(info.doing, 34)}" : "Browsing the web";
            case "read": return info.doing.Length > 0 ? $"Reading about {Short(info.doing, 34)}" : "Reading";
            case "video": return info.doing.Length > 0 ? $"Watching {Short(info.doing, 36)}" : "Watching a video";
            case "host": return "Running the meeting";
            case "coffee": return "Having a coffee";
            case "join": return "Having a coffee with you";
            case "stretch": return "Stretching";
            case "tidy": return "Tidying the desk";
            case "plants": return "Watering the plants";
            case "window": return "Enjoying the view";
            default: return "Working";
        }
    }

    // A coloured dot and the words, readable on any background.
    public static string Marked(AgentInfo info) => $"<color={Hex(info.state)}>\u25CF</color>  {Words(info)}";

    public static string Hex(string state)
    {
        switch (state)
        {
            case "waiting": return "#F0A83C";
            case "error": return "#EE6A57";
            case "thinking": return "#7FB2E5";
            case "idle":
            case "home":
            case "leaving": return "#9FB0BA";
            default: return "#62C48A";
        }
    }

    public static string Elapsed(AgentInfo info)
    {
        var now = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
        var minutes = (int)(System.Math.Max(0, now - info.startedAt) / 60);
        return minutes < 1 ? "under a minute" : minutes < 60 ? $"{minutes} min" : $"{minutes / 60} h {minutes % 60} min";
    }

    public static string Short(string words, int most)
    {
        words = (words ?? "").Replace('\n', ' ');
        return words.Length <= most ? words : words.Substring(0, most - 1) + "\u2026";
    }

    public static string Updated(AgentInfo info)
    {
        if (info.updatedAt <= 0) return "No update yet";
        var seconds = System.Math.Max(0, System.DateTimeOffset.UtcNow.ToUnixTimeSeconds() - info.updatedAt);
        return seconds < 60 ? "Updated just now" : seconds < 3600
            ? $"Updated {(int)(seconds / 60)} min ago" : $"Updated {(int)(seconds / 3600)} h ago";
    }
}
