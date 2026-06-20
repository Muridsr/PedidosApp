using Microsoft.EntityFrameworkCore;
using PedidosApp.Api.Mappings;

namespace PedidosApp.Api.Contexts
{
    public class SqlServerContext: DbContext
    {
        //Método construtor
        public SqlServerContext(DbContextOptions<SqlServerContext> context)
            : base(context) 
        {
            
        }

        //Método para adicionaras classes de mapeamento do banco
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          modelBuilder.ApplyConfiguration(new PedidoMap());
        }
    }
}
