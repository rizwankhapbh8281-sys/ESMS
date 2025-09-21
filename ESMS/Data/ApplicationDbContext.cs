using ESMS.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ESMS.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<CountryMaster>countryMasters { get; set; }
        public DbSet<StateMaster> stateMasters { get; set; }
        public DbSet<RoleMaster> roleMasters { get; set; }
        public DbSet<CityMaster> cityMasters { get; set; }
        public DbSet<MenuMaster> MenuMasters { get; set; }
        public DbSet<SubMenuMaster> SubMenuMasters { get; set; }
    }
}