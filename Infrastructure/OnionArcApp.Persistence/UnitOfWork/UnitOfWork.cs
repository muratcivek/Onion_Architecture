using OnionArcApp.Application.Interfaces.PersistenceContracts;
using OnionArcApp.Persistence.Context;

namespace OnionArcApp.Persistence.UnitOfWork
{
    public class UnitOfWork(AppDbContext _context) : IUnitOfWork
    {
        public async Task<bool> SaveChangesAsync()
        {
           return await _context.SaveChangesAsync() > 0;
            
        }
    }
}
