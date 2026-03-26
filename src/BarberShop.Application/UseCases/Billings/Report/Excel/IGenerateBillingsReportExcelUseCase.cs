namespace BarberShop.Application.UseCases.Billings.Report.Excel;

public interface IGenerateBillingsReportExcelUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
