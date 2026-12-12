namespace FarmSim.Domain.Services.Quests;
public class QuestServicesContext
{
    public required IQuestProfile QuestProfile { get; init; }
    public required IOrderBoardSizeProvider OrderBoardSizeProvider { get; init; }
    public required QuestGenerationMode GenerationMode { get; init; }
    public required ICompiledQuestBalanceProvider CompiledQuestBalanceProvider { get; init; }
    public required IQuestRewardProvider QuestRewardProvider { get; init; }
}