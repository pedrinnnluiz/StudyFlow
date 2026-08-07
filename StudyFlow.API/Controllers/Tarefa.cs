using Microsoft.AspNetCore.Mvc;
using StudyFlow.API.Models;

namespace StudyFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarefasController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var tarefa = new Tarefa
        {
            Id = 1,
            Titulo = "Estudar C#",
            Concluida = false
        };

        return Ok(tarefa);
    }

    [HttpPost]
    public IActionResult Post(Tarefa tarefa)
    {
        return Ok(tarefa);
    }
}