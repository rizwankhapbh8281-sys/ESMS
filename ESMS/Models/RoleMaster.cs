using System.ComponentModel.DataAnnotations;

namespace ESMS.Models
{
    public class RoleMaster : BaseEntity
    {
        [Key]
        public int role_id { get; set; }
        [Required]
        public string role_name { get; set; }
    }
}
