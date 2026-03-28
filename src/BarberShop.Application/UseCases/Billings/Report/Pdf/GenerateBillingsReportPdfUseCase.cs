using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;

namespace BarberShop.Application.UseCases.Billings.Report.Pdf;

public class GenerateBillingsReportPdfUseCase : IGenerateBillingsReportPdfUseCase
{
    private const string CURRENCY_SYMBOL = "$";
    private const int BILLING_TABLE_ROW_HEIGHT = 25;

    private readonly IBillingReadOnlyRepository _repository;
    private readonly ILoggedUser _loggedUser;

    public GenerateBillingsReportPdfUseCase(IBillingReadOnlyRepository repository, ILoggedUser loggedUser)
    {
        _repository = repository;
        _loggedUser = loggedUser;
    }

    public async Task<byte[]> Execute(DateOnly month)
    {
        throw new NotImplementedException();
    }
}
