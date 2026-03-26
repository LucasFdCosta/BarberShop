using BarberShop.Domain.Extensions;
using BarberShop.Domain.Report;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using ClosedXML.Excel;

namespace BarberShop.Application.UseCases.Billings.Report.Excel;

public class GenerateBillingsReportExcelUseCase : IGenerateBillingsReportExcelUseCase
{
    private const string CURRENCY_SYMBOL = "$";

    private readonly IBillingReadOnlyRepository _repository;
    private readonly ILoggedUser _loggedUser;

    public GenerateBillingsReportExcelUseCase(IBillingReadOnlyRepository repository, ILoggedUser loggedUser)
    {
        _repository = repository;
        _loggedUser = loggedUser;
    }

    public async Task<byte[]> Execute(DateOnly month)
    {
        var loggedUser = await _loggedUser.GetUser();

        var billings = await _repository.FilterByMonth(loggedUser, month);

        if (billings.Count == 0) return [];
        
        using var workbook = new XLWorkbook();

        workbook.Author = loggedUser.Name;
        workbook.Style.Font.FontSize = 12;
        workbook.Style.Font.FontName = "Inter";

        var worksheet = workbook.Worksheets.Add(month.ToString("Y"));
        
        InsertHeader(worksheet);

        var row = 2;
        foreach (var billing in billings)
        {
            worksheet.Cell($"A{row}").Value = billing.ServiceName;
            worksheet.Cell($"B{row}").Value = billing.Date.ToDateTime(TimeOnly.MinValue);
            worksheet.Cell($"C{row}").Value = billing.PaymentMethod.ToFriendlyString();

            worksheet.Cell($"D{row}").Value = billing.Price;
            worksheet.Cell($"D{row}").Style.NumberFormat.Format = $"{CURRENCY_SYMBOL} #,##0.00";

            worksheet.Cell($"E{row}").Value = billing.Notes;

            row++;
        }

        worksheet.Columns().AdjustToContents();

        var file = new MemoryStream();
        workbook.SaveAs(file);

        return file.ToArray();
    }

    private void InsertHeader(IXLWorksheet worksheet)
    {
        worksheet.Cell("A1").Value = ResourceReportGenerationMessages.TITLE;
        worksheet.Cell("B1").Value = ResourceReportGenerationMessages.DATE;
        worksheet.Cell("C1").Value = ResourceReportGenerationMessages.PAYMENT_METHOD;
        worksheet.Cell("D1").Value = ResourceReportGenerationMessages.VALUE;
        worksheet.Cell("E1").Value = ResourceReportGenerationMessages.NOTES;

        worksheet.Cells("A1:E1").Style.Font.Bold = true;

        worksheet.Cells("A1:E1").Style.Fill.BackgroundColor = XLColor.FromHtml("#205858");

        worksheet.Cell("A1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        worksheet.Cell("B1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        worksheet.Cell("C1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        worksheet.Cell("D1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        worksheet.Cell("E1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
    }
}
