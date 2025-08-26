using DaneDivipola.Services.Dane;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace DaneDivipola.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class DominioController : ControllerBase
    {
        private readonly IDominioService _dominioService;

        public DominioController(IDominioService dominioService)
        {
            _dominioService = dominioService;
        }

        [HttpGet("{departamentoName}/departamento")]
        public async Task<IActionResult> GetDominioByName(string departamentoName)
        {
            var Departamentos = await _dominioService.GetDominiosByDepartamentosByNombre(departamentoName);
            if (Departamentos == null)
            {
                return NotFound();
            }

            return Ok(Departamentos);
        }

        [HttpGet("/tipo/{tipodominioId}")]
        public async Task<IActionResult> GetTodosLosDepartamentos(int tipodominioId)
        {
            var Departamentos = await _dominioService.GetDominiosByTipoDominioId(tipodominioId);
            if (Departamentos == null)
            {
                return NotFound();
            }

            return Ok(Departamentos);
        }

        [HttpGet("/todos")]
        public async Task<IActionResult> GetTodosLosDepartamentos()
        {
            var Departamentos = await _dominioService.GetDepartamentos();
            if (Departamentos == null)
            {
                return NotFound();
            }

            return Ok(Departamentos);
        }
    }
}
