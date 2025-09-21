using System.ComponentModel.DataAnnotations;

namespace ESMS.Models
{
    public class CountryMaster:BaseEntity
    {
        [Key]
        public int country_id { get; set; }
        [Required]
        public string country_name { get; set; }
    }
}
