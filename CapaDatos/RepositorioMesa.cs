using C26993_PrimerExamen.Models;
using C26993_PrimerExamen.Data;
using Microsoft.EntityFrameworkCore;

namespace C26993_PrimerExamen.CapaDatos
{
    public class RepositorioMesa : IRepositorioMesa
    {
        private readonly ApplicationDbContext _context;

        public RepositorioMesa(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Mesa> ObtenerTodas()
        {
            return _context.Mesas.ToList();
        }

        public Mesa ObtenerPorId(int id)
        {
            return _context.Mesas.FirstOrDefault(m => m.Id == id);
        }

        public void Agregar(Mesa mesa)
        {
            _context.Mesas.Add(mesa);
            _context.SaveChanges();
        }

        public void Actualizar(Mesa mesa)
        {
            _context.Mesas.Update(mesa);
            _context.SaveChanges();
        }

        public IEnumerable<Mesa> ObtenerPorEstado(int estado)
        {
            return _context.Mesas.Where(m => m.Estado == estado).ToList();
        }

        public IEnumerable<Mesa> FiltrarPorNumero(int? numeroMesa)
        {
            if (numeroMesa.HasValue && numeroMesa.Value > 0)
            {
                return _context.Mesas.Where(m => m.NumeroMesa == numeroMesa.Value).ToList();
            }
            return _context.Mesas.ToList();
        }

        public IEnumerable<Mesa> FiltrarDisponiblesPorNumero(int? numeroMesa)
        {
            if (numeroMesa.HasValue && numeroMesa.Value > 0)
            {
                return _context.Mesas.Where(m => m.Estado == 1 && m.NumeroMesa == numeroMesa.Value).ToList();
            }
            return _context.Mesas.Where(m => m.Estado == 1).ToList();
        }

        public IEnumerable<Mesa> FiltrarReservadasPorNombreCliente(string? nombreCliente)
        {
            if (!string.IsNullOrEmpty(nombreCliente))
            {
                return _context.Mesas
                    .Where(m => m.Estado == 2 && m.NombreCliente != null && m.NombreCliente.Contains(nombreCliente))
                    .ToList();
            }
            return _context.Mesas.Where(m => m.Estado == 2).ToList();
        }
    }
}