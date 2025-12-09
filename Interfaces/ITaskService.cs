using future.Dto;
using future.Models;

namespace future.Interfaces
{
    public interface ITaskService
    {

        public CreateTaskDto Create(CreateTaskDto item);
        List<TaskItem> GetAll(int? status = null, int? priority = null, string? search = "");
        List<TaskItem> GetManagerTasks(int orgId, int? status=null, int? priority=null, string? search="");


        List<TaskItem> GetById(int id);


        List<TaskItem> BulkUpdate(int userId, string role, List<BulkTaskUpdateDto> updates);




    }
}
