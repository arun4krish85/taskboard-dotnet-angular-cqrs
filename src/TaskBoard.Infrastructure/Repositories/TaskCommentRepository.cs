using Dapper;
using Microsoft.Data.SqlClient;
using TaskBoard.Domain.Entities;

namespace TaskBoard.Infrastructure.Repositories;


public interface ITaskCommentRepository
{
    Task<Guid> InsertAsync(TaskComment comment);
    Task<IEnumerable<TaskComment>> GetByTaskIdAsync(Guid taskItemId);
}

public class TaskCommentRepository : SqlRepositoryBase, ITaskCommentRepository
{
     public TaskCommentRepository(string connectionString) : base(connectionString) { }
    public async Task<Guid> InsertAsync(TaskComment comment)
    {
        const string sql = @"
            INSERT INTO dbo.TaskComments (Id, TaskItemId, UserId, Content, DateCreated)
            VALUES (@Id, @TaskItemId, @UserId, @Content, @DateCreated);
            SELECT @Id;";

        using var conn = CreateConnection();
        return await conn.ExecuteScalarAsync<Guid>(sql, new
        {
            Id = comment.Id == Guid.Empty ? Guid.NewGuid() : comment.Id,
            comment.TaskItemId,
            comment.UserId,
            comment.Content,
            DateCreated = DateTime.UtcNow
        });
    }

    public async Task<IEnumerable<TaskComment>> GetByTaskIdAsync(Guid taskItemId)
    {
        const string sql = @"
            SELECT c.Id, c.TaskItemId, c.UserId, c.Content, c.DateCreated,
                   CONCAT(u.FirstName, ' ', u.LastName) AS CommenterName
            FROM dbo.TaskComments c
            INNER JOIN dbo.Users u ON u.Id = c.UserId
            WHERE c.TaskItemId = @TaskItemId
            ORDER BY c.DateCreated DESC";
        using var conn = CreateConnection();
        return await conn.QueryAsync<TaskComment>(sql, new { TaskItemId = taskItemId });
    }
}
