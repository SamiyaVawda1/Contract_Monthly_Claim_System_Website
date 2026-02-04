using System.ComponentModel.DataAnnotations;

namespace CMCS_PartOne.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceID { get; set; }
        public DateTime GeneratedDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string LecturerName { get; set; }
        public List<int> ClaimIds { get; set; }
        public string Status { get; set; } // e.g Pending, Paid
    }
}
