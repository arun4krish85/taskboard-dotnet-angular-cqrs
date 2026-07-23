using MediatR;
using TaskBoard.Api.Logic.Models;

namespace TaskBoard.Api.Logic.Requests.Tasks
{
    public record AddCommentCommand(Guid TaskItemId,string Content) : IRequest<CommentDto>;
}
