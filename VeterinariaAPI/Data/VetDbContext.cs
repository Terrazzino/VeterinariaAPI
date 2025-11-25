using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Data
{
    public class VetDbContext : DbContext
    {
        public VetDbContext(DbContextOptions<VetDbContext> opts) : base(opts) { }

        public DbSet<TurnoVet> Turnos { get; set; }
    }
}
