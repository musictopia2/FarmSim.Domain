namespace FarmSim.Domain.Services.Quests;
public sealed class SimpleQuestGenerationService : ISimpleQuestGenerationService
{
    public QuestInstanceModel CreateQuest(int currentLevel,
        BasicList<QuestRewardRowModel> rewards,
        BasicList<CompiledQuestItemRowModel> allItems)
    {
        BasicList<CompiledQuestItemRowModel> candidates = [];
        var itemsByName = allItems
            .Where(item => item.PlayerLevel == currentLevel)
            .GroupBy(item => item.ItemName, StringComparer.Ordinal);

        foreach (var rows in itemsByName)
        {
            var item = rows.First();
            if (rows.Any(row => !row.Ranges.SequenceEqual(item.Ranges)))
            {
                throw new InvalidOperationException(
                    $"Conflicting quantity lists for '{item.ItemName}' at level {currentLevel}.");
            }
            candidates.Add(item);
        }
        if (candidates.Count == 0)
        {
            throw new InvalidOperationException($"No order items found for level {currentLevel}.");
        }
        var reward = rewards.SingleOrDefault(row =>
            currentLevel >= row.MinLevel &&
            (row.MaxLevel == null || currentLevel <= row.MaxLevel))
            ?? throw new InvalidOperationException($"No reward rule found for level {currentLevel}.");
        var chosen = candidates.GetRandomItem();
        return new QuestInstanceModel
        {
            ItemName = chosen.ItemName,
            LevelRequired = currentLevel,
            Rewards = reward.Rewards,
            Required = chosen.Ranges.GetRandomItem(),
        };
    }
}