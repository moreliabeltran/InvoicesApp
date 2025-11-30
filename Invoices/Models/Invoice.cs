using Microsoft.EntityFrameworkCore;

namespace Invoices.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        public string Number { get; set; } = "";

        public string Status { get; set; } = ""; //pagar o pendiente

        public DateOnly? IssueDate { get; set; } 
        
        public DateOnly? DueDate { get; set; }

        //detalle de servicio
        public string Service { get; set; } = "";

        [Precision(16,2)]
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        
        //Detalles del cliente
        public string ClientName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
    }
}
