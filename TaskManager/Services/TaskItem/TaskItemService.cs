using TaskManager.Entities;
using TaskManager.Repositories;

namespace TaskManager.Services
{
    public class TaskItemService : ITaskItemService
    {
        private static readonly string[] AllowedStatuses = ["Todo", "InProgress", "Done"];

        private readonly ITaskItemRepository _taskRepository;
        private readonly IUserRepository _userRepository;

        public TaskItemService(ITaskItemRepository taskRepository, IUserRepository userRepository)
        {
            _taskRepository = taskRepository;
            _userRepository = userRepository;
        }

        public async Task<List<TaskItemDto>> GetAllAsync()
            => (await _taskRepository.GetAllAsync()).Select(ToDto).ToList();

        public async Task<TaskItemDto?> GetByIdAsync(int id, int requestingUserId, bool isAdmin)
        {
            TaskItem? task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return null;
            // Admin bypasses the ownership check; a regular user can only see their own task
            if (isAdmin == false && task.UserId != requestingUserId)
                throw new UnauthorizedAccessException("You can only view your own tasks.");
            return ToDto(task);
        }

        public async Task<List<TaskItemDto>> GetByUserIdAsync(int userId)
            => (await _taskRepository.GetByUserIdAsync(userId)).Select(ToDto).ToList();

        public async Task<List<TaskItemDto>> GetByUserEmailAsync(string email)
            => (await _taskRepository.GetByUserEmailAsync(email)).Select(ToDto).ToList();

        // reads the stored reference (User.LastTaskId), not a derived query
        public async Task<TaskItemDto?> GetLastByUserIdAsync(int userId)
        {
            User? user = await _userRepository.GetByIdAsync(userId);
            if (user?.LastTaskId == null) return null;
            TaskItem? task = await _taskRepository.GetByIdAsync(user.LastTaskId.Value);
            return task == null ? null : ToDto(task);
        }

        public async Task<TaskItemDto?> GetLastByUserEmailAsync(string email)
        {
            User? user = await _userRepository.GetByEmailAsync(email);
            if (user?.LastTaskId == null) return null;
            TaskItem? task = await _taskRepository.GetByIdAsync(user.LastTaskId.Value);
            return task == null ? null : ToDto(task);
        }

        // business rules live here, not in the controller or repository
        public async Task<int> CreateAsync(CreateTaskItemRequest request, int userId)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ArgumentException("Title is required.");
            if (request.Priority < 1 || request.Priority > 5)
                throw new ArgumentException("Priority must be between 1 and 5.");
            if (AllowedStatuses.Contains(request.Status) == false)
                throw new ArgumentException("Status must be one of: Todo, InProgress, Done.");

            TaskItem task = new()
            {
                Title = request.Title,
                Description = request.Description,
                DueDate = request.DueDate,
                Priority = request.Priority,
                Status = request.Status,
                CategoryId = request.CategoryId,
                ProjectId = request.ProjectId,
                UserId = userId,
                UpdatedAt = DateTime.Now
            };

            int taskId = await _taskRepository.CreateAsync(task);
            await SetLastTaskIdAsync(userId, taskId); // save as the user's last task
            return taskId;
        }

        public async Task UpdateAsync(int taskId, CreateTaskItemRequest request, int userId)
        {
            TaskItem? task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
                throw new ArgumentException("Task not found.");
            if (task.UserId != userId)
                throw new UnauthorizedAccessException("You can only edit your own tasks.");
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ArgumentException("Title is required.");
            if (request.Priority < 1 || request.Priority > 5)
                throw new ArgumentException("Priority must be between 1 and 5.");
            if (AllowedStatuses.Contains(request.Status) == false)
                throw new ArgumentException("Status must be one of: Todo, InProgress, Done.");

            task.Title = request.Title;
            task.Description = request.Description;
            task.DueDate = request.DueDate;
            task.Priority = request.Priority;
            task.Status = request.Status;
            task.CategoryId = request.CategoryId;
            task.ProjectId = request.ProjectId;
            task.UpdatedAt = DateTime.Now;

            await _taskRepository.UpdateAsync(task);
            await SetLastTaskIdAsync(userId, task.Id); // updated task becomes the new "last task"
        }

        public async Task DeleteAsync(int id, int requestingUserId, bool isAdmin)
        {
            TaskItem? task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new ArgumentException("Task not found.");
            // Admin can delete any task, not just their own
            if (isAdmin == false && task.UserId != requestingUserId)
                throw new UnauthorizedAccessException("You can only delete your own tasks.");
            await _taskRepository.DeleteAsync(id);
        }

        // clears the reference only - does not delete the task itself
        public async Task ResetLastByUserIdAsync(int userId)
        {
            User? user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return;
            user.LastTaskId = null;
            await _userRepository.UpdateAsync(user);
        }

        private async Task SetLastTaskIdAsync(int userId, int taskId)
        {
            User? user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return;
            user.LastTaskId = taskId;
            await _userRepository.UpdateAsync(user);
        }

        private static TaskItemDto ToDto(TaskItem t) => new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            DueDate = t.DueDate,
            Priority = t.Priority,
            Status = t.Status,
            UpdatedAt = t.UpdatedAt,
            Category = t.Category?.Name ?? string.Empty,
            Project = t.Project?.Name ?? string.Empty,
            AddedBy = t.User?.Username ?? string.Empty
        };
    }
}
