using FluentValidation;

namespace TaskBoard.Api.Logic.Requests.Tasks
{
    public class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
    {
        public AddCommentCommandValidator()
        {
            RuleFor(x => x.TaskItemId)
                .NotEmpty().WithMessage("TaskItemId is required.");
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Comment cannot be empty.")
                .MaximumLength(4000).WithMessage("Comment cannot exceed 4000 characters.");
        }

    }
}
