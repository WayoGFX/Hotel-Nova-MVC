using Hotel_Nova.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;

namespace Hotel_Nova.Services
{
    public class EventoService
    {
        private readonly string _connectionString;

        public EventoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultDatabase");
        }

        public void GuardarEvento(Evento nuevoEvento)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("INSERT INTO Evento (NombreEvento, IdSala, IdCategoria, IdUsuario, CantidadAsistentes, ConfiguracionSala, FechaInicio, FechaFin, Precio) VALUES (@NombreEvento, @IdSala, @IdCategoria, @IdUsuario, @CantidadAsistentes, @ConfiguracionSala, @FechaInicio, @FechaFin, @Precio)", conn))
            {
                // Agregar parámetros
                cmd.Parameters.AddWithValue("@NombreEvento", nuevoEvento.NombreEvento);
                cmd.Parameters.AddWithValue("@IdSala", nuevoEvento.IdSala);
                cmd.Parameters.AddWithValue("@IdCategoria", nuevoEvento.IdCategoria);
                cmd.Parameters.AddWithValue("@IdUsuario", nuevoEvento.IdUsuario); // Cambia esto según tu lógica
                cmd.Parameters.AddWithValue("@CantidadAsistentes", nuevoEvento.CantidadAsistentes);
                cmd.Parameters.AddWithValue("@ConfiguracionSala", nuevoEvento.ConfiguracionSala);
                cmd.Parameters.AddWithValue("@FechaInicio", nuevoEvento.FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", nuevoEvento.FechaFin);
                cmd.Parameters.AddWithValue("@Precio", nuevoEvento.Precio);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Ya no se usará
        public List<Evento> ListarEventos()
        {
            var eventos = new List<Evento>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT IdEvento, NombreEvento, IdSala, IdCategoria, IdUsuario, CantidadAsistentes, ConfiguracionSala, FechaInicio, FechaFin, Precio FROM Evento", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var evento = new Evento
                        {
                            IdEvento = reader.GetInt32(reader.GetOrdinal("IdEvento")),
                            NombreEvento = reader.GetString(reader.GetOrdinal("NombreEvento")),
                            IdSala = reader.GetInt32(reader.GetOrdinal("IdSala")),
                            IdCategoria = reader.GetInt32(reader.GetOrdinal("IdCategoria")),
                            IdUsuario = reader.GetInt32(reader.GetOrdinal("IdUsuario")),
                            CantidadAsistentes = reader.GetInt32(reader.GetOrdinal("CantidadAsistentes")),
                            ConfiguracionSala = reader.GetString(reader.GetOrdinal("ConfiguracionSala")),
                            FechaInicio = reader.GetDateTime(reader.GetOrdinal("FechaInicio")),
                            FechaFin = reader.GetDateTime(reader.GetOrdinal("FechaFin")),
                            Precio = reader.GetDecimal(reader.GetOrdinal("Precio"))
                        };

                        eventos.Add(evento);
                    }
                }
            }
            return eventos;
        }


        // con la vista integrada y el modelo
        public List<VistaEvento> ListarVistaEventos()
        {
            var vistaEventos = new List<VistaEvento>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT * FROM VistaEventos", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var evento = new VistaEvento
                        {
                            IdEvento = reader.GetInt32(reader.GetOrdinal("IdEvento")),
                            NombreEvento = reader.GetString(reader.GetOrdinal("NombreEvento")),
                            NombreSala = reader.GetString(reader.GetOrdinal("NombreSala")),
                            NombreCategoria = reader.GetString(reader.GetOrdinal("NombreCategoria")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            CantidadAsistentes = reader.GetInt32(reader.GetOrdinal("CantidadAsistentes")),
                            ConfiguracionSala = reader.GetString(reader.GetOrdinal("ConfiguracionSala")),
                            FechaInicio = reader.GetDateTime(reader.GetOrdinal("FechaInicio")),
                            FechaFin = reader.GetDateTime(reader.GetOrdinal("FechaFin")),
                            Precio = reader.GetDecimal(reader.GetOrdinal("Precio"))
                        };

                        vistaEventos.Add(evento);
                    }
                }
            }

            return vistaEventos;
        }




        public void EliminarEvento(int idEvento)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DELETE FROM Evento WHERE IdEvento = @IdEvento", conn))
            {
                cmd.Parameters.AddWithValue("@IdEvento", idEvento);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EditarEvento(Evento eventoEditado)
        {

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(@"UPDATE Evento SET NombreEvento = @NombreEvento, IdCategoria = @IdCategoria, FechaInicio = @FechaInicio, FechaFin = @FechaFin WHERE IdEvento = @IdEvento", conn))
            {
                cmd.Parameters.AddWithValue("@NombreEvento", eventoEditado.NombreEvento);
                cmd.Parameters.AddWithValue("@IdCategoria", eventoEditado.IdCategoria);
                cmd.Parameters.AddWithValue("@FechaInicio", eventoEditado.FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", eventoEditado.FechaFin);
                cmd.Parameters.AddWithValue("@IdEvento", eventoEditado.IdEvento);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}