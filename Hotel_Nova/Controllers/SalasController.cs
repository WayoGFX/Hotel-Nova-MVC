using Hotel_Nova.Models;
using Hotel_Nova.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Nova.Controllers
{
    public class SalasController : Controller
    {
        private readonly SalaService _salaService;
        private readonly EventoService _eventoService;

        public SalasController(SalaService salaService, EventoService eventoService)
        {
            _salaService = salaService;
            _eventoService = eventoService;
        }

        public IActionResult Index()
        {

            return View(); // Formulario para buscar salas
        }

        [HttpPost]
        public IActionResult BuscarResultados(string nombreEvento, string categoria, string configuracionSala, int cantidadAsistentes, DateTime fechaInicio, DateTime fechaFin)
        {
            // Guardar en ViewBag para mantener los valores al retornar la vista
            ViewBag.NombreEvento = nombreEvento;
            ViewBag.Categoria = categoria;
            ViewBag.ConfiguracionSala = configuracionSala;
            ViewBag.CantidadAsistentes = cantidadAsistentes;
            ViewBag.FechaInicio = fechaInicio.ToString("yyyy-MM-ddTHH:mm");
            ViewBag.FechaFin = fechaFin.ToString("yyyy-MM-ddTHH:mm");

            // Almacenar los datos de forma temporal
            TempData["nombreEvento"] = nombreEvento;
            TempData["categoria"] = categoria;
            TempData["ConfiguracionSala"] = configuracionSala;
            TempData["CantidadAsistentes"] = cantidadAsistentes;
            TempData["FechaInicio"] = fechaInicio.ToString("o");
            TempData["FechaFin"] = fechaFin.ToString("o");

            // Imprimir en consola
            Console.WriteLine($"Nombre del evento: {nombreEvento}");
            Console.WriteLine($"Categoría: {categoria}");
            Console.WriteLine($"Configuración Sala: {configuracionSala}");
            Console.WriteLine($"Cantidad Asistentes: {cantidadAsistentes}");
            Console.WriteLine($"Fecha Inicio: {fechaInicio}");
            Console.WriteLine($"Fecha Fin: {fechaFin}");

            // Obtener salas disponibles
            var salas = _salaService.ObtenerSalasDisponibles(configuracionSala, cantidadAsistentes, fechaInicio, fechaFin);
            return View("Index", salas);
        }

        [HttpPost]
        public IActionResult ConfirmarReserva(int idSala, decimal precio)
        {
            // Verifica si se ha seleccionado una sala
            if (idSala == null)
            {
                ModelState.AddModelError("", "Debes seleccionar una sala.");
                // Redirigir de vuelta a la vista de selección de salas
                return RedirectToAction("Index"); // O a donde necesites
            }

            // Imprimir en consola los datos recibidos
            Console.WriteLine("CONFIRMAR RESERVA");
            Console.WriteLine($"Id Sala: {idSala}");
            Console.WriteLine($"Precio: {precio}");

            // Imprimir datos temporales almacenados en TempData
            Console.WriteLine($"Nombre del Evento: {TempData["nombreEvento"]}");
            Console.WriteLine($"Categoría: {TempData["categoria"]}");
            Console.WriteLine($"Configuración de Sala: {TempData["ConfiguracionSala"]}");
            Console.WriteLine($"Cantidad de Asistentes: {TempData["CantidadAsistentes"]}");
            Console.WriteLine($"Fecha de Inicio: {TempData["FechaInicio"]}");
            Console.WriteLine($"Fecha de Fin: {TempData["FechaFin"]}");

            // Aquí puedes continuar con la lógica para guardar el evento
            // Recuperar datos de TempData
            string nombreEvento = TempData["nombreEvento"]?.ToString();
            string configuracionSala = TempData["ConfiguracionSala"]?.ToString();
            int cantidadAsistentes = Convert.ToInt32(TempData["CantidadAsistentes"]);
            int categoria = Convert.ToInt32(TempData["categoria"]);
            int idUsuario = 1;

            // Crear nuevo evento
            var nuevoEvento = new Evento
            {
                NombreEvento = nombreEvento,
                IdSala = idSala,
                IdCategoria = categoria,
                IdUsuario = idUsuario,
                CantidadAsistentes = cantidadAsistentes,
                ConfiguracionSala = configuracionSala,
                FechaInicio = DateTime.Parse(TempData["FechaInicio"].ToString()),
                FechaFin = DateTime.Parse(TempData["FechaFin"].ToString()),
                Precio = precio
            };

            // Guardar el evento
            _eventoService.GuardarEvento(nuevoEvento);

            return View("ConfirmacionReserva");
        }

        public IActionResult Listar_Eliminar()
        {
            List<VistaEvento> eventos = _eventoService.ListarVistaEventos();
            return View(eventos);
        }


        [HttpPost]
        public IActionResult EliminarEvento(int[] idEvento)
        {
            try
            {
                foreach (var id in idEvento)
                {
                    _eventoService.EliminarEvento(id);
                }
                TempData["Mensaje"] = "Eliminado Correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error Al Eliminar El Evento: {ex.Message}";
            }

            return RedirectToAction("Listar_Eliminar");
        }

        // GET: Salas/EditarEvento/5
        public IActionResult EditarEvento(int id)
        {
            var evento = _eventoService.ListarEventos().FirstOrDefault(e => e.IdEvento == id);
            if (evento == null)
            {
                return NotFound();
            }
            return View(evento);
        }

        // POST: Salas/EditarEvento
        [HttpPost]
        public IActionResult EditarEvento(Evento eventoEditado)
        {
            if (!ModelState.IsValid)
            {
                return View(eventoEditado);
            }

            try
            {
                _eventoService.EditarEvento(eventoEditado);
                TempData["Mensaje"] = "Evento Actualizado Correctamente.";
                return RedirectToAction("Listar_Eliminar");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error Al Eliminar El Evento: {ex.Message}";
                return View(eventoEditado);
            }
        }
    }
}
