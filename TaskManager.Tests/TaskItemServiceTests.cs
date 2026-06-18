using Moq;
using TaskManager.Entities;
using TaskManager.Repositories;
using TaskManager.Services;

namespace TaskManager.Tests
{
    public class TaskItemServiceTests
    {
        [Fact]
        public async Task CreateAsync_WithEmptyTitle_ThrowsArgumentException()
        {
            // repositories are mocked - no real database involved
            Mock<ITaskItemRepository> taskRepository = new();
            Mock<IUserRepository> userRepository = new();
            TaskItemService service = new(taskRepository.Object, userRepository.Object);

            CreateTaskItemRequest request = new()
            {
                Title = "",
                Description = "Some description",
                Priority = 3,
                Status = "Todo"
            };

            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request, userId: 1)); // validation runs

            taskRepository.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Never); // never reaches "the DB"
        }
    }
}
