using DaneDivipola.Services.Dane;
using Microsoft.AspNetCore.Mvc;

namespace DaneDivipola.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class LugarController : ControllerBase
    {
        private readonly ILugarService _lugarService;

        public LugarController(ILugarService lugarService)
        {
            _lugarService = lugarService;
        }

        [HttpGet("departamento/{departamentoId}/municipio/{nombreMunicipio}")]
        public async Task<IActionResult> GetLugaresByDepartamentoIdAndNombreMunicipio(int departamentoId, string nombreMunicipio)
        {
            var listLugares = await _lugarService.GetLugaresByDependenciaIdAndByNombreMunicipio(departamentoId, nombreMunicipio);
            if (listLugares.Count == 0)
            {
                return NotFound();
            }           

            return Ok(listLugares);
        }

        [HttpGet("departamento/{departamentoId}/municipio/")]
        public async Task<IActionResult> GetLugaresByDepartamentoIdAndNombreMunicipio(int departamentoId)
        {
            var listLugares = await _lugarService.GetLugaresByDependenciaIdAndByNombreMunicipio(departamentoId, null);
            if (listLugares.Count == 0)
            {
                return NotFound();
            }

            return Ok(listLugares);
        }

    }
}
