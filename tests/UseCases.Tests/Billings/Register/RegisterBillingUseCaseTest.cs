using AutoMapper;
using BarberShop.Application.UseCases.Billings.Register;
using BarberShop.Communication.Enums;
using BarberShop.Domain.Entities;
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

namespace UseCases.Tests.Billings.Register
{
    public class RegisterBillingUseCaseTest
    {
        private readonly Mock<IBillingWriteOnlyRepository> _repoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly IMapper _mapper;
        private readonly RegisterBillingUseCase _useCase;

        public RegisterBillingUseCaseTest()
        {
            _repoMock = new Mock<IBillingWriteOnlyRepository>(MockBehavior.Strict);
            _unitOfWorkMock = new Mock<IUnitOfWork>(MockBehavior.Strict);
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);
            _mapper = MapperFactory.Build();

            _useCase = new RegisterBillingUseCase(
                _repoMock.Object,
                _unitOfWorkMock.Object,
                _mapper,
                _loggedUserMock.Object
            );
        }

        [Fact]
        public async Task Success_Should_Register_Billing()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Notes = null;
            var loggedUser = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock
                .Setup(r => r.Add(It.Is<Billing>(b =>
                    b.UserId == loggedUser.Id &&
                    b.BarberName == request.BarberName &&
                    b.CustomerName == request.CustomerName &&
                    b.ServiceName == request.ServiceName &&
                    b.Date == request.Date &&
                    b.Price == request.Price &&
                    b.Notes == string.Empty &&
                    b.Id != Guid.Empty &&
                    b.CreatedAt != default &&
                    b.UpdatedAt != default)))
                .Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var response = await _useCase.Execute(request);

            // Assert
            response.ShouldNotBeNull();
            response.Id.ShouldNotBe(Guid.Empty);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.Add(It.Is<Billing>(b =>
                b.UserId == loggedUser.Id &&
                b.BarberName == request.BarberName &&
                b.CustomerName == request.CustomerName &&
                b.ServiceName == request.ServiceName &&
                b.Date == request.Date &&
                b.Price == request.Price &&
                b.Notes == string.Empty &&
                b.Id == response.Id &&
                b.CreatedAt != default &&
                b.UpdatedAt != default)), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task Success_Should_Accept_Zero_Price_When_Status_Is_Canceled()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Status = BillingStatus.Canceled;
            request.Price = 0;
            var loggedUser = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.Add(It.Is<Billing>(b => b.Price == request.Price && b.Status == (BarberShop.Domain.Enums.BillingStatus)request.Status)))
                .Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var response = await _useCase.Execute(request);

            // Assert
            response.Id.ShouldNotBe(Guid.Empty);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.Add(It.Is<Billing>(b => b.Price == request.Price && b.Status == (BarberShop.Domain.Enums.BillingStatus)request.Status)), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task Error_Future_Date()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BILLING_MUST_NOT_BE_LATER_THAN_TODAY);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Never);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Empty_Barber_Name()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.BarberName = null!;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BARBER_NAME_REQUIRED);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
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
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BARBER_NAME_MUST_BE_BETWEEN_2_AND_80_CHARACTERS);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Empty_Customer_Name()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.CustomerName = null!;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CUSTOMER_NAME_REQUIRED);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Customer_Name_Too_Short()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.CustomerName = "A";

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CUSTOMER_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Customer_Name_Too_Long()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.CustomerName = new string('a', 121);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CUSTOMER_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Empty_Service_Name()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.ServiceName = null!;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.SERVICE_NAME_REQUIRED);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Service_Name_Too_Short()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.ServiceName = "A";

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.SERVICE_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Service_Name_Too_Long()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.ServiceName = new string('a', 121);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.SERVICE_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Payment_Method()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.PaymentMethod = (PaymentMethod)999;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_PAYMENT_METHOD);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Status()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Status = (BillingStatus)999;

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_STATUS);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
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
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.PRICE_MUST_BE_GREATER_THAN_OR_EQUAL_TO_ZERO);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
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
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CANCELED_BILLING_PRICE_MUST_BE_ZERO);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Notes_Too_Long()
        {
            // Arrange
            var request = RequestBillingJsonFactory.Build();
            request.Notes = new string('a', 501);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.NOTES_MUST_CONTAIN_NO_MORE_THAN_500_CHARACTERS);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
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
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BILLING_MUST_NOT_BE_LATER_THAN_TODAY);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.BARBER_NAME_MUST_BE_BETWEEN_2_AND_80_CHARACTERS);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.CUSTOMER_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.SERVICE_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_PAYMENT_METHOD);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_STATUS);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.NOTES_MUST_CONTAIN_NO_MORE_THAN_500_CHARACTERS);
            _repoMock.Verify(r => r.Add(It.IsAny<Billing>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }
    }
}
