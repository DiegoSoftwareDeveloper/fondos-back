using FondosApi.Application.Interfaces;
using FondosApi.Contracts.DTOs;
using FondosApi.Contracts.DTOs.Responses;
using FondosApi.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FondosApi.Controllers
{
    [ApiController]
    [Route("api/fondos")]
    public class FondosController : ControllerBase
    {
        private readonly IFondoService _service;
        private readonly IFondoRepository _repo;

        public FondosController(IFondoService service, IFondoRepository repo)
        {
            _service = service;
            _repo = repo;
        }

        [HttpPost("suscribir")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Suscribir([FromBody] SuscripcionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _service.SuscribirFondo(dto.FondoId, dto.CanalNotificacion);
            return Ok(new { Message = "Suscripción exitosa" });
        }

        [HttpPost("cancelar")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SuccessResponse<string>>> Cancelar([FromBody] CancelacionDto dto)
        {
            await _service.CancelarFondo(dto.FondoId, dto.CanalNotificacion);
            return Ok(new SuccessResponse<string>("Cancelación procesada"));
        }

        [HttpGet("transacciones")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SuccessResponse<IEnumerable<TransaccionDto>>>> ObtenerTransacciones(
            [FromQuery] int limit = 50,
            [FromQuery] string? lastKey = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null
        )
        {
            var transacciones = await _service.ObtenerHistorial(limit, lastKey, startDate, endDate);

            var dtos = new List<TransaccionDto>();
            foreach (var t in transacciones)
            {
                var nombreFondo = await _repo.ObtenerNombreFondoAsync(t.FondoId);
                var montoMinimo = await _repo.ObtenerMontoMinimoAsync(t.FondoId);

                dtos.Add(new TransaccionDto(
                    t.Id,
                    t.Fecha,
                    t.FondoId,
                    t.Tipo,
                    nombreFondo,
                    montoMinimo
                ));
            }

            return Ok(new SuccessResponse<IEnumerable<TransaccionDto>>(dtos));
        }
    }
}
