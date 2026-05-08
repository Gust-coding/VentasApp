using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiendaRopa.Application.Common.Interfaces;

namespace TiendaRopa.Application.Producto.Commands
{
    public record class DeleteProductCommand(int id): IRequest<bool>;
    
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IDbContext _context;
        public DeleteProductCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellation)
        {
            var entity = await _context.Productos.FirstOrDefaultAsync(p => p.Id == request.id, cancellation);
            if (entity == null)
            {
                return false;
            }
            _context.Productos.Remove(entity);
            await _context.SaveChangesAsync(cancellation);
            return true;
        }
    }

}
