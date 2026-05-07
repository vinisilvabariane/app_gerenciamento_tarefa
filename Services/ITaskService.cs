using app_gerenciador_tarefa.DTOs;

namespace app_gerenciador_tarefa.Services;

public interface ITaskService
{
    TaskResponse Create(CreateTaskRequest request);
    IReadOnlyCollection<TaskResponse> GetAll();
    TaskResponse? GetById(Guid id);
    TaskResponse? Update(Guid id, UpdateTaskRequest request);
    bool Delete(Guid id);
}
