using BarberShop.Application.UseCases.Users.Delete;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Services;
using CommomTestUtilities.Factories.Entities;
using Moq;
using Shouldly;

namespace UseCases.Tests.Users.Delete
{
    public class DeleteUserUseCaseTest
    {
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly Mock<IUserWriteOnlyRepository> _userWriteOnlyRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly DeleteUserUseCase _useCase;

        public DeleteUserUseCaseTest()
        {
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);
            _userWriteOnlyRepositoryMock = new Mock<IUserWriteOnlyRepository>(MockBehavior.Strict);
            _unitOfWorkMock = new Mock<IUnitOfWork>(MockBehavior.Strict);

            _useCase = new DeleteUserUseCase(
                _loggedUserMock.Object,
                _userWriteOnlyRepositoryMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task Success_Should_Delete_User()
        {
            // Arrange
            var user = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _userWriteOnlyRepositoryMock.Setup(r => r.Delete(user)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _useCase.Execute();

            // Assert
            await act.ShouldNotThrowAsync();
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _userWriteOnlyRepositoryMock.Verify(r => r.Delete(user), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task Error_Should_Propagate_When_GetUser_Fails()
        {
            // Arrange
            var expectedException = new InvalidOperationException("logged user failed");

            _loggedUserMock.Setup(u => u.GetUser()).ThrowsAsync(expectedException);

            // Act
            var exception = await Should.ThrowAsync<InvalidOperationException>(async () =>
                await _useCase.Execute());

            // Assert
            exception.ShouldBe(expectedException);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _userWriteOnlyRepositoryMock.Verify(r => r.Delete(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Should_Propagate_When_Delete_Fails()
        {
            // Arrange
            var user = UserFactory.Build();
            var expectedException = new InvalidOperationException("delete failed");

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _userWriteOnlyRepositoryMock.Setup(r => r.Delete(user)).ThrowsAsync(expectedException);

            // Act
            var exception = await Should.ThrowAsync<InvalidOperationException>(async () =>
                await _useCase.Execute());

            // Assert
            exception.ShouldBe(expectedException);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _userWriteOnlyRepositoryMock.Verify(r => r.Delete(user), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Should_Propagate_When_Commit_Fails()
        {
            // Arrange
            var user = UserFactory.Build();
            var expectedException = new InvalidOperationException("commit failed");

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _userWriteOnlyRepositoryMock.Setup(r => r.Delete(user)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.Commit()).ThrowsAsync(expectedException);

            // Act
            var exception = await Should.ThrowAsync<InvalidOperationException>(async () =>
                await _useCase.Execute());

            // Assert
            exception.ShouldBe(expectedException);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _userWriteOnlyRepositoryMock.Verify(r => r.Delete(user), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }
    }
}
