public interface IFilter<T>
{
    bool Filter(T item);
}

public class ActiveQuestFilter : IFilter<Quest>
{
    public bool Filter(Quest quest)
    {
        return quest.Status == QuestStatus.Active;
    }
}

public class RewardFilter : IFilter<Quest>
{
    public bool Filter(Quest quest)
    {
        return quest.Reward >= 200;
    }
}

