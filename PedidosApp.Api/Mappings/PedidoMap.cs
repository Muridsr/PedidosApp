using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidosApp.Api.Entities;

namespace PedidosApp.Api.Mappings
{
    public class PedidoMap : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.ToTable("PEDIDOS"); //Nome da Tabela

            //Chave Primária
            builder.HasKey(p => p.Id);

            //Campos
            builder.Property(p => p.Id)
                .HasColumnName("ID");
      
            builder.Property(p => p.NomeCliente)
                .HasColumnName("NOME_CLIENTE")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(p => p.DataPedido)
                .HasColumnName("DATA_PEDIDO")
                .IsRequired();

            builder.Property(p => p.Valor)
                .HasColumnName("VALOR")
                .HasColumnType("decimal(10,2)")
                .IsRequired();  

            builder.Property(p => p.Observacoes)
                .HasColumnName("OBSERVACOES")
                .HasMaxLength(250)
                .IsRequired();

        }
    }
}
