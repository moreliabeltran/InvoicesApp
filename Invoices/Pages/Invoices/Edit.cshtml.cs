using Invoices.Models;
using Invoices.Services;
using InvoicesApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InvoicesApp.Pages.Invoices
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public InvoicesDto InvoicesDto { get; set; }=new InvoicesDto();

        public Invoice Invoice { get; set; } = new();
        public string successMessage = "";

        private readonly ApplicationDbContext context;

            public EditModel(ApplicationDbContext context)
            {
                this.context = context;
            }
            public IActionResult OnGet(int id)
            {
                var invoice = context.Invoices.Find(id);
                if (invoice == null)
                {
                    return RedirectToPage("/Invoices/Index");
                }
                Invoice = invoice;

            InvoicesDto.Number = invoice.Number;
            InvoicesDto.Status = invoice.Status;
            InvoicesDto.IssueDate = invoice.IssueDate;
            InvoicesDto.DueDate = invoice.DueDate;

            InvoicesDto.Service = invoice.Service;
            InvoicesDto.UnitPrice = invoice.UnitPrice;
            InvoicesDto.Quantity = invoice.Quantity;

            InvoicesDto.ClientName = invoice.ClientName;
            InvoicesDto.Email = invoice.Email;
            InvoicesDto.Phone = invoice.Phone;
            InvoicesDto.Address = invoice.Address;

            return Page();

            }

        public IActionResult OnPost(int id)
        {
            var invoice = context.Invoices.Find(id);
            if(invoice == null) {
                return RedirectToPage("/Invoices/Index");
        }
            Invoice = invoice;
            if(!ModelState.IsValid) {
                return Page();
        }

            InvoicesDto.Number = invoice.Number;
            InvoicesDto.Status = invoice.Status;
            InvoicesDto.IssueDate = invoice.IssueDate;
            InvoicesDto.DueDate = invoice.DueDate;

            InvoicesDto.Service = invoice.Service;
            InvoicesDto.UnitPrice = invoice.UnitPrice;
            InvoicesDto.Quantity = invoice.Quantity;

            InvoicesDto.ClientName = invoice.ClientName;
            InvoicesDto.Email = invoice.Email;
            InvoicesDto.Phone = invoice.Phone;
            InvoicesDto.Address = invoice.Address;

            context.SaveChanges();
            successMessage = "La Factura ha sido modificada con exito";

            return Page();
        }
}
