using future.data;
using future.Dto;
using future.Interfaces;
using future.Models;

namespace future.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;
        public TaskService(ApplicationDbContext context) {

            _context = context;
        }
        public CreateTaskDto Create(CreateTaskDto item)
        {
            var task = new TaskItem
            {
                CreatedAt = DateTime.Now,
                Title = item.Title,
                Priority = item.Priority,
                OrgId = item.OrgId,
                OwnerId = item.OwnerId,
                Status = item.Status,
                Tags = item.Tags,
                DueDate = item.DueDate,
            };

            _context.Add(task);
            _context.SaveChanges();

            return new CreateTaskDto
            {
                OrgId = task.OrgId,
                OwnerId = task.OwnerId,
                Title = task.Title,
                Status = task.Status,
                Priority = task.Priority,
                Tags = task.Tags,
                DueDate = task.DueDate,

            };

        }

        public List<TaskItem> GetAll(int? status = null, int? priority = null, string? search = "")
        {
            var query = _context.TaskItems.AsQueryable();

            if (status.HasValue)
                query = query.Where(t => (int)t.Status == status.Value);

            if (priority.HasValue)
                query = query.Where(t => (int)t.Priority == priority.Value);



            if (!string.IsNullOrEmpty(search))
                query = query.Where(t => t.Title.Contains(search));

            return query.OrderByDescending(t => t.CreatedAt).ToList();
        }

        public List<TaskItem> GetManagerTasks(int orgId, int? status = null, int? priority = null, string? search = "")
        {
            var query = _context.TaskItems.AsQueryable();

            query = query.Where(t => t.OrgId == orgId);

            if (status.HasValue)
                query = query.Where(t => (int)t.Status == status.Value);

            if (priority.HasValue)
                query = query.Where(t => (int)t.Priority == priority.Value);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(t => t.Title.Contains(search));

            return query.OrderByDescending(t => t.CreatedAt).ToList();
        }

        public List<TaskItem> GetById(int id)
        {
            return _context.TaskItems
                 .Where(t => t.OwnerId == id)
        .ToList();
        }

    


    public List<TaskItem> BulkUpdate(int userId, string role, List<BulkTaskUpdateDto> updates)
        {
            var ids = updates.Select(u => u.Id).ToList();

            IQueryable<TaskItem> query = _context.TaskItems.Where(t => ids.Contains(t.Id));

            if (role != "Admin")
            {
                query = query.Where(t => t.OwnerId == userId);
            }

            var tasks = query.ToList();

            foreach (var task in tasks)
            {
                var update = updates.First(u => u.Id == task.Id);

                if (update.Status.HasValue)
                    task.Status = (Models.TaskStatus)update.Status.Value;

                if (update.Priority.HasValue)
                    task.Priority = (TaskPriority)update.Priority.Value;

                task.UpdatedAt = DateTime.UtcNow;
            }

            _context.SaveChanges();
            return tasks;
        }
        
    }
}
