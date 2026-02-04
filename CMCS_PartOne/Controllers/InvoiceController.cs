using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CMCS_PartOne.Models;
using CMCS_PartOne.Services;
using Microsoft.EntityFrameworkCore;
using CMCS_PartOne.Areas.Identity.Data;

namespace CMCS_PartOne.Controllers
{
    public class InvoiceController : Controller
    {
        //calling the invoice service
        private readonly InvoiceService _invoiceService;

        private readonly ApplicationDbContext _context;

        public InvoiceController(InvoiceService invoiceService, ApplicationDbContext applicationDbConext)
        {
            _invoiceService = invoiceService;
            _context = applicationDbConext;
        }

        // GET: Invoices/GenerateInvoice
        public IActionResult GenerateInvoice()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GenerateInvoicePost()
        {
            //fetching approved claims from db
            var approvedClaims = GetApprovedClaims(); 

            if (approvedClaims == null || !approvedClaims.Any())
            {
                return NotFound("No approved claims available");
            }

            //generating PDF
            var pdfBytes = _invoiceService.GenerateInvoicePdf(approvedClaims);

            //returning the PDF file to the user
            return File(pdfBytes, "application/pdf", "Invoice.pdf");
        }

        private List<Claim> GetApprovedClaims()
        {
            //fetching claims where their status is approved
            return _context.Claims.Where(c => c.ClaimStatus == "Approved").ToList();
        }
    }

}
