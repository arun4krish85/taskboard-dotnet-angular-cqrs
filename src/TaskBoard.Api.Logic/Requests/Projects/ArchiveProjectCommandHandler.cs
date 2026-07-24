using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using TaskBoard.Api.Logic.Models;
using TaskBoard.Domain.Entities;
using TaskBoard.Infrastructure.Repositories;

namespace TaskBoard.Api.Logic.Requests.Projects;

public class ArchiveProjectCommandHandler : IRequestHandler<ArchiveProjectCommand, bool>
{
    private readonly IProjectRepository _projectRepository;
   
    public ArchiveProjectCommandHandler( IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;        
    }

    public async Task<bool> Handle(ArchiveProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.ProjectId);
        if(project == null) return false;

        await _projectRepository.SetArchivedStatusAsync(request.ProjectId, isArchived: true);
        return true;
    }
}
