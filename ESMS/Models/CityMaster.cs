using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESMS.Models
{
    public class CityMaster : BaseEntity
    {
        [Key]
        public int city_id { get; set; }

        [Required]
        public string city_name { get; set; }

        public int state_id { get; set; }
        [ForeignKey("state_id")]
        public virtual StateMaster StateMaster { get; set; }
    }
}
