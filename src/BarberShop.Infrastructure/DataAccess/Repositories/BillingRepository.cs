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

    public async Task<FilteredBillings> Filter(FilterBillingsRequest request)
    {
        var query = _dbContext.Billings
            .AsNoTracking()
            .Where(b => b.UserId == request.UserId);

        if (request.StartDate.HasValue)
            query = query.Where(b => b.Date >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(b => b.Date <= request.EndDate.Value);

        if (request.Status.HasValue)
            query = query.Where(b => b.Status == request.Status.Value);

        if (request.PaymentMethod.HasValue)
            query = query.Where(b => b.PaymentMethod == request.PaymentMethod.Value);

        if (!string.IsNullOrWhiteSpace(request.CustomerName))
            query = query.Where(b => EF.Functions.Like(b.CustomerName, $"%{request.CustomerName}%"));

        if (!string.IsNullOrWhiteSpace(request.BarberName))
            query = query.Where(b => EF.Functions.Like(b.BarberName, $"%{request.BarberName}%"));

        if (!string.IsNullOrWhiteSpace(request.ServiceName))
            query = query.Where(b => EF.Functions.Like(b.ServiceName, $"%{request.ServiceName}%"));

        var count = await query.CountAsync();

        query = ApplyOrdering(query, request.SortBy, request.OrderAscending);

        var billings = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new FilteredBillings
        {
            Count = count,
            Billings = billings
        };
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

    private static IQueryable<Billing> ApplyOrdering(IQueryable<Billing> query, string sortBy, bool orderAscending)
    {
        return (sortBy, orderAscending) switch
        {
            ("id", true) => query.OrderBy(b => b.Id),
            ("id", false) => query.OrderByDescending(b => b.Id),
            ("date", true) => query.OrderBy(b => b.Date).ThenBy(b => b.Id),
            ("date", false) => query.OrderByDescending(b => b.Date).ThenByDescending(b => b.Id),
            ("barbername", true) => query.OrderBy(b => b.BarberName).ThenBy(b => b.Id),
            ("barbername", false) => query.OrderByDescending(b => b.BarberName).ThenByDescending(b => b.Id),
            ("customername", true) => query.OrderBy(b => b.CustomerName).ThenBy(b => b.Id),
            ("customername", false) => query.OrderByDescending(b => b.CustomerName).ThenByDescending(b => b.Id),
            ("servicename", true) => query.OrderBy(b => b.ServiceName).ThenBy(b => b.Id),
            ("servicename", false) => query.OrderByDescending(b => b.ServiceName).ThenByDescending(b => b.Id),
            ("price", true) => query.OrderBy(b => b.Price).ThenBy(b => b.Id),
            ("price", false) => query.OrderByDescending(b => b.Price).ThenByDescending(b => b.Id),
            ("paymentmethod", true) => query.OrderBy(b => b.PaymentMethod).ThenBy(b => b.Id),
            ("paymentmethod", false) => query.OrderByDescending(b => b.PaymentMethod).ThenByDescending(b => b.Id),
            ("status", true) => query.OrderBy(b => b.Status).ThenBy(b => b.Id),
            ("status", false) => query.OrderByDescending(b => b.Status).ThenByDescending(b => b.Id),
            ("createdat", true) => query.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id),
            ("createdat", false) => query.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id),
            ("updatedat", true) => query.OrderBy(b => b.UpdatedAt).ThenBy(b => b.Id),
            ("updatedat", false) => query.OrderByDescending(b => b.UpdatedAt).ThenByDescending(b => b.Id),
            _ => query.OrderByDescending(b => b.Id)
        };
    }
}
