using AutoMapper;
using BarberShop.Application.UseCases.Billings.Update;
using BarberShop.Communication.Enums;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using CommomTestUtilities.Factories.Entities;
using CommomTestUtilities.Factories.Mapper;
using CommomTestUtilities.Factories.Requests;
using Moq;
using Shouldly;

namespace UseCases.Tests.Billings.Update
{
    public class UpdateBillingUseCaseTest
    {
        private readonly Mock<IBillingUpdateOnlyRepository> _repoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly IMapper _mapper;
        private readonly UpdateBillingUseCase _useCase;

        public UpdateBillingUseCaseTest()
        {
            _repoMock = new Mock<IBillingUpdateOnlyRepository>(MockBehavior.Strict);
            _unitOfWorkMock = new Mock<IUnitOfWork>(MockBehavior.Strict);
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);
            _mapper = MapperFactory.Build();

            _useCase = new UpdateBillingUseCase(
                _repoMock.Object,
                _unitOfWorkMock.Object,
                _mapper,
                _loggedUserMock.Object
            );
        }

        [Fact]
        public async Task Success_Should_Update_Billing()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = RequestBillingJsonFactory.Build();
            request.Notes = null;
            var billing = BillingFactory.Build(loggedUser.Id);
            var originalCreatedAt = billing.CreatedAt;

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetById(billing.Id)).ReturnsAsync(billing);
            _repoMock.Setup(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()));
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _useCase.Execute(billing.Id, request);

            // Assert
            await act.ShouldNotThrowAsync();
            billing.Date.ShouldBe(request.Date);
            billing.BarberName.ShouldBe(request.BarberName);
            billing.CustomerName.ShouldBe(request.CustomerName);
            billing.ServiceName.ShouldBe(request.ServiceName);
            billing.Price.ShouldBe(request.Price);
            billing.PaymentMethod.ShouldBe((BarberShop.Domain.Enums.PaymentMethod)request.PaymentMethod);
            billing.Status.ShouldBe((BarberShop.Domain.Enums.BillingStatus)request.Status);
            billing.Notes.ShouldBe(string.Empty);
            billing.CreatedAt.ShouldBe(originalCreatedAt);
            billing.UpdatedAt.ShouldNotBe(default);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.GetById(billing.Id), Times.Once);
            _repoMock.Verify(r => r.Update(It.Is<BarberShop.Domain.Entities.Billing>(b =>
                b.Id == billing.Id &&
                b.UserId == loggedUser.Id &&
                b.CreatedAt == originalCreatedAt &&
                b.BarberName == request.BarberName &&
                b.CustomerName == request.CustomerName &&
                b.ServiceName == request.ServiceName &&
                b.Notes == string.Empty)), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task Success_Should_Accept_Zero_Price_When_Status_Is_Canceled()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = RequestBillingJsonFactory.Build();
            request.Status = BillingStatus.Canceled;
            request.Price = 0;
            var billing = BillingFactory.Build(loggedUser.Id);

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetById(billing.Id)).ReturnsAsync(billing);
            _repoMock.Setup(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()));
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            await _useCase.Execute(billing.Id, request);

            // Assert
            billing.Price.ShouldBe(request.Price);
            billing.Status.ShouldBe((BarberShop.Domain.Enums.BillingStatus)request.Status);
            _repoMock.Verify(r => r.Update(It.Is<BarberShop.Domain.Entities.Billing>(b => b.Price == request.Price)), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task Error_Notes_Too_Long()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Notes = new string('a', 501);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.NOTES_MUST_CONTAIN_NO_MORE_THAN_500_CHARACTERS);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Never);
            _repoMock.Verify(r => r.GetById(It.IsAny<Guid>()), Times.Never);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Future_Date()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BILLING_MUST_NOT_BE_LATER_THAN_TODAY);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Empty_Barber_Name()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.BarberName = null!;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BARBER_NAME_REQUIRED);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Theory]
        [InlineData("A")]
        [InlineData("123456789012345678901234567890123456789012345678901234567890123456789012345678901")]
        public async Task Error_Invalid_Barber_Name_Length(string barberName)
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.BarberName = barberName;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BARBER_NAME_MUST_BE_BETWEEN_2_AND_80_CHARACTERS);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Empty_Customer_Name()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.CustomerName = null!;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CUSTOMER_NAME_REQUIRED);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Customer_Name_Too_Short()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.CustomerName = "A";

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CUSTOMER_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Customer_Name_Too_Long()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.CustomerName = new string('a', 121);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CUSTOMER_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Empty_Service_Name()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.ServiceName = null!;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.SERVICE_NAME_REQUIRED);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Service_Name_Too_Short()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.ServiceName = "A";

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.SERVICE_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Service_Name_Too_Long()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.ServiceName = new string('a', 121);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.SERVICE_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Payment_Method()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.PaymentMethod = (PaymentMethod)999;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_PAYMENT_METHOD);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Status()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Status = (BillingStatus)999;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_STATUS);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Negative_Price_When_Status_Is_Not_Canceled()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Status = BillingStatus.Paid;
            request.Price = -1;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.PRICE_MUST_BE_GREATER_THAN_OR_EQUAL_TO_ZERO);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Non_Zero_Price_When_Status_Is_Canceled()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Status = BillingStatus.Canceled;
            request.Price = -1;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CANCELED_BILLING_PRICE_MUST_BE_ZERO);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Should_Return_Multiple_Validation_Messages()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
            request.BarberName = "A";
            request.CustomerName = "A";
            request.ServiceName = "A";
            request.PaymentMethod = (PaymentMethod)999;
            request.Status = (BillingStatus)999;
            request.Price = -1;
            request.Notes = new string('a', 501);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(Guid.NewGuid(), request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BILLING_MUST_NOT_BE_LATER_THAN_TODAY);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BARBER_NAME_MUST_BE_BETWEEN_2_AND_80_CHARACTERS);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CUSTOMER_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.SERVICE_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_PAYMENT_METHOD);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_STATUS);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.NOTES_MUST_CONTAIN_NO_MORE_THAN_500_CHARACTERS);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Billing_Not_Found()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = RequestBillingJsonFactory.Build();
            var billingId = Guid.NewGuid();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetById(billingId)).ReturnsAsync((BarberShop.Domain.Entities.Billing?)null);

            // Act
            var exception = await Should.ThrowAsync<NotFoundException>(async () => await _useCase.Execute(billingId, request));

            // Assert
            exception.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.GetById(billingId), Times.Once);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Billing_From_Another_User()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = RequestBillingJsonFactory.Build();
            var billing = BillingFactory.Build(loggedUser.Id + 1);

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetById(billing.Id)).ReturnsAsync(billing);

            // Act
            var exception = await Should.ThrowAsync<NotFoundException>(async () => await _useCase.Execute(billing.Id, request));

            // Assert
            exception.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.GetById(billing.Id), Times.Once);
            _repoMock.Verify(r => r.Update(It.IsAny<BarberShop.Domain.Entities.Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }
    }
}
