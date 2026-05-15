using Atividade_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Atividade_MVC.Contexts
{
    public class FenomenoDbContext : DbContext
    {
        public FenomenoDbContext(DbContextOptions<FenomenoDbContext> options) : base(options) { }

        public DbSet<MemeSupremo> Memes { get; set; }
    }
}