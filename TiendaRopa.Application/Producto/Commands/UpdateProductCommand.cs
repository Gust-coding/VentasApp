using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TiendaRopa.Application.Common.Interfaces;

namespace TiendaRopa.Application.Producto.Commands
{
    public record class UpdateProductCommand(int id): IRequest<bool> 
    {
public string? Name { get; init; }
        public string? Codigo { get; init; }
        public decimal? Price { get; init; }
        public int? Stock { get; init; }
    }

    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IDbContext _context;
        public UpdateProductCommandHandler(IDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle (UpdateProductCommand request, CancellationToken cancellation)
        {
            var entity = await _context.Productos.FirstOrDefaultAsync(p => p.Id == request.id);

            if (entity == null)
            {
                return false;
            }

            entity.Nombre = request.Name ?? entity.Nombre;
            entity.Codigo = request.Codigo ?? entity.Codigo;
            entity.Precio = request.Price ?? entity.Precio;
            entity.Stock = request.Stock ?? entity.Stock;
            await _context.SaveChangesAsync(cancellation);

            return true;
        }
    }
}
