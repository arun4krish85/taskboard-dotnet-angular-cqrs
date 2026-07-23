using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using TaskBoard.Api.Logic.Models;
using TaskBoard.Domain.Entities;
using TaskBoard.Domain.Events;
using TaskBoard.Infrastructure;
using TaskBoard.Infrastructure.Auth;
using TaskBoard.Infrastructure.Events;
using TaskBoard.Infrastructure.Repositories;

namespace TaskBoard.Api.Logic.Requests.Tasks
{
    public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand,CommentDto>
    {
        private readonly ITaskCommentRepository _commentRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public AddCommentCommandHandler(ITaskCommentRepository commentRepository,
        IHttpContextAccessor httpContextAccessor,IUserRepository userRepository,
        IMapper mapper)
        {
            _commentRepository = commentRepository;
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<CommentDto> Handle(AddCommentCommand request, CancellationToken cancellationToken)
        {
            var userIdStr = _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value
                         ?? _httpContextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;


            //var userName = _httpContextAccessor.HttpContext?.User
            //    .FindFirst("name")?.Value ?? "Unknown";

            if (!Guid.TryParse(userIdStr, out var userId))
                throw new UnauthorizedAccessException("User not authenticated.");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user is null)
                throw new UnauthorizedAccessException("User not found.");

            var userName = $"{user.FirstName} {user.LastName}";

            var task = new TaskComment
            {
                Id = Guid.NewGuid(),
                TaskItemId = request.TaskItemId,
                UserId = userId,
                Content = request.Content,
                DateCreated = DateTime.UtcNow,
                CommenterName = userName
            };                        

            // Wrap in a single transaction      
            await _commentRepository.InsertAsync(task);                  
            return _mapper.Map<CommentDto>(task);
        }

    }
}
