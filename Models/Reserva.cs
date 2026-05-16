using System;
using System.ComponentModel.DataAnnotations;

namespace C26993_PrimerExamen.Models
{
    public class Reserva
    {
        public int ReservaId { get; set; }
        public int MesaId { get; set; }

        [Required(ErrorMessage = "La identificación es requerida")]
        [Display(Name = "Identificación del cliente")]
        public string IdentificacionCliente { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [Display(Name = "Nombre del cliente")]
        public string NombreCliente { get; set; }

        [Required(ErrorMessage = "La fecha es requerida")]
        [Display(Name = "Fecha de la reserva")]
        [DataType(DataType.Date)]
        public DateTime FechaReserva { get; set; }

        [Required(ErrorMessage = "La cantidad de comensales es requerida")]
        [Display(Name = "Cantidad de comensales")]
        public int CantidadComensales { get; set; }

        [Display(Name = "Monto del depósito")]
        [DataType(DataType.Currency)]
        public decimal MontoDeposito { get; set; }
    }
}