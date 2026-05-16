using Microsoft.AspNetCore.Mvc;
using C26993_PrimerExamen.Models;
using C26993_PrimerExamen.CapaNegocios;

namespace C26993_PrimerExamen.Controllers
{
	public class MesasController : Controller
	{
		private readonly ServicioMesa _servicioMesa;

		public MesasController(ServicioMesa servicioMesa)
		{
			_servicioMesa = servicioMesa;
		}

		// Listar todas las mesas (con filtro por número de mesa)
		public IActionResult Index(int? numeroMesa)
		{
			IEnumerable<Mesa> mesas;

			if (numeroMesa.HasValue && numeroMesa.Value > 0)
			{
				mesas = _servicioMesa.FiltrarPorNumero(numeroMesa);
				ViewBag.FiltroNumero = numeroMesa.Value;
			}
			else
			{
				mesas = _servicioMesa.ObtenerTodas();
				ViewBag.FiltroNumero = null;
			}

			return View(mesas);
		}

		// GET: Mostrar formulario para crear nueva mesa
		public IActionResult Crear()
		{
			return View();
		}

		// POST: Guardar nueva mesa
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Crear(Mesa mesa)
		{
			if (ModelState.IsValid)
			{
				_servicioMesa.AgregarMesa(mesa);
				TempData["Mensaje"] = "Mesa agregada exitosamente.";
				return RedirectToAction(nameof(Index));
			}
			return View(mesa);
		}

		// GET: Mostrar formulario para editar mesa
		public IActionResult Editar(int id)
		{
			var mesa = _servicioMesa.ObtenerPorId(id);
			if (mesa == null)
			{
				return NotFound();
			}
			return View(mesa);
		}

		// POST: Guardar cambios de edición
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Editar(int id, Mesa mesa)
		{
			if (id != mesa.Id)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				_servicioMesa.EditarMesa(mesa);
				TempData["Mensaje"] = "Mesa editada exitosamente.";
				return RedirectToAction(nameof(Index));
			}
			return View(mesa);
		}
	}
}