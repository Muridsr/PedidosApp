using MediatR;
using PedidosApp.Api.Commands;
using PedidosApp.Api.Contexts;
using PedidosApp.Api.Entities;

namespace PedidosApp.Api.Handlers
{
    public class PedidoRequestHandler (SqlServerContext context) :
        IRequestHandler<PedidoCreateCommand>,
        IRequestHandler<PedidoUpdateCommand>,
        IRequestHandler<PedidoDeleteCommand>
    {
        public async Task Handle(PedidoCreateCommand request, CancellationToken cancellationToken)
        {
            var pedido = new Pedido
            {
                NomeCliente = request.NomeCliente!,
                Valor = request.Valor,
                Observacoes = request.Observacoes!
            };
            await context.AddAsync(pedido); //Grava no banco de dados
            await context.SaveChangesAsync(); //executa no banco de dados
        }

        public async Task Handle(PedidoUpdateCommand request, CancellationToken cancellationToken)
        {
            var pedido = context.Set<Pedido>().Find(request.Id);

            if (pedido == null)
            {
                throw new ApplicationException("Pedido não encontrado");
            }

            if (!string.IsNullOrEmpty(request.NomeCliente))
                pedido.NomeCliente = request.NomeCliente;

            if (request.DataPedido.HasValue)
                pedido.DataPedido = request.DataPedido.Value;

            if (request.Valor.HasValue)
                pedido.Valor = request.Valor.Value;

            if (!string.IsNullOrEmpty(request.Observacoes))
                pedido.Observacoes = request.Observacoes;

            //Atualiza no banco de dados
            context.Update(pedido);

            await context.SaveChangesAsync(); //executa no banco de dados

        }

        public async Task Handle(PedidoDeleteCommand request, CancellationToken cancellationToken)
        {
            //buscar o pedido no banco de dados através do Id
            var pedido = await context.Set<Pedido>().FindAsync(request.Id);
            
            if (pedido == null)
            {
                throw new ApplicationException("Pedido não encontrado");
            }
            context.Remove(pedido); 
            await context.SaveChangesAsync(); 
        }
    }
}
