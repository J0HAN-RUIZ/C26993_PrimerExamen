using C26993_PrimerExamen.Models;

namespace C26993_PrimerExamen.CapaDatos
{
    public interface IRepositorioMesa
    {
        // Obtener todas las mesas
        IEnumerable<Mesa> ObtenerTodas();

        // Obtener una mesa por su ID
        Mesa ObtenerPorId(int id);

        // Agregar una nueva mesa
        void Agregar(Mesa mesa);

        // Actualizar una mesa existente
        void Actualizar(Mesa mesa);

        // Obtener mesas por estado (1=Disponible, 2=Reservada)
        IEnumerable<Mesa> ObtenerPorEstado(int estado);

        // Filtrar mesas por número (para el módulo de registro)
        IEnumerable<Mesa> FiltrarPorNumero(int? numeroMesa);

        // Filtrar mesas disponibles por número (para el módulo de disponibles)
        IEnumerable<Mesa> FiltrarDisponiblesPorNumero(int? numeroMesa);

        // Filtrar mesas reservadas por nombre de cliente
        IEnumerable<Mesa> FiltrarReservadasPorNombreCliente(string? nombreCliente);
    }
}