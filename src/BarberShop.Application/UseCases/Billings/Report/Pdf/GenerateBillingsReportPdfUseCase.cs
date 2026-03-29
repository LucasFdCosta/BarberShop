using BarberShop.Application.UseCases.Billings.Report.Pdf.Colors;
using BarberShop.Application.UseCases.Billings.Report.Pdf.Fonts;
using BarberShop.Application.Util;
using BarberShop.Domain.Extensions;
using BarberShop.Domain.Report;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using System.Globalization;
using System.Reflection;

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

        GlobalFontSettings.FontResolver = new BillingsReportFontResolver();
    }

    public async Task<byte[]> Execute(DateOnly month)
    {
        var loggedUser = await _loggedUser.GetUser();

        var billings = await _repository.FilterByMonth(loggedUser, month);

        if (billings.Count == 0) return [];

        var document = CreateDocument(loggedUser.Name, month);
        var page = CreatePage(document);

        CreateHeaderWithProfilePictureAndName(loggedUser.Name, page);

        var totalPrice = billings.Sum(b => b.Price);
        
        CreateTotalSpentSection(page, month, totalPrice);

        foreach (var billing in billings)
        {
            var table = CreateBillingTable(page);

            var row = table.AddRow();
            row.Height = BILLING_TABLE_ROW_HEIGHT;

            AddBillingTitle(row.Cells[0], billing.ServiceName);

            AddHeaderForPrice(row.Cells[2]);

            row = table.AddRow();
            row.Height = BILLING_TABLE_ROW_HEIGHT;

            row.Cells[0].AddParagraph(billing.Date.ToString("D"));
            SetBaseStyleForBillingInformation(row.Cells[0]);
            row.Cells[0].Format.LeftIndent = 8;

            row.Cells[1].AddParagraph(billing.PaymentMethod.ToFriendlyString());
            SetBaseStyleForBillingInformation(row.Cells[1]);

            AddAmountForBilling(row.Cells[2], billing.Price);

            if (!string.IsNullOrWhiteSpace(billing.Notes))
            {
                var descriptionRow = table.AddRow();
                descriptionRow.Height = BILLING_TABLE_ROW_HEIGHT;

                descriptionRow.Cells[0].AddParagraph(billing.Notes);
                descriptionRow.Cells[0].Format.Font = new Font
                {
                    Name = FontHelper.ROBOTO_REGULAR,
                    Size = 10,
                    Color = ColorsHelper.NEUTRAL_300
                };
                descriptionRow.Cells[0].Shading.Color = ColorsHelper.NEUTRAL_100;
                descriptionRow.Cells[0].VerticalAlignment = VerticalAlignment.Center;
                descriptionRow.Cells[0].MergeRight = 1;
                descriptionRow.Cells[0].Format.LeftIndent = 8;

                row.Cells[2].MergeDown = 1;
            }

            AddWhiteSpace(table);
        }

        return RenderDocument(document);
    }

    private Document CreateDocument(string author, DateOnly month)
    {
        var document = new Document();
        document.Info.Title = $"{ResourceReportGenerationMessages.BILLINGS_FOR} {month:Y}";
        document.Info.Author = author;

        var style = document.Styles["Normal"];
        style.Font.Name = FontHelper.ROBOTO_REGULAR;

        return document;
    }

    private Section CreatePage(Document document)
    {
        var section = document.AddSection();
        section.PageSetup = document.DefaultPageSetup.Clone();

        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.LeftMargin = 35;
        section.PageSetup.RightMargin = 35;
        section.PageSetup.TopMargin = 80;
        section.PageSetup.BottomMargin = 80;

        return section;
    }

    private void CreateHeaderWithProfilePictureAndName(string name, Section page)
    {
        var table = page.AddTable();
        table.AddColumn();
        table.AddColumn("300");

        var row = table.AddRow();

        var assembly = Assembly.GetExecutingAssembly();
        var directoryName = Path.GetDirectoryName(assembly.Location);

        var filePath = Path.Combine(directoryName!, "UseCases\\Billings\\Report\\Pdf\\Logo", "barbershop-logo.png");

        row.Cells[0].AddImage(filePath);

        var interpolate = new Dictionary<string, string>
        {
            { "barberName", name }
        };

        string headerText = TemplateHelper.Interpolate(ResourceReportGenerationMessages.BILLINGS_HEADER, interpolate);

        row.Cells[1].AddParagraph(headerText.ToUpper());
        row.Cells[1].Format.Font = new Font { Name = FontHelper.BEBAS_NEUE_REGULAR, Size = 25 };
        row.Cells[1].VerticalAlignment = MigraDoc.DocumentObjectModel.Tables.VerticalAlignment.Center;
        row.Cells[1].Format.LeftIndent = 16;
    }

    private byte[] RenderDocument(Document document)
    {
        var renderer = new PdfDocumentRenderer
        {
            Document = document
        };

        renderer.RenderDocument();

        using var file = new MemoryStream();
        renderer.PdfDocument.Save(file);

        return file.ToArray();
    }

    private void CreateTotalSpentSection(Section page, DateOnly month, decimal totalPrice)
    {
        var paragraph = page.AddParagraph();
        paragraph.Format.SpaceBefore = "40";
        paragraph.Format.SpaceAfter = "40";

        paragraph.AddFormattedText(ResourceReportGenerationMessages.WEEKLY_BILLING, new Font { Name = FontHelper.ROBOTO_REGULAR, Size = 15 });

        paragraph.AddLineBreak();

        paragraph.AddFormattedText($"{totalPrice:C2}", new Font { Name = FontHelper.BEBAS_NEUE_REGULAR, Size = 50 });
    }
    
    private Table CreateBillingTable(Section page)
    {
        var table = page.AddTable();

        table.AddColumn("280").Format.Alignment = ParagraphAlignment.Left;
        table.AddColumn("140").Format.Alignment = ParagraphAlignment.Center;
        table.AddColumn("80").Format.Alignment = ParagraphAlignment.Right;

        return table;
    }

    private static void AddBillingTitle(Cell cell, string expenseTitle)
    {
        cell.AddParagraph(expenseTitle.ToUpper());
        cell.Format.Font = new Font
        {
            Name = FontHelper.BEBAS_NEUE_REGULAR,
            Size = 15,
            Color = ColorsHelper.WHITE
        };
        cell.Shading.Color = ColorsHelper.DARK_MOSS_GREEN;
        cell.VerticalAlignment = VerticalAlignment.Center;
        cell.MergeRight = 1;
        cell.Format.LeftIndent = 8;
    }

    private static void AddHeaderForPrice(Cell cell)
    {
        cell.AddParagraph(ResourceReportGenerationMessages.VALUE);
        cell.Format.Font = new Font
        {
            Name = FontHelper.BEBAS_NEUE_REGULAR,
            Size = 15,
            Color = ColorsHelper.WHITE
        };
        cell.Shading.Color = ColorsHelper.MOSS_GREEN;
        cell.VerticalAlignment = VerticalAlignment.Center;
    }

    private static void SetBaseStyleForBillingInformation(Cell cell)
    {
        cell.Format.Font = new Font
        {
            Name = FontHelper.ROBOTO_REGULAR,
            Size = 12,
            Color = ColorsHelper.BLACK
        };
        cell.Shading.Color = ColorsHelper.NEUTRAL_200;
        cell.VerticalAlignment = VerticalAlignment.Center;
    }

    private static void AddAmountForBilling(Cell cell, decimal expenseAmount)
    {
        cell.AddParagraph($"{expenseAmount:C2}");
        cell.Format.Font = new Font
        {
            Name = FontHelper.ROBOTO_REGULAR,
            Size = 14,
            Color = ColorsHelper.BLACK
        };
        cell.Shading.Color = ColorsHelper.WHITE;
        cell.VerticalAlignment = VerticalAlignment.Center;
    }

    private static void AddWhiteSpace(Table table)
    {
        var row = table.AddRow();
        row.Height = 30;
        row.Borders.Visible = false;
    }
}
