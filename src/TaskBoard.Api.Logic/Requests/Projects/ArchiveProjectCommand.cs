using MediatR;
using TaskBoard.Api.Logic.Models;

namespace TaskBoard.Api.Logic.Requests.Projects;

public class ArchiveProjectCommand : IRequest<bool>
{
    public Guid ProjectId { get; init; }
}
