public class Quest
{
    public string Name { get; set; }
    public QuestStatus Status { get; set; }
    public int Reward { get; set; }
    public Quest(string name, QuestStatus status, int reward)
    {
        Name = name;
        Status = status;
        Reward = reward;
    }
}
public enum QuestStatus
{
    Active,
    Completed,
    Locked
}