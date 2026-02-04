using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace CMCS_PartOne.Models
{
    public class Files
    {
        [Key]
        public int FileID { get; set; }

        public string FileName { get; set; }

        public byte[] Data { get; set; }       

        public long Length { get; set; }
        
        public string contentType { get; set; }

    }
}
