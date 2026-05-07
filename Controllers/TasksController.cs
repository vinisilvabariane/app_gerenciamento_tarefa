using app_gerenciador_tarefa.DTOs;
using app_gerenciador_tarefa.Services;
using Microsoft.AspNetCore.Mvc;

namespace app_gerenciador_tarefa.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TaskResponse> Create([FromBody] CreateTaskRequest request)
    {
        var createdTask = taskService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<TaskResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<TaskResponse>> GetAll()
    {
        return Ok(taskService.GetAll());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TaskResponse> GetById(Guid id)
    {
        var task = taskService.GetById(id);
        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TaskResponse> Update(Guid id, [FromBody] UpdateTaskRequest request)
    {
        var updatedTask = taskService.Update(id, request);
        if (updatedTask is null)
        {
            return NotFound();
        }

        return Ok(updatedTask);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(Guid id)
    {
        var deleted = taskService.Delete(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
