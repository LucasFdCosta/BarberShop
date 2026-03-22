using BarberShop.Application.UseCases.Billings.Delete;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using CommomTestUtilities.Factories.Entities;
using Moq;
using Shouldly;

namespace UseCases.Tests.Billings.Delete
{
    public class DeleteBillingUseCaseTest
    {
        private readonly Mock<IBillingReadOnlyRepository> _readOnlyRepoMock;
        private readonly Mock<IBillingWriteOnlyRepository> _writeOnlyRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly DeleteBillingUseCase _useCase;

        public DeleteBillingUseCaseTest()
        {
            _readOnlyRepoMock = new Mock<IBillingReadOnlyRepository>(MockBehavior.Strict);
            _writeOnlyRepoMock = new Mock<IBillingWriteOnlyRepository>(MockBehavior.Strict);
            _unitOfWorkMock = new Mock<IUnitOfWork>(MockBehavior.Strict);
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);

            _useCase = new DeleteBillingUseCase(
                _readOnlyRepoMock.Object,
                _writeOnlyRepoMock.Object,
                _unitOfWorkMock.Object,
                _loggedUserMock.Object
            );
        }

        [Fact]
        public async Task Success_Should_Delete_Billing()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var billing = BillingFactory.Build(loggedUser.Id);

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _readOnlyRepoMock.Setup(r => r.GetById(billing.Id)).ReturnsAsync(billing);
            _writeOnlyRepoMock.Setup(r => r.Delete(billing.Id)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _useCase.Execute(billing.Id);

            // Assert
            await act.ShouldNotThrowAsync();
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.GetById(billing.Id), Times.Once);
            _writeOnlyRepoMock.Verify(r => r.Delete(billing.Id), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task Error_Billing_Not_Found()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var billingId = Guid.NewGuid();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _readOnlyRepoMock.Setup(r => r.GetById(billingId)).ReturnsAsync((BarberShop.Domain.Entities.Billing?)null);

            // Act
            var exception = await Should.ThrowAsync<NotFoundException>(async () => await _useCase.Execute(billingId));

            // Assert
            exception.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.GetById(billingId), Times.Once);
            _writeOnlyRepoMock.Verify(r => r.Delete(It.IsAny<Guid>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Billing_From_Another_User()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var billing = BillingFactory.Build(loggedUser.Id + 1);

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _readOnlyRepoMock.Setup(r => r.GetById(billing.Id)).ReturnsAsync(billing);

            // Act
            var exception = await Should.ThrowAsync<NotFoundException>(async () => await _useCase.Execute(billing.Id));

            // Assert
            exception.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.GetById(billing.Id), Times.Once);
            _writeOnlyRepoMock.Verify(r => r.Delete(It.IsAny<Guid>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }
    }
}
