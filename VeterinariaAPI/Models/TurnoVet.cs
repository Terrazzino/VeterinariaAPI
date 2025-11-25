using System;

namespace VeterinariaAPI.Models
{
    public enum EstadoTurnoVet
    {
        Pendiente,
        Confirmado,
        Completado,
        Cancelado
    }

    public class TurnoVet
    {
        public int Id { get; set; }

        // Cliente
        public string ClienteNombre { get; set; }
        public string ClienteApellido { get; set; }
        public string ClienteDni { get; set; }

        // Mascota
        public string MascotaNombre { get; set; }
        public string MascotaRaza { get; set; }
        public double MascotaPeso { get; set; }

        public DateTime FechaHora { get; set; }
        public EstadoTurnoVet Estado { get; set; } = EstadoTurnoVet.Pendiente;
    }
}
