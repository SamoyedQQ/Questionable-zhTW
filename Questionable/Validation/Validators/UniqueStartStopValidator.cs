using System.Collections.Generic;
using System.Linq;
using Questionable.Model;
using Questionable.Model.Questing;

namespace Questionable.Validation.Validators;

internal sealed class UniqueStartStopValidator : IQuestValidator
{
    public IEnumerable<ValidationIssue> Validate(Quest quest)
    {
        if (quest.Id is SatisfactionSupplyNpcId or AlliedSocietyDailyId)
            yield break;

        var questAccepts =
            FindQuestStepsWithInteractionType(quest, [EInteractionType.AcceptQuest])
                .Where(x => x.Step.PickUpQuestId == null)
                .ToList();
        foreach (var accept in questAccepts)
        {
            if (accept.Sequence.Sequence != 0 || accept.StepId != quest.FindSequence(0)!.Steps.Count - 1)
            {
                yield return new ValidationIssue
                {
                    ElementId = quest.Id,
                    Sequence = accept.Sequence.Sequence,
                    Step = accept.StepId,
                    Type = EIssueType.UnexpectedAcceptQuestStep,
                    Severity = EIssueSeverity.Error,
                    Description = "不該出現的接受任務步驟",
                };
            }
        }

        if (quest.FindSequence(0) != null && questAccepts.Count == 0)
        {
            yield return new ValidationIssue
            {
                ElementId = quest.Id,
                Sequence = 0,
                Step = null,
                Type = EIssueType.MissingQuestAccept,
                Severity = EIssueSeverity.Error,
                Description = "沒有接受任務的步驟",
            };
        }

        var questCompletes =
            FindQuestStepsWithInteractionType(quest, [EInteractionType.CompleteQuest])
                .Where(x => x.Step.TurnInQuestId == null)
                .ToList();
        foreach (var complete in questCompletes)
        {
            if (complete.Sequence.Sequence != 255 || complete.StepId != quest.FindSequence(255)!.Steps.Count - 1)
            {
                yield return new ValidationIssue
                {
                    ElementId = quest.Id,
                    Sequence = complete.Sequence.Sequence,
                    Step = complete.StepId,
                    Type = EIssueType.UnexpectedCompleteQuestStep,
                    Severity = EIssueSeverity.Error,
                    Description = "不該出現的完成任務步驟",
                };
            }
        }

        if (quest.FindSequence(255) != null && questCompletes.Count == 0)
        {
            yield return new ValidationIssue
            {
                ElementId = quest.Id,
                Sequence = 255,
                Step = null,
                Type = EIssueType.MissingQuestComplete,
                Severity = EIssueSeverity.Error,
                Description = "沒有完成任務的步驟",
            };
        }
    }

    private static IEnumerable<(QuestSequence Sequence, int StepId, QuestStep Step)> FindQuestStepsWithInteractionType(
        Quest quest, List<EInteractionType> interactionType)
        => quest.AllSteps().Where(x => interactionType.Contains(x.Step.InteractionType));
}
