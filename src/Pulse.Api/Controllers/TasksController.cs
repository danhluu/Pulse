using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pulse.Api.Dtos;
using Pulse.Core.Enums;
using Pulse.Core.Models;
using Pulse.Infrastructure.Data;

namespace Pulse.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly PulseDbContext dbContext;

    public TasksController(PulseDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskDto>>> GetTasks(CancellationToken cancellationToken)
    {
        var tasks = await dbContext.ActionTasks
            .Include(task => task.SourceMessage)
            .ThenInclude(message => message!.Analysis)
            .OrderBy(task => task.IsCompleted)
            .ThenByDescending(task => task.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(tasks.Select(TaskDto.FromTask).ToList());
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var task = new ActionTask
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Priority = request.Priority,
            Deadline = request.Deadline,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.ActionTasks.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(TaskDto.FromTask(task));
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<ActionResult<TaskDto>> CompleteTask(Guid id, CancellationToken cancellationToken)
    {
        var task = await dbContext.ActionTasks
            .Include(item => item.SourceMessage)
            .ThenInclude(message => message!.Analysis)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        task.IsCompleted = true;
        task.CompletedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(TaskDto.FromTask(task));
    }
}

public record CreateTaskRequest(string Title, Priority Priority, string? Deadline);
