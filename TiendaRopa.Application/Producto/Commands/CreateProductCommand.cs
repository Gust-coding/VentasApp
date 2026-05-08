using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiendaRopa.Application.Common.Interfaces;
using Models = TiendaRopa.Domain.Entities;

namespace TiendaRopa.Application.Producto.Commands
{
    public record CreateProductCommand : IRequest<int>
    {
        public string Codigo { get; init; } = null!;
        public string Nombre { get; init; } = null!;
        public decimal Precio { get; init; }
        public int Stock { get; init; }
    }


    public class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, int>
    {
        private readonly IDbContext _context;
        public CreateProductCommandHandler(IDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var producto = new Models.Producto
            {
               Codigo = request.Codigo,
                Nombre = request.Nombre,
                Precio = request.Precio,
                Stock = request.Stock
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync(cancellationToken);

            return producto.Id;
        }
    }
}
