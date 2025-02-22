using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories.ServiceRequests;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.Infrastructure.DataAccess.Repositories;

internal class ServiceRequestRepository : IServiceRequestReadOnlyRepository, IServiceRequestWriteOnlyRepository, IServiceRequestUpdateOnlyRepository
{
    private readonly BarberShopDbContext _dbContext;

    public ServiceRequestRepository(BarberShopDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    async Task<ServiceRequest?> IServiceRequestReadOnlyRepository.GetById(long id)
    {
        return await _dbContext.ServiceRequests.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }

    async Task<ServiceRequest?> IServiceRequestUpdateOnlyRepository.GetById(long id)
    {
        return await _dbContext.ServiceRequests.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<ServiceRequest>> GetAll()
    {
        return await _dbContext.ServiceRequests.AsNoTracking().ToListAsync();
    }

    public async Task Add(ServiceRequest serviceRequest)
    {
        await _dbContext.ServiceRequests.AddAsync(serviceRequest);
    }

    public void Update(ServiceRequest expense) => _dbContext.ServiceRequests.Update(expense);

    public async Task Delete(long id)
    {
        var serviceRequest = await _dbContext.ServiceRequests.FindAsync(id);

        _dbContext.ServiceRequests.Remove(serviceRequest!);
    }
}
