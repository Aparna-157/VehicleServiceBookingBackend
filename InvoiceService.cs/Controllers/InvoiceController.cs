using InvoiceService.cs.Data;
using InvoiceService.cs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceService.cs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {

        private readonly InvoiceDbContext _context;

        public InvoiceController(InvoiceDbContext context)
        {
            _context = context;
        }

        // ✅ Create Invoice
        [HttpPost]
        public IActionResult CreateInvoice([FromBody] Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetInvoiceById), new { id = invoice.InvoiceId }, invoice);
        }

        // ✅ Get Invoice by ID
        [HttpGet("{id}")]
        public IActionResult GetInvoiceById(int id)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice == null) return NotFound();
            return Ok(invoice);
        }

        // ✅ Get All Invoices
        [HttpGet]
        public IActionResult GetAllInvoices()
        {
            return Ok(_context.Invoices.ToList());
        }

    }
}
