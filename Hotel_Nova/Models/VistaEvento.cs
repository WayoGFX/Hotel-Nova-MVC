namespace Hotel_Nova.Models
{
    public class VistaEvento
    {
        public int IdEvento { get; set; }
        public string NombreEvento { get; set; }
        public string NombreSala { get; set; }
        public string NombreCategoria { get; set; }
        public string Nombre { get; set; } // Usuario
        public int CantidadAsistentes { get; set; }
        public string ConfiguracionSala { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Precio { get; set; }
    }
}
