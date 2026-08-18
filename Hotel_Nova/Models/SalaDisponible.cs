namespace Hotel_Nova.Models
{
    public class SalaDisponible
    {
        public int IdSala { get; set; }
        public string NombreSala { get; set; }
        public string Espacio { get; set; }
        public decimal PrecioHora { get; set; }
        public decimal Precio { get; set; }
        public int Capacidad { get; set; }
    }
}
