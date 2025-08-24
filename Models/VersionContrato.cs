namespace LegalAI.Api.Models
{
    public class VersionContrato
    {
        public int IdVersionContrato { get; set; }
        public int IdContrato { get; set; }
        public string Version { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
