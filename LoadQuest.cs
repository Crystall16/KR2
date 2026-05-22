public class LoadQuest
{
    public static async Task<List<Quest>> LoadQuestsAsync(string filePath)
    {
        var lines = await File.ReadAllLinesAsync(filePath);
        var quests = new List<Quest>();

        foreach (var line in lines)
        {
            var parts = line.Split(';');

            string name = parts[0].Trim();
            QuestStatus status = Enum.TryParse(parts[1].Trim(), out QuestStatus res) ? res : QuestStatus.Locked;
            int reward = int.TryParse(parts[2].Trim(), out int val) ? val : 0;

            quests.Add(new Quest(name, status, reward));
            Console.WriteLine("Загружен квест: " + name + "; " + status + "; " + reward);
        }
        return quests;
    }
}