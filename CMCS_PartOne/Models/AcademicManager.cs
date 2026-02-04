using System.ComponentModel.DataAnnotations;

namespace CMCS_PartOne.Models
{
    public class AcademicManager
    {
        [Key]
        public int ManagerID { get; set; }

        public string ManagerName { get; set; }

        public string ManagerSurname { get; set; }

        public string ManagerEmail { get; set; }

        public string ManagerPassword { get; set; }

        public string DepartmentManaged { get; set; }

        public DateTime SignUpDate { get; set; }
    }
}
