using APIDESAFIOCAIXA.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIDESAFIOCAIXA.Data
{
    public class ProdutosBancariosMap : IEntityTypeConfiguration<ProdutosBancarios>
    {
        public void Configure(EntityTypeBuilder<ProdutosBancarios> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(50);
            builder.Property(x => x.TaxaJurosAnual).IsRequired();
            builder.Property(x => x.PrazoMaximoMeses).IsRequired();

        }
    }

}
