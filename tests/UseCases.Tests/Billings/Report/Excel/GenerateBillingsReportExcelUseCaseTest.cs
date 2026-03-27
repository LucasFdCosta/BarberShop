using BarberShop.Application.UseCases.Billings.Report.Excel;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using CommomTestUtilities.Factories.Entities;
using Moq;
using Shouldly;

namespace UseCases.Tests.Billings.Report.Excel;

public class GenerateBillingsReportExcelUseCaseTest
{
    private readonly Mock<IBillingReadOnlyRepository> _repoMock;
    private readonly Mock<ILoggedUser> _loggedUserMock;

    private readonly GenerateBillingsReportExcelUseCase _useCase;

    public GenerateBillingsReportExcelUseCaseTest()
    {
        _repoMock = new Mock<IBillingReadOnlyRepository>(MockBehavior.Strict);
        _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);

        _useCase = new GenerateBillingsReportExcelUseCase(
            _repoMock.Object,
            _loggedUserMock.Object
        );
    }

    [Fact]
    public async Task Success()
    {
        // Arrange
        var loggedUser = UserFactory.Build();
        var billings = BillingFactory.Collection(loggedUser);

        _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
        _repoMock.Setup(repo => repo.FilterByMonth(loggedUser, It.IsAny<DateOnly>()))
            .ReturnsAsync(billings);

        // Act
        var result = await _useCase.Execute(DateOnly.FromDateTime(DateTime.Today));

        // Assert
        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task Success_Empty()
    {
        // Arrange
        var loggedUser = UserFactory.Build();

        _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
        _repoMock.Setup(repo => repo.FilterByMonth(loggedUser, It.IsAny<DateOnly>()))
            .ReturnsAsync([]);

        // Act
        var result = await _useCase.Execute(DateOnly.FromDateTime(DateTime.Today));

        // Assert
        result.ShouldBeEmpty();
    }
}
