using Hotel_Nova.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Hotel_Nova.Services
{
    public class SalaService
    {
        private readonly string _connectionString;

        public SalaService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultDatabase");
        }

        public List<SalaDisponible> ObtenerSalasDisponibles(
            string configuracionSala,
            int cantidadAsistentes,
            DateTime fechaInicio,
            DateTime fechaFin)
        {
            var salas = new List<SalaDisponible>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.ObtenerSalasDisponibles", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ConfiguracionSala", configuracionSala);
                cmd.Parameters.AddWithValue("@CantidadAsistentes", cantidadAsistentes);
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        salas.Add(new SalaDisponible
                        {
                            IdSala = reader.GetInt32(0),
                            NombreSala = reader.GetString(1),
                            Espacio = reader.GetString(2),
                            PrecioHora = reader.GetDecimal(3),
                            Precio = reader.GetDecimal(4),
                            Capacidad = reader.GetInt32(5)
                        });
                    }
                }
            }
            return salas;
        }

    }
}
