using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Plugin.Services;
using ECommons.MathHelpers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Questionable.Controller.Steps.Interactions;
using Questionable.Controller.Steps.Shared;
using Questionable.Data;
using Questionable.Model;
using Questionable.Model.Questing;

namespace Questionable.Controller.Steps;

internal sealed class TaskCreator
{
    private readonly IServiceProvider _serviceProvider;
    private readonly TerritoryData _territoryData;
    private readonly IClientState _clientState;
    private readonly IChatGui _chatGui;
    private readonly ILogger<TaskCreator> _logger;

    public TaskCreator(
        IServiceProvider serviceProvider,
        TerritoryData territoryData,
        IClientState clientState,
        IChatGui chatGui,
        ILogger<TaskCreator> logger)
    {
        _serviceProvider = serviceProvider;
        _territoryData = territoryData;
        _clientState = clientState;
        _chatGui = chatGui;
        _logger = logger;
    }

    public IReadOnlyList<ITask> CreateTasks(Quest quest, byte sequenceNumber, QuestSequence? sequence, QuestStep? step)
    {
        List<ITask> newTasks;
        # if !DEBUG
        if (quest.Root.Disabled && sequenceNumber.InRange(1,2))
        {
            var reason = (quest.Root.Comment ?? "<no reason specified>").Split('\n', 2)[0];
            _chatGui.PrintError($"任務「{quest.Info.Name}」被標記為停用，原因：{reason}",
                CommandHandler.MessageTag, CommandHandler.TagColor);
            _chatGui.PrintError("建議這個任務手動完成，因為內建的路徑不一定跑得順。",
                CommandHandler.MessageTag, CommandHandler.TagColor);
            _chatGui.PrintError("感謝耐心等候，我們會在後續更新中把這個任務納入 QST 的支援範圍。",
                CommandHandler.MessageTag, CommandHandler.TagColor);
        }
        # endif
        if (sequence == null)
        {
            if (!quest.Root.Disabled)
            {
                _chatGui.PrintError(
                    $"Path for quest '{quest.Info.Name}' ({quest.Id}) does not contain sequence {sequenceNumber}, please report this: https://github.com/PunishXIV/Questionable/discussions/20",
                    CommandHandler.MessageTag, CommandHandler.TagColor);
            }
            newTasks = [new WaitAtEnd.WaitNextStepOrSequence()];
        }
        else if (step == null)
        {
            newTasks = [new WaitAtEnd.WaitNextStepOrSequence()];
        }
        else
        {
            using var scope = _serviceProvider.CreateScope();
            newTasks = scope.ServiceProvider.GetRequiredService<IEnumerable<ITaskFactory>>()
                .SelectMany(x =>
                {
                    List<ITask> tasks = x.CreateAllTasks(quest, sequence, step).ToList();

                    if (tasks.Count > 0 && _logger.IsEnabled(LogLevel.Trace))
                    {
                        string factoryName = x.GetType().FullName ?? x.GetType().Name;
                        if (factoryName.Contains('.', StringComparison.Ordinal))
                            factoryName = factoryName[(factoryName.LastIndexOf('.') + 1)..];

                        _logger.LogTrace("Factory {FactoryName} created Task {TaskNames}",
                            factoryName, string.Join(", ", tasks.Select(y => y.ToString())));
                    }

                    return tasks;
                })
                .ToList();

            var singlePlayerDutyTask = newTasks
                .Where(y => y is SinglePlayerDuty.StartSinglePlayerDuty)
                .Cast<SinglePlayerDuty.StartSinglePlayerDuty>()
                .FirstOrDefault();
            if (singlePlayerDutyTask != null &&
                _territoryData.TryGetContentFinderCondition(singlePlayerDutyTask.ContentFinderConditionId,
                    out var cfcData))
            {
                // if we have a single player duty in queue, we check if we're in the matching territory
                // if yes, skip all steps before (e.g. teleporting, waiting for navmesh, moving, interacting)
                if (_clientState.TerritoryType == cfcData.TerritoryId)
                {
                    int index = newTasks.IndexOf(singlePlayerDutyTask);
                    _logger.LogWarning(
                        "Skipping {SkippedTaskCount} out of {TotalCount} tasks, questionable was started while in single player duty",
                        index + 1, newTasks.Count);

                    newTasks.RemoveRange(0, index + 1);
                    _logger.LogInformation("Next actual task: {NextTask}, total tasks left: {RemainingTaskCount}",
                        newTasks.FirstOrDefault(),
                        newTasks.Count);
                }
            }
        }

        if (newTasks.Count == 0)
            _logger.LogInformation("Nothing to execute for step?");
        else
        {
            _logger.LogInformation("Tasks for {QuestId}, {Sequence}, {Step}: {Tasks}",
                quest.Id, sequenceNumber, step != null ? sequence?.Steps.IndexOf(step) : null,
                string.Join(", ", newTasks.Select(x => x.ToString())));
        }

        return newTasks;
    }
}
