using IncidenciasApi.Aplicacion.DTOs;
using IncidenciasApi.Aplicacion.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IncidenciasApi.Presentacion.Controllers
{
    /// <summary>
    /// CRUD de incidencias. Todas las acciones exigen "Authorization: Bearer &lt;token&gt;" (sin token: 401).
    /// Los errores 400/404 los produce ExceptionHandlingMiddleware a partir de las excepciones del dominio.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public class IncidenciasController : ControllerBase
    {
        private readonly IIncidenciaService _incidenciaService;

        public IncidenciasController(IIncidenciaService incidenciaService)
        {
            _incidenciaService = incidenciaService;
        }

        /// <summary>GET /api/incidencias → 200</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<IncidenciaDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _incidenciaService.ObtenerTodasAsync());
        }

        /// <summary>GET /api/incidencias/{id} → 200 | 404</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _incidenciaService.ObtenerPorIdAsync(id));
        }

        /// <summary>POST /api/incidencias → 201 (+ Location) | 400</summary>
        [HttpPost]
        [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CrearIncidenciaDto request)
        {
            var creada = await _incidenciaService.CrearAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
        }

        /// <summary>PUT /api/incidencias/{id} → 200 | 400 | 404</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarIncidenciaDto request)
        {
            return Ok(await _incidenciaService.ActualizarAsync(id, request));
        }

        /// <summary>PATCH /api/incidencias/{id}/estado → 200 | 400 | 404</summary>
        [HttpPatch("{id:int}/estado")]
        [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoDto request)
        {
            return Ok(await _incidenciaService.CambiarEstadoAsync(id, request));
        }

        /// <summary>DELETE /api/incidencias/{id} → 204 | 404</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _incidenciaService.EliminarAsync(id);
            return NoContent();
        }
    }
}
