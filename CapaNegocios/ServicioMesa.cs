using C26993_PrimerExamen.Models;
using C26993_PrimerExamen.CapaDatos;

namespace C26993_PrimerExamen.CapaNegocios
{
    public class ServicioMesa
    {
        private readonly IRepositorioMesa _repositorio;

        public ServicioMesa(IRepositorioMesa repositorio)
        {
            _repositorio = repositorio;
        }

        // Obtener todas las mesas
        public IEnumerable<Mesa> ObtenerTodas()
        {
            return _repositorio.ObtenerTodas();
        }

        // Obtener mesa por ID
        public Mesa ObtenerPorId(int id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        // Agregar nueva mesa (el estado siempre es Disponible = 1)
        public void AgregarMesa(Mesa mesa)
        {
            mesa.Estado = 1; // Disponible
            // Limpiar campos de reserva por si acaso
            mesa.IdentificacionCliente = null;
            mesa.NombreCliente = null;
            mesa.FechaReserva = null;
            mesa.CantidadComensales = null;
            mesa.DepositoDeGarantia = null;
            _repositorio.Agregar(mesa);
        }

        // Editar mesa (no se modifica el estado)
        public void EditarMesa(Mesa mesa)
        {
            var mesaExistente = _repositorio.ObtenerPorId(mesa.Id);
            if (mesaExistente != null)
            {
                mesaExistente.NumeroMesa = mesa.NumeroMesa;
                mesaExistente.Capacidad = mesa.Capacidad;
                mesaExistente.Seccion = mesa.Seccion;
                mesaExistente.PrecioPorPersona = mesa.PrecioPorPersona;
                // El estado NO se modifica en edición
                _repositorio.Actualizar(mesaExistente);
            }
        }

        // Filtrar mesas por número (módulo registro)
        public IEnumerable<Mesa> FiltrarPorNumero(int? numero)
        {
            return _repositorio.FiltrarPorNumero(numero);
        }

        // Obtener mesas disponibles (Estado = 1)
        public IEnumerable<Mesa> ObtenerDisponibles()
        {
            return _repositorio.ObtenerPorEstado(1);
        }

        // Filtrar disponibles por número (módulo disponibles)
        public IEnumerable<Mesa> FiltrarDisponiblesPorNumero(int? numero)
        {
            return _repositorio.FiltrarDisponiblesPorNumero(numero);
        }

        // Obtener mesas reservadas (Estado = 2)
        public IEnumerable<Mesa> ObtenerReservadas()
        {
            return _repositorio.ObtenerPorEstado(2);
        }

        // Filtrar reservadas por nombre de cliente
        public IEnumerable<Mesa> FiltrarReservadasPorNombreCliente(string? nombreCliente)
        {
            return _repositorio.FiltrarReservadasPorNombreCliente(nombreCliente);
        }

        // 🔴 LÓGICA DE NEGOCIO: Calcular depósito de garantía (según el PDF)
        public decimal CalcularDeposito(int cantidadComensales, decimal precioPorPersona)
        {
            decimal total = precioPorPersona * cantidadComensales;

            if (cantidadComensales < 4)
            {
                return total; // 100%
            }
            else if (cantidadComensales >= 4 && cantidadComensales < 8)
            {
                return total * 0.75m; // 75%
            }
            else // cantidadComensales >= 8
            {
                return total * 0.50m; // 50%
            }
        }

        // Reservar una mesa (cambia estado a 2 y guarda datos del cliente)
        public void ReservarMesa(int mesaId, string identificacion, string nombreCliente, DateTime fechaReserva, int cantidadComensales)
        {
            var mesa = _repositorio.ObtenerPorId(mesaId);
            if (mesa != null && mesa.Estado == 1) // Solo si está disponible
            {
                // Calcular depósito usando la lógica de negocio
                decimal deposito = CalcularDeposito(cantidadComensales, mesa.PrecioPorPersona);

                // Actualizar los campos de la mesa
                mesa.Estado = 2; // Reservada
                mesa.IdentificacionCliente = identificacion;
                mesa.NombreCliente = nombreCliente;
                mesa.FechaReserva = fechaReserva;
                mesa.CantidadComensales = cantidadComensales;
                mesa.DepositoDeGarantia = deposito;

                _repositorio.Actualizar(mesa);
            }
        }

        // Liberar una mesa (cambia estado a 1 y limpia campos de reserva)
        public void LiberarMesa(int mesaId)
        {
            var mesa = _repositorio.ObtenerPorId(mesaId);
            if (mesa != null && mesa.Estado == 2) // Solo si está reservada
            {
                mesa.Estado = 1; // Disponible
                mesa.IdentificacionCliente = null;
                mesa.NombreCliente = null;
                mesa.FechaReserva = null;
                mesa.CantidadComensales = null;
                mesa.DepositoDeGarantia = null;

                _repositorio.Actualizar(mesa);
            }
        }
    }
}