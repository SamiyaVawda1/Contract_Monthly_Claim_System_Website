using System.ComponentModel.DataAnnotations;

namespace CMCS_PartOne.Models
{
    public class IndependentLecturer
    {
        [Key]

        public int LecturerID { get; set; }

        public string LecturerName { get; set; }

        public string LecturerSurname { get; set; }

        public string LecturerEmail { get; set; }

        public string LecturerPassword { get; set; }

        public string Department { get; set; }

        public DateTime SignUpDate { get; set; }
    }
}
