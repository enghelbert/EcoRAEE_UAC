namespace EcoRAEE.API.Models
{
    public class Participante
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Estudiante, Docente, Ciudadano
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public int CampañaId { get; set; }
        public Campaña? Campaña { get; set; }
    }
}