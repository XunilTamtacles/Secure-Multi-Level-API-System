using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Secure_Multi_Level_API_System.Models;
using Secure_Multi_Level_API_System.Utils;

namespace Secure_Multi_Level_API_System.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize(Roles = "Admin,Manager")]
public class TaskManagementController : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("TasksWritePolicy")]
    public IActionResult AddNewTask([FromBody] CreateTaskRequest input)
    {
        var nextId = SampleData.MockData.Tasks.Count > 0
            ? SampleData.MockData.Tasks.Max(x => x.Id) + 1
            : 1;

        var taskItem = new TaskItem
        {
            Id = nextId,
            Title = input.Title,
            Description = input.Description,
            Status = "Pending"
        };

        SampleData.MockData.Tasks.Add(taskItem);

        return Ok(taskItem);
    }

    [HttpPut("{taskId:int}")]
    [EnableRateLimiting("TasksWritePolicy")]
    public IActionResult EditTask(int taskId, [FromBody] UpdateTaskRequest input)
    {
        var existingTask = SampleData.MockData.Tasks.FirstOrDefault(x => x.Id == taskId);

        if (existingTask is null)
        {
            return NotFound(new { message = "No matching task found." });
        }

        existingTask.Title = input.Title;
        existingTask.Description = input.Description;
        existingTask.Status = input.Status;

        return Ok(existingTask);
    }
}