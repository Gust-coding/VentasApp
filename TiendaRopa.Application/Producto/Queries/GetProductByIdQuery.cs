using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiendaRopa.Application.Common.Interfaces;

namespace TiendaRopa.Application.Producto.Queries
{
    public record GetProductByIdQuery(int Id): IRequest<ProductoDto>
    {

    }

    public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, ProductoDto>
    {
        private readonly IDbContext _context;

        public GetProductByIdQueryHandler(IDbContext context)
        {
            _context = context;
        }

        public async Task<ProductoDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _context.Productos
                .Where(p => p.Id == request.Id)
                .Select(p => new ProductoDto
                {
                    Id = p.Id,
                    Codigo = p.Codigo,
                    Nombre = p.Nombre,
                    Precio = p.Precio,
                    Stock = p.Stock
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
                throw new KeyNotFoundException($"No existe el producto con ID {request.Id}");

            return product;
        }
    }
}
