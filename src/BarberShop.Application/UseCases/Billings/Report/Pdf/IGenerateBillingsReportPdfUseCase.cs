namespace BarberShop.Application.UseCases.Billings.Report.Pdf;

interface IGenerateBillingsReportPdfUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
