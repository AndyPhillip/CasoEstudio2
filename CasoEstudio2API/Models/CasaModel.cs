namespace CasoEstudio2API.Models
{
    public class CasaModel
    {
        public long IdCasa { get; set; }
        public string DescripcionCasa { get; set; } = string.Empty;
        public decimal PrecioCasa { get; set; }
        public string? UsuarioAlquiler { get; set; }
        public string? Estado { get; set; }
        public DateTime? FechaAlquiler { get; set; }
    }
}
