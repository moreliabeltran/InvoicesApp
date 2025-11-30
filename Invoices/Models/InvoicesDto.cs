using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InvoicesApp.Models
{
    public class InvoicesDto
    {
        [Required]
        public string Number { get; set; } = "";
        [Required]
        public string Status { get; set; } = ""; //pagar o pendiente

        public DateOnly? IssueDate { get; set; }

        public DateOnly? DueDate { get; set; }

        //detalle de servicio
        [Required]
        public string Service { get; set; } = "";
        [Range(1,999999, ErrorMessage ="Precio unitario no es válido...!")]

        public decimal UnitPrice { get; set; }
        [Range(1, 99)]
        public int Quantity { get; set; }

        //Detalles del cliente
        [Required]
        public string ClientName { get; set; } = "";
        [Required, EmailAddress]
        public string Email { get; set; } = "";
        [Phone]
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";

    }
}
