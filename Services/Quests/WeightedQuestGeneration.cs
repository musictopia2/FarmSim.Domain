namespace FarmSim.Domain.Services.Quests;

public sealed record WeightedQuestGeneration(
    IQuestGenerationService Generator,
    ICategoryWeightProvider CategoryWeightProvider);
