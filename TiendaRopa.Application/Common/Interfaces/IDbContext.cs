using Microsoft.EntityFrameworkCore;
using TiendaRopa.Domain.Entities;
using Model = TiendaRopa.Domain.Entities;

namespace TiendaRopa.Application.Common.Interfaces
{
    public interface IDbContext
    {
        DbSet<Model.Producto> Productos { get;  }
        DbSet<Factura> Facturas { get; }
        DbSet<DetalleFactura> DetallesFactura { get; }
        DbSet<Cliente> Clientes { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
