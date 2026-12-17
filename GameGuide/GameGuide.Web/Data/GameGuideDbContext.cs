using GameGuide.Web.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GameGuide.Web.Data
{
    public class GameGuideDbContext : IdentityDbContext<IdentityUser>
    {
        public GameGuideDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<GameCheck> GameChecks { get; set; }
    }
}