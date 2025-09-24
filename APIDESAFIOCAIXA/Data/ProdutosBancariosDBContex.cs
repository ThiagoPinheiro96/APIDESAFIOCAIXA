using APIDESAFIOCAIXA.Models;
using Microsoft.EntityFrameworkCore;

namespace APIDESAFIOCAIXA.Data
{
    public class ProdutosBancariosDBContex : DbContext
    {
        public ProdutosBancariosDBContex(DbContextOptions<ProdutosBancariosDBContex> options)
            : base(options)
        {
        }
        
        public DbSet<ProdutosBancarios> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ProdutosBancariosMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}
