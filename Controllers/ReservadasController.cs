using Microsoft.AspNetCore.Mvc;
using C26993_PrimerExamen.Models;
using C26993_PrimerExamen.CapaNegocios;

namespace C26993_PrimerExamen.Controllers
{
    public class ReservadasController : Controller
    {
        private readonly ServicioMesa _servicioMesa;

        public ReservadasController(ServicioMesa servicioMesa)
        {
            _servicioMesa = servicioMesa;
        }

        public IActionResult Index(string? nombreCliente)
        {
            IEnumerable<Mesa> mesas;

            if (!string.IsNullOrEmpty(nombreCliente))
            {
                mesas = _servicioMesa.FiltrarReservadasPorNombreCliente(nombreCliente);
                ViewBag.FiltroNombre = nombreCliente;
            }
            else
            {
                mesas = _servicioMesa.ObtenerReservadas();
                ViewBag.FiltroNombre = null;
            }

            return View(mesas);
        }

        public IActionResult Liberar(int id)
        {
            var mesa = _servicioMesa.ObtenerPorId(id);
            if (mesa == null)
            {
                TempData["Error"] = "La mesa no existe.";
                return RedirectToAction(nameof(Index));
            }

            if (mesa.Estado != 2)
            {
                TempData["Error"] = "La mesa no está reservada.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _servicioMesa.LiberarMesa(id);
                TempData["Mensaje"] = $"Mesa {mesa.NumeroMesa} ha sido liberada exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al liberar la mesa: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Detalle(int id)
        {
            var mesa = _servicioMesa.ObtenerPorId(id);
            if (mesa == null)
            {
                return NotFound();
            }

            if (mesa.Estado != 2)
            {
                TempData["Error"] = "Esta mesa no está reservada.";
                return RedirectToAction(nameof(Index));
            }

            return View(mesa);
        }
    }
}