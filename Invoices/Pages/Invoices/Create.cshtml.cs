using Invoices.Models;
using Invoices.Services;
using InvoicesApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InvoicesApp.Pages.Invoices
{
    public class CreateModel : PageModel

    {
        private readonly ApplicationDbContext context;
        [BindProperty]
        public InvoicesDto InvoicesDto { get; set; } = new();

        public CreateModel(ApplicationDbContext context)
        {
            this.context = context;
        }

        public void OnGet()
        {
        }

        public  IActionResult OnPost()
        {

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var invoice = new Invoice
            {
                Number = InvoicesDto.Number,
                Status = InvoicesDto.Status,
                IssueDate = InvoicesDto.IssueDate,
                DueDate = InvoicesDto.DueDate,

                Service = InvoicesDto.Service,
                UnitPrice = InvoicesDto.UnitPrice,
                Quantity = InvoicesDto.Quantity,

                ClientName = InvoicesDto.ClientName,
                Email = InvoicesDto.Email,
                Phone = InvoicesDto.Phone,
                Address = InvoicesDto.Address,
            };

            context.Invoices.Add(invoice);
            context.SaveChanges();

            return RedirectToPage("/Invoices/Index");
        }
    }
}
