using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using C26993_PrimerExamen.Models;
using C26993_PrimerExamen.CapaNegocios;

namespace C26993_PrimerExamen.Controllers
{
	public class DisponiblesController : Controller
	{
		private readonly ServicioMesa _servicioMesa;

		public DisponiblesController(ServicioMesa servicioMesa)
		{
			_servicioMesa = servicioMesa;
		}

		// Listar todas las mesas disponibles (Estado = 1) con filtro por número
		public IActionResult Index(int? numeroMesa)
		{
			IEnumerable<Mesa> mesas;

			if (numeroMesa.HasValue && numeroMesa.Value > 0)
			{
				mesas = _servicioMesa.FiltrarDisponiblesPorNumero(numeroMesa);
				ViewBag.FiltroNumero = numeroMesa.Value;
			}
			else
			{
				mesas = _servicioMesa.ObtenerDisponibles();
				ViewBag.FiltroNumero = null;
			}

			return View(mesas);
		}

		// GET: Mostrar formulario para reservar una mesa
		public IActionResult Reservar(int id)
		{
			var mesa = _servicioMesa.ObtenerPorId(id);
			if (mesa == null || mesa.Estado != 1)
			{
				TempData["Error"] = "La mesa no está disponible para reservar.";
				return RedirectToAction(nameof(Index));
			}

			ViewBag.MesaId = id;
			ViewBag.NumeroMesa = mesa.NumeroMesa;
			ViewBag.Capacidad = mesa.Capacidad;
			ViewBag.PrecioPorPersona = mesa.PrecioPorPersona;

			return View();
		}

		// POST: Guardar la reserva
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Reservar(int id, string identificacion, string nombreCliente, DateTime fechaReserva, int cantidadComensales)
		{
			var mesa = _servicioMesa.ObtenerPorId(id);

			if (mesa == null)
			{
				return NotFound();
			}

			// Validaciones manuales
			if (string.IsNullOrEmpty(identificacion))
			{
				ModelState.AddModelError("", "La identificación es requerida.");
			}
			if (string.IsNullOrEmpty(nombreCliente))
			{
				ModelState.AddModelError("", "El nombre del cliente es requerido.");
			}
			if (fechaReserva == default)
			{
				ModelState.AddModelError("", "La fecha de reserva es requerida.");
			}
			if (cantidadComensales <= 0)
			{
				ModelState.AddModelError("", "La cantidad de comensales debe ser mayor a 0.");
			}
			if (cantidadComensales > mesa.Capacidad)
			{
				ModelState.AddModelError("", $"La cantidad de comensales no puede exceder la capacidad de la mesa ({mesa.Capacidad} personas).");
			}

			if (ModelState.IsValid)
			{
				try
				{
					_servicioMesa.ReservarMesa(id, identificacion, nombreCliente, fechaReserva, cantidadComensales);
					TempData["Mensaje"] = $"Mesa {mesa.NumeroMesa} reservada exitosamente. Depósito: ₡{CalcularDepositoMostrar(cantidadComensales, mesa.PrecioPorPersona):N2}";
					return RedirectToAction(nameof(Index));
				}
				catch (Exception ex)
				{
					ModelState.AddModelError("", $"Error al reservar: {ex.Message}");
				}
			}

			// Si llegamos aquí, hay error - recargar datos de la mesa
			ViewBag.MesaId = id;
			ViewBag.NumeroMesa = mesa.NumeroMesa;
			ViewBag.Capacidad = mesa.Capacidad;
			ViewBag.PrecioPorPersona = mesa.PrecioPorPersona;

			return View();
		}

		// Método auxiliar para mostrar el depósito (no afecta la lógica de negocio)
		private decimal CalcularDepositoMostrar(int cantidadComensales, decimal precioPorPersona)
		{
			return _servicioMesa.CalcularDeposito(cantidadComensales, precioPorPersona);
		}
	}
}