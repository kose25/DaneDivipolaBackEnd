using DaneDivipola.Services.Dane;
using Microsoft.AspNetCore.Mvc;

namespace DaneDivipola.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class TipoDominioController : ControllerBase
    {
        private readonly ITipoDominioService _tipoDominioService;

        public TipoDominioController(ITipoDominioService tipoDominioService)
        {
            _tipoDominioService = tipoDominioService;
        }

        [HttpGet("TipoDominios")]
        public async Task<IActionResult> GetTipoDominios()
        {
            var listTipoDominio = await _tipoDominioService.GetTipoDominios();
            if (listTipoDominio.Count == 0)
            {
                return NotFound();
            }

            return Ok(listTipoDominio);
        }
    }
}
