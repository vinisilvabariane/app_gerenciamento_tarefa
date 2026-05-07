using System.ComponentModel.DataAnnotations;
using app_gerenciador_tarefa.Models;
using app_gerenciador_tarefa.Validation;

namespace app_gerenciador_tarefa.DTOs;

public class UpdateTaskRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public TaskPriority Priority { get; set; }

    [Required]
    [NotInPast(ErrorMessage = "The dueDate cannot be in the past.")]
    public DateTime DueDate { get; set; }

    [Required]
    public TaskItemStatus Status { get; set; }
}
