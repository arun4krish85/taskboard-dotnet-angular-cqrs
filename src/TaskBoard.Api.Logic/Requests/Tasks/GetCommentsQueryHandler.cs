using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using TaskBoard.Api.Logic.Models;
using TaskBoard.Infrastructure.Repositories;

namespace TaskBoard.Api.Logic.Requests.Tasks
{
    public class GetCommentsQueryHandler : IRequestHandler<GetCommentsQuery, IEnumerable<CommentDto>>
    {
        private readonly ITaskCommentRepository _taskCommentRepository;
        private readonly IMapper _mapper;

        public GetCommentsQueryHandler(ITaskCommentRepository taskCommentRepository,
        IMapper mapper)
        {
            _taskCommentRepository = taskCommentRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<CommentDto>> Handle(GetCommentsQuery request, CancellationToken cancellationToken)
        {
            var taskComments = await _taskCommentRepository.GetByTaskIdAsync(request.TaskId);
            return _mapper.Map<IEnumerable<CommentDto>>(taskComments);
        }
    }
}
