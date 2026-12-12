using System;
using System.Collections.Generic;
using System.Text;

namespace FarmSim.Domain.Services.Quests;

public interface ISimpleQuestGenerationService
{
    QuestInstanceModel CreateQuest(int currentLevel,
        BasicList<QuestRewardRowModel> rewards,
        BasicList<CompiledQuestItemRowModel> allItems);
}
