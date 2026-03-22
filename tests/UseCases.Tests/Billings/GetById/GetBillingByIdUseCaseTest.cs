using AutoMapper;
using BarberShop.Application.UseCases.Billings.GetById;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using CommomTestUtilities.Factories.Entities;
using CommomTestUtilities.Factories.Mapper;
using Moq;
using Shouldly;

namespace UseCases.Tests.Billings.GetById
{
    public class GetBillingByIdUseCaseTest
    {
        private readonly Mock<IBillingReadOnlyRepository> _repoMock;
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly IMapper _mapper;
        private readonly GetBillingByIdUseCase _useCase;

        public GetBillingByIdUseCaseTest()
        {
            _repoMock = new Mock<IBillingReadOnlyRepository>(MockBehavior.Strict);
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);
            _mapper = MapperFactory.Build();

            _useCase = new GetBillingByIdUseCase(_repoMock.Object, _mapper, _loggedUserMock.Object);
        }

        [Fact]
        public async Task Success_Should_Return_Billing_By_Id()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var billing = BillingFactory.Build(loggedUser.Id);

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetById(billing.Id)).ReturnsAsync(billing);

            // Act
            var response = await _useCase.Execute(billing.Id);

            // Assert
            response.Id.ShouldBe(billing.Id);
            response.Date.ShouldBe(billing.Date);
            response.BarberName.ShouldBe(billing.BarberName);
            response.CustomerName.ShouldBe(billing.CustomerName);
            response.ServiceName.ShouldBe(billing.ServiceName);
            response.Price.ShouldBe(billing.Price);
            response.PaymentMethod.ShouldBe((BarberShop.Communication.Enums.PaymentMethod)billing.PaymentMethod);
            response.Status.ShouldBe((BarberShop.Communication.Enums.BillingStatus)billing.Status);
            response.Notes.ShouldBe(billing.Notes);
            response.CreatedAt.ShouldBe(billing.CreatedAt);
            response.UpdatedAt.ShouldBe(billing.UpdatedAt);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.GetById(billing.Id), Times.Once);
        }

        [Fact]
        public async Task Error_Billing_Not_Found()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var billingId = Guid.NewGuid();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetById(billingId)).ReturnsAsync((BarberShop.Domain.Entities.Billing?)null);

            // Act
            var exception = await Should.ThrowAsync<NotFoundException>(async () => await _useCase.Execute(billingId));

            // Assert
            exception.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.GetById(billingId), Times.Once);
        }

        [Fact]
        public async Task Error_Billing_From_Another_User()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var billing = BillingFactory.Build(loggedUser.Id + 1);

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetById(billing.Id)).ReturnsAsync(billing);

            // Act
            var exception = await Should.ThrowAsync<NotFoundException>(async () => await _useCase.Execute(billing.Id));

            // Assert
            exception.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.GetById(billing.Id), Times.Once);
        }
    }
}
