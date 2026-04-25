using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parcial2.Data;
using Parcial2.Models;

namespace Parcial2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TriajeController : ControllerBase
    {
        private readonly TriajeDbContext _context;
        private readonly string[] MedicosAutorizados = { "MED-1010", "MED-2020", "MED-3030", "MED-4040", "MED-5050" };

        public TriajeController(TriajeDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarPaciente([FromBody] Paciente paciente)
        {
            if (!MedicosAutorizados.Contains(paciente.MedicoCarnet))
                return Unauthorized(new { mensaje = "Carnet de médico no autorizado." });

            if (paciente.Gravedad == 5)
            {
                int criticosEsperando = await _context.Pacientes
                    .CountAsync(p => p.Gravedad == 5 && p.Estado == EstadoPaciente.EnEspera);

                if (criticosEsperando >= 5)
                    return BadRequest(new { mensaje = "Capacidad máxima alcanzada. Redirección inmediata a otro hospital sugerida." });
            }

            var ultimoPaciente = await _context.Pacientes
                .Where(p => p.PacienteId.StartsWith("PAC-2026-"))
                .OrderByDescending(p => p.PacienteId)
                .FirstOrDefaultAsync();

            int correlativo = 1;
            if (ultimoPaciente != null)
            {
                string numeroStr = ultimoPaciente.PacienteId.Split('-').Last();
                if (int.TryParse(numeroStr, out int ultimoNumero)) correlativo = ultimoNumero + 1;
            }

            paciente.PacienteId = $"PAC-2026-{correlativo:D3}";
            paciente.FechaIngreso = DateTime.Now;

            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerListaOrdenada), new { id = paciente.PacienteId }, paciente);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Paciente>>> ObtenerListaOrdenada()
        {
            List<Paciente> pacientes = await _context.Pacientes
                .Where(p => p.Estado == EstadoPaciente.EnEspera)
                .ToListAsync();

            int n = pacientes.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    bool intercambiar = false;

                    if (pacientes[j].Gravedad < pacientes[j + 1].Gravedad)
                        intercambiar = true;
                    else if (pacientes[j].Gravedad == pacientes[j + 1].Gravedad &&
                             pacientes[j].FechaIngreso > pacientes[j + 1].FechaIngreso)
                        intercambiar = true;

                    if (intercambiar)
                    {
                        var temp = pacientes[j];
                        pacientes[j] = pacientes[j + 1];
                        pacientes[j + 1] = temp;
                    }
                }
            }
            return Ok(pacientes);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarPaciente(string id, [FromBody] Paciente pacienteActualizado)
        {
            var pacienteExistente = await _context.Pacientes.FindAsync(id);

            if (pacienteExistente == null)
                return NotFound(new { mensaje = "Paciente no encontrado." });

            pacienteExistente.Estado = pacienteActualizado.Estado;
            pacienteExistente.Gravedad = pacienteActualizado.Gravedad;
        

            await _context.SaveChangesAsync();
            return Ok(pacienteExistente);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarPaciente(string id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente == null)
                return NotFound(new { mensaje = "Paciente no encontrado." });

            _context.Pacientes.Remove(paciente);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Paciente eliminado correctamente." });
        }
    }
}