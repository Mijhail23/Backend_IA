namespace LegalAI.Api.Models
{
    public class Respuesta
    {
        public int IdRespuesta { get; set; }
        public int IdConsulta { get; set; }
        public string Texto { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
