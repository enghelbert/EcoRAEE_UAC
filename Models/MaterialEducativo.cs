namespace EcoRAEE.API.Models
{
    public class MaterialEducativo
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Infografia, Video, PDF, Noticia
        public string Url { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaPublicacion { get; set; } = DateTime.Now;
    }
}