using Microsoft.AspNetCore.Mvc;

namespace StudyFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Minha API de tarefas está funcionando!");
        }
    }
}