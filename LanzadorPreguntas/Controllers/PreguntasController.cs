using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LanzadorPreguntas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreguntasController : ControllerBase
    {
        private readonly Services.IaApiService _iaApiService;
        private readonly Services.PreguntasStateService _stateService;

        public PreguntasController(Services.IaApiService iaApiService, Services.PreguntasStateService preguntasStateService)
        {
            _iaApiService = iaApiService;
            _stateService = preguntasStateService;
        }

        [HttpGet("GenerarPregunta")]
        
        public async Task<IActionResult> GenerarPregunta([FromQuery] string tema)
        {
            if (string.IsNullOrWhiteSpace(tema))
            {
                return BadRequest("El tema no puede estar vacío.");
            }

            var pregunta = await _iaApiService.GenerarPregunta(tema);
            var UltimaPregunta = _stateService.UltimaPregunta;
            if (string.IsNullOrEmpty(UltimaPregunta))
            {
                // Si no hay una pregunta anterior, generamos una nueva
                UltimaPregunta = pregunta;
            }
            else
            {
                // Si la última pregunta es la misma que la nueva, retornamos un mensaje indicando que no se generó una nueva pregunta
                if (UltimaPregunta.Equals(pregunta, StringComparison.OrdinalIgnoreCase))
                {
                    return Ok(new { Mensaje = "La pregunta generada es la misma que la última pregunta." });
                }
            }

            // Actualizar el estado con la nueva pregunta y la hora de actualización
            _stateService.UltimaPregunta = pregunta;
            _stateService.UltimaActualizacion = DateTime.UtcNow;

            return Ok(new { Pregunta = pregunta });
        }
        
    }
}
