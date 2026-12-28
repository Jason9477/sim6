// The boss's own computer: everyone's work, the company chat, and managing the office.
public class OfficeComputer : Usable
{
    // Chats with something new, for the boss to see before sitting down.
    public int Unread { get; set; }

    public override string Detail => Unread > 0 ? $"New messages in {Unread} chat{(Unread == 1 ? "" : "s")}" : "People and Company Chat";

    public override string Prompt(BossController boss) => "Use";

    public override void Use(BossController boss) => boss.OpenComputer(true);
}
