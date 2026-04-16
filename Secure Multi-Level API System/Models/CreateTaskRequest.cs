namespace Secure_Multi_Level_API_System.Models;

public class CreateTaskRequest
{
    public required string Title { get; set; }
    public string Description { get; set; } = string.Empty;
}