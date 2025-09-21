using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESMS.Models
{
    public class StateMaster : BaseEntity
    {
        [Key]
        public int state_id { get; set; }
        [Required]
        public string state_name { get; set; }
        public int country_id { get; set; }
        [ForeignKey("country_id")]
        public virtual CountryMaster CountryMaster { get; set; } 
    }
}
