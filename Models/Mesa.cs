using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace C26993_PrimerExamen.Models
{
    [Table("Mesas")]
    public class Mesa
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de mesa es requerido")]
        [Display(Name = "Número de mesa")]
        public int NumeroMesa { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        public int Estado { get; set; } // 1 = Disponible, 2 = Reservada

        [Required(ErrorMessage = "La capacidad es requerida")]
        [Display(Name = "Capacidad (personas)")]
        public int Capacidad { get; set; }

        [Required(ErrorMessage = "La sección es requerida")]
        public string Seccion { get; set; }

        [Required(ErrorMessage = "El precio por persona es requerido")]
        [Display(Name = "Precio por persona")]
        [Column(TypeName = "Money")]
        public decimal PrecioPorPersona { get; set; }

        // Campos de reserva (NULL cuando la mesa está disponible)
        [Display(Name = "Identificación del cliente")]
        public string? IdentificacionCliente { get; set; }

        [Display(Name = "Nombre del cliente")]
        public string? NombreCliente { get; set; }

        [Display(Name = "Fecha de la reserva")]
        [DataType(DataType.Date)]
        public DateTime? FechaReserva { get; set; }

        [Display(Name = "Cantidad de comensales")]
        public int? CantidadComensales { get; set; }

        [Display(Name = "Depósito de garantía")]
        [Column(TypeName = "Money")]
        public decimal? DepositoDeGarantia { get; set; }
    }
}