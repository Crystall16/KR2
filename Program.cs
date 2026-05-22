using static System.Console;
class KR2
{
    static async Task Main()
    {
        Clear();

        var storage = new GenericStorage<Quest>();

        var quests = await LoadQuest.LoadQuestsAsync("quests.txt");
        WriteLine();
        
        foreach (var quest in quests)
            storage.Add(quest);

        var activeFilter = new ActiveQuestFilter();
        WriteLine("Активные квесты:");
        foreach (var q in LazyFilter(storage.Items, activeFilter))
            WriteLine(q.Name + ';' + q.Status + ';' + q.Reward);

        var rewardFilter = new RewardFilter();
        WriteLine("\nКвесты с наградой >= 200:");
        foreach (var q in LazyFilter(storage.Items, rewardFilter))
            WriteLine(q.Name + ';' + q.Status + ';' + q.Reward);
    }
    public static IEnumerable<T> LazyFilter<T>(IEnumerable<T> source, IFilter<T> filter)
    {
        foreach (var item in source)
            if (filter.Filter(item))
                yield return item;
    }
}