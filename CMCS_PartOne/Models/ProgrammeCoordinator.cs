using System.ComponentModel.DataAnnotations;

namespace CMCS_PartOne.Models
{
    public class ProgrammeCoordinator
    {
        [Key]
        public int CoordinatorID { get; set; }

        public string CoordinatorName { get; set; }

        public string CoordinatorSurname { get; set; }

        public string CoordinatorEmail { get; set; }

        public string CoordinatorPassword { get; set; }

        public string ProgramManaged {  get; set; }

        public DateTime SignUpDate { get; set; }
    }
}
