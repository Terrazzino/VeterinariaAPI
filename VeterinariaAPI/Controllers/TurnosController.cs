using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TurnosController : ControllerBase
    {
        private readonly VetDbContext _context;
        private readonly ILogger<TurnosController> _logger;

        public TurnosController(VetDbContext context, ILogger<TurnosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET api/turnos?dni=...
        [HttpGet]
        public async Task<ActionResult<List<TurnoResponseDto>>> GetTurnos([FromQuery] string dni = null)
        {
            var query = _context.Turnos.AsQueryable();

            if (!string.IsNullOrEmpty(dni))
            {
                query = query.Where(t => t.ClienteDni == dni);
            }

            var list = await query
                .Select(t => new TurnoResponseDto
                {
                    Id = t.Id,
                    Cliente = new ClienteVetDTO { Nombre = t.ClienteNombre, Apellido = t.ClienteApellido, Dni = t.ClienteDni },
                    Mascota = new MascotaVetDTO { Nombre = t.MascotaNombre, Raza = t.MascotaRaza, Peso = t.MascotaPeso },
                    FechaHora = t.FechaHora,
                    Estado = t.Estado.ToString()
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET api/turnos/disponibilidad?fecha=2025-12-01
        // FICTICIA: devuelve horarios disponibles (simples)
        [HttpGet("disponibilidad")]
        public IActionResult Disponibilidad(DateTime fecha)
        {
            // Genero algunos horarios ficticios por día
            var horarios = new List<DateTime>
            {
                fecha.Date.AddHours(9),
                fecha.Date.AddHours(10),
                fecha.Date.AddHours(11),
                fecha.Date.AddHours(15),
                fecha.Date.AddHours(16)
            };

            // Podrías filtrar por turnos ya tomados si quisieras:
            // var ocupados = _context.Turnos.Where(t => t.FechaHora.Date == fecha.Date).Select(t=>t.FechaHora).ToList();

            return Ok(horarios);
        }

        // POST api/turnos
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] TurnoVetDto req)
        {
            if (req == null || req.Cliente == null || req.Mascota == null)
                return BadRequest("Payload inválido");

            var turno = new TurnoVet
            {
                ClienteNombre = req.Cliente.Nombre,
                ClienteApellido = req.Cliente.Apellido,
                ClienteDni = req.Cliente.Dni,
                MascotaNombre = req.Mascota.Nombre,
                MascotaRaza = req.Mascota.Raza,
                MascotaPeso = req.Mascota.Peso,
                FechaHora = req.FechaHora,
                Estado = EstadoTurnoVet.Pendiente
            };

            _context.Turnos.Add(turno);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTurnos), new { id = turno.Id }, new
            {
                turno.Id,
                cliente = req.Cliente,
                mascota = req.Mascota,
                turno.FechaHora,
                Estado = turno.Estado.ToString()
            });
        }

        // DELETE api/turnos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancelar(int id)
        {
            var t = await _context.Turnos.FindAsync(id);
            if (t == null) return NotFound();

            t.Estado = EstadoTurnoVet.Cancelado;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
