namespace LegalAI.Api.Models
{
    public class Contrato
    {
        public int IdContrato { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int IdCliente { get; set; }
    }
}
