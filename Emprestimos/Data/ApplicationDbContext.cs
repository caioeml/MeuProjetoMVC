using Emprestimos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Emprestimos.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<EmprestimosModel> Emprestimos { get; set; }
    }
}
