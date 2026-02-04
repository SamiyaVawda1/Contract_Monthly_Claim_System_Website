using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS_PartOne.Models
{
    public class Claim
    {
       [Key]
       public int ClaimID { get; set;}

       //identity user id (using this to associate claims with certain users)
       public string? UserId { get; set; }
       public int LecturerID {  get; set;}
       public string LecturerName { get; set; }
       public string LecturerSurname { get; set; }
       public DateOnly ClaimsPeriodStart { get; set; }
       public DateOnly ClaimsPeriodEnd { get; set; }
       public decimal HoursWorked { get; set; }
       public decimal RatePerHour { get; set; }
       public decimal TotalAmount { get; set; }
       public string DescriptionOfWork { get; set; }

       //mark this property as NotMapped so EF doesn't try to map it to the database 
       [NotMapped]
       public List<IFormFile>? SupportingDocuments { get; set; }
       public string? filePath { get; set; } //for storing path of uploaded file
       public string? fileName { get; set; }
       public string? ClaimStatus { get; set; }
    }
}
