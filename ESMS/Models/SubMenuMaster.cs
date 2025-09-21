using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESMS.Models
{
    public class SubMenuMaster:BaseEntity
    {
        [Key]
        public int SubMuenu_id { get; set; }

        [Required]
        public string SubMuenu_Name { get; set; }

        public int Menu_id { get; set; }
        [ForeignKey("Menu_id")]
        public virtual MenuMaster MenuMaster { get; set; }
    }
}
