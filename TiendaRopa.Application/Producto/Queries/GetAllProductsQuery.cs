using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaRopa.Application.Common.Interfaces;

namespace TiendaRopa.Application.Producto.Queries
{
    public record GetAllProductsQuery : IRequest<List<ProductoDto>>;

    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<ProductoDto>>
    {
        private readonly IDbContext _context;

        public GetAllProductsQueryHandler(IDbContext context)
        {
            _context = context;
        }
    

     public async Task<List<ProductoDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Productos
                .Select(p => new ProductoDto
                {
                    Id = p.Id,
                    Codigo = p.Codigo,
                    Nombre = p.Nombre,
                    Precio = p.Precio,
                    Stock = p.Stock
                })
                .ToListAsync(cancellationToken);
        }
    }
}
