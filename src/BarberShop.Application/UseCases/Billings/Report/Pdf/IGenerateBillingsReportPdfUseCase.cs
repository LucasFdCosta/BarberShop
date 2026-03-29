namespace BarberShop.Application.UseCases.Billings.Report.Pdf;

public interface IGenerateBillingsReportPdfUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
