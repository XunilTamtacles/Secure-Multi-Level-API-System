using Secure_Multi_Level_API_System.Models;

namespace Secure_Multi_Level_API_System.Utils;

public static class SampleData
{
    public static class MockData
    {
        public static List<User> Users { get; } =
        [
            new User { Id = 1, Username = "admin", Password = "admin123", Role = "Admin" },
            new User { Id = 2, Username = "manager", Password = "manager123", Role = "Manager" },
            new User { Id = 3, Username = "employee", Password = "employee123", Role = "Employee" }
        ];

        public static List<TaskItem> Tasks { get; } =
        [
            new TaskItem { Id = 1, Title = "Prepare weekly report", Description = "Compile weekly KPI report.", Status = "In Progress" },
            new TaskItem { Id = 2, Title = "Team meeting", Description = "Attend project sync meeting.", Status = "Pending" }
        ];

        private static int _nextTaskId = 3;

        public static int NextTaskId() => _nextTaskId++;
    }
}