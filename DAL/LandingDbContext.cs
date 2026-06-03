using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Simulation17.Areas.AdminPanel.ViewModel;
using Simulation17.Models;

namespace Simulation17.DAL
{
    public class LandingDbContext : IdentityDbContext<AppUser>
    {
        public LandingDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Member> team {  get; set; }
        protected LandingDbContext()
        {
        }
    }
}
