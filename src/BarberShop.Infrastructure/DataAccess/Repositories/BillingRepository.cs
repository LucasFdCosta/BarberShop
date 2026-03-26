using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories.Billings;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.Infrastructure.DataAccess.Repositories;

internal class BillingRepository : IBillingReadOnlyRepository, IBillingWriteOnlyRepository, IBillingUpdateOnlyRepository
{
    private readonly BarberShopDbContext _dbContext;

    public BillingRepository(BarberShopDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    async Task<Billing?> IBillingReadOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Billings.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
    }

    async Task<Billing?> IBillingUpdateOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Billings.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Billing>> GetAll()
    {
        return await _dbContext.Billings.AsNoTracking().ToListAsync();
    }

    public async Task Add(Billing billing)
    {
        await _dbContext.Billings.AddAsync(billing);
    }

    public void Update(Billing billing) => _dbContext.Billings.Update(billing);

    public async Task Delete(Guid id)
    {
        var billing = await _dbContext.Billings.FindAsync(id);

        if (billing is not null)
            _dbContext.Billings.Remove(billing);
    }

    public async Task<List<Billing>> FilterByMonth(User user, DateOnly date)
    {
        var startDate = new DateOnly(year: date.Year, month: date.Month, day: 1);
        var daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);
        var endDate = new DateOnly(year: date.Year, month: date.Month, day: daysInMonth);

        return await _dbContext.Billings
            .AsNoTracking()
            .Where(b => b.Date >= startDate && b.Date <= endDate && b.UserId == user.Id)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.ServiceName)
            .ToListAsync();
    }
}
