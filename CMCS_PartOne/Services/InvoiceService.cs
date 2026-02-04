using CMCS_PartOne.Areas.Identity.Data;
using CMCS_PartOne.Models;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace CMCS_PartOne.Services
{
    //this service class is for the generation of invoices of approved claims
    public class InvoiceService
    {
        //using database
        private readonly ApplicationDbContext _context;

        public InvoiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Claim> GetApprovedClaims()
        {
            //fetching claims where their status is approved
            return _context.Claims.Where(c => c.ClaimStatus == "Approved").ToList();
        }

        public byte[] GenerateInvoicePdf(List<Claim> claims)
        {
            using var ms = new MemoryStream();
            var document = new iTextSharp.text.Document(); //had to import iTextSharp
            PdfWriter.GetInstance(document, ms); //to generate pdf's 
            document.Open();

            document.Add(new Paragraph("Invoice Summary")); 
            foreach (var claim in claims)
            {
                document.Add(new Paragraph($"Claim ID: {claim.ClaimID}, Amount: {claim.TotalAmount}, Date: {DateTime.UtcNow}"));
            }

            document.Close();
            return ms.ToArray();
        }

    }
}
