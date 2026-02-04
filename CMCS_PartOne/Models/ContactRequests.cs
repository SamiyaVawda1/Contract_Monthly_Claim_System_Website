using System.ComponentModel.DataAnnotations;

namespace CMCS_PartOne.Models
{
    public class ContactRequests
    {
        [Key]
        public int contactRequestID {  get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Description { get; set; }

    }
}
