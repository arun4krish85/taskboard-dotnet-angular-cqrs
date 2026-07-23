using MediatR;
using TaskBoard.Api.Logic.Models;

namespace TaskBoard.Api.Logic.Requests.Tasks
{
    public class GetCommentsQuery : IRequest<IEnumerable<CommentDto>>
    {
        public Guid TaskId { get; init; }
    }
}
