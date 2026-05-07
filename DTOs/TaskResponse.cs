using app_gerenciador_tarefa.Models;

namespace app_gerenciador_tarefa.DTOs;

public class TaskResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public TaskPriority Priority { get; init; }
    public DateTime DueDate { get; init; }
    public TaskItemStatus Status { get; init; }
}
