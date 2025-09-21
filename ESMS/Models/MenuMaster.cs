using System.ComponentModel.DataAnnotations;

namespace ESMS.Models
{
    public class MenuMaster:BaseEntity
    {
        [Key]
        public int Menu_Id { get; set; }
        [Required]
        public string Menu_Name { get; set; }
    }
}
