using app_gerenciador_tarefa.DTOs;
using app_gerenciador_tarefa.Models;

namespace app_gerenciador_tarefa.Services;

public class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks = [];

    public TaskResponse Create(CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = request.Status
        };

        _tasks.Add(task);

        return Map(task);
    }

    public IReadOnlyCollection<TaskResponse> GetAll()
    {
        return _tasks.Select(Map).ToArray();
    }

    public TaskResponse? GetById(Guid id)
    {
        var task = _tasks.FirstOrDefault(task => task.Id == id);
        return task is null ? null : Map(task);
    }

    public TaskResponse? Update(Guid id, UpdateTaskRequest request)
    {
        var task = _tasks.FirstOrDefault(task => task.Id == id);
        if (task is null)
        {
            return null;
        }

        task.Name = request.Name;
        task.Description = request.Description;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.Status = request.Status;

        return Map(task);
    }

    public bool Delete(Guid id)
    {
        var task = _tasks.FirstOrDefault(task => task.Id == id);
        if (task is null)
        {
            return false;
        }

        _tasks.Remove(task);
        return true;
    }

    private static TaskResponse Map(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Name = task.Name,
            Description = task.Description,
            Priority = task.Priority,
            DueDate = task.DueDate,
            Status = task.Status
        };
    }
}
