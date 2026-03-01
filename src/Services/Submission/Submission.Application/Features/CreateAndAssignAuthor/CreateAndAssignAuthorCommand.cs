using Blocks.FluentValidation;
using static System.Net.Mime.MediaTypeNames;

namespace Submission.Application.Features.CreateAndAssignAuthor;

public record CreateAndAssignAuthorCommand(int? UserId, string? FirstName, string? LastName, string? Email, string? Title, string? Affiliation, bool IsCorrespondingAuthor, HashSet<ContributionArea> ContributionAreas)
    : ArticleCommand
{
    public override ArticleActionType ActionType => ArticleActionType.AssignAuthor;
}

public class CreateAndAssignAuthorCommandValidator : ArticleCommandValidator<CreateAndAssignAuthorCommand>
{
    public CreateAndAssignAuthorCommandValidator()
    {
        // If were creating a new person, validate the person details.
        // If we're assigning an existing person, we only need to validate the contribution areas.
        When(c => c.UserId == null, () =>
        {
            RuleFor(x => x.Email)
                .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.Email))
                .MaximumLengthWithMessage(MaxLength.C64, nameof(CreateAndAssignAuthorCommand.Email))
                .EmailAddress();

            RuleFor(x => x.FirstName)
                .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.FirstName))
                .MaximumLengthWithMessage(MaxLength.C64, nameof(CreateAndAssignAuthorCommand.FirstName));

            RuleFor(x => x.LastName)
                .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.LastName))
                .MaximumLengthWithMessage(MaxLength.C256, nameof(CreateAndAssignAuthorCommand.LastName));

            RuleFor(x => x.Affiliation)
                .NotEmptyWithMessage(nameof(CreateAndAssignAuthorCommand.Affiliation))
                .MaximumLengthWithMessage(MaxLength.C512, nameof(CreateAndAssignAuthorCommand.Affiliation));

        });

        RuleFor(x => x.ContributionAreas)
            .NotEmptyWithMessage("The author must contribute to at least one mandatory area.");
    }
}