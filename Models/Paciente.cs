using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace Parcial2.Models
{
    public enum EstadoPaciente
    {
        EnEspera,
        Atendido,
        Derivado
    }

    [Table("Pacientes_14622")] 
    public class Paciente
    {
        [Key]
        public string PacienteId { get; set; } = string.Empty;

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Gravedad { get; set; }

        public EstadoPaciente Estado { get; set; } = EstadoPaciente.EnEspera;

        [Required]
        public string MedicoCarnet { get; set; } = string.Empty;

        public DateTime FechaIngreso { get; set; } = DateTime.Now;
    }
}