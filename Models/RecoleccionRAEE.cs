namespace EcoRAEE.API.Models
{
    public class RecoleccionRAEE
    {
        public int Id { get; set; }
        public string TipoResiduo { get; set; } = string.Empty;
        public decimal CantidadKg { get; set; }
        public string LugarRecoleccion { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int CampañaId { get; set; }
        public Campaña? Campaña { get; set; }
    }
}