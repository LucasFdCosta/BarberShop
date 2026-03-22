using BarberShop.Application.UseCases.Users.Update;
using BarberShop.Communication.Requests;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using CommomTestUtilities.Factories.Entities;
using Moq;
using Shouldly;

namespace UseCases.Tests.Users.Update
{
    public class UpdateUserUseCaseTest
    {
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly Mock<IUserReadOnlyRepository> _readOnlyRepoMock;
        private readonly Mock<IUserUpdateOnlyRepository> _updateOnlyRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UpdateUserUseCase _useCase;

        public UpdateUserUseCaseTest()
        {
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);
            _readOnlyRepoMock = new Mock<IUserReadOnlyRepository>(MockBehavior.Strict);
            _updateOnlyRepoMock = new Mock<IUserUpdateOnlyRepository>(MockBehavior.Strict);
            _unitOfWorkMock = new Mock<IUnitOfWork>(MockBehavior.Strict);

            _useCase = new UpdateUserUseCase(
                _loggedUserMock.Object,
                _readOnlyRepoMock.Object,
                _updateOnlyRepoMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task Success_Should_Update_User_When_Email_Is_Unchanged()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = new RequestUpdateUserJson
            {
                Name = "Updated Name",
                Email = loggedUser.Email
            };

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _updateOnlyRepoMock.Setup(r => r.GetById(loggedUser.Id)).ReturnsAsync(loggedUser);
            _updateOnlyRepoMock.Setup(r => r.Update(It.Is<User>(u =>
                u.Id == loggedUser.Id &&
                u.Name == request.Name &&
                u.Email == request.Email))).Verifiable();
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _useCase.Execute(request);

            // Assert
            await act.ShouldNotThrowAsync();
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Never);
            _updateOnlyRepoMock.Verify(r => r.GetById(loggedUser.Id), Times.Once);
            _updateOnlyRepoMock.Verify(r => r.Update(It.Is<User>(u =>
                u.Id == loggedUser.Id &&
                u.Name == request.Name &&
                u.Email == request.Email)), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task Success_Should_Update_User_When_Email_Is_Changed_And_Available()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = new RequestUpdateUserJson
            {
                Name = "Updated Name",
                Email = "updated@email.com"
            };

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _readOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);
            _updateOnlyRepoMock.Setup(r => r.GetById(loggedUser.Id)).ReturnsAsync(loggedUser);
            _updateOnlyRepoMock.Setup(r => r.Update(It.Is<User>(u =>
                u.Id == loggedUser.Id &&
                u.Name == request.Name &&
                u.Email == request.Email))).Verifiable();
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _useCase.Execute(request);

            // Assert
            await act.ShouldNotThrowAsync();
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(request.Email), Times.Once);
            _updateOnlyRepoMock.Verify(r => r.GetById(loggedUser.Id), Times.Once);
            _updateOnlyRepoMock.Verify(r => r.Update(It.Is<User>(u =>
                u.Id == loggedUser.Id &&
                u.Name == request.Name &&
                u.Email == request.Email)), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task Error_Empty_Name(string name)
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = new RequestUpdateUserJson
            {
                Name = name,
                Email = loggedUser.Email
            };

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.NAME_REQUIRED);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Never);
            _updateOnlyRepoMock.Verify(r => r.GetById(It.IsAny<long>()), Times.Never);
            _updateOnlyRepoMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task Error_Empty_Email(string email)
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = new RequestUpdateUserJson
            {
                Name = "Updated Name",
                Email = email
            };

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _readOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.EMAIL_REQUIRED);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(request.Email), Times.Once);
            _updateOnlyRepoMock.Verify(r => r.GetById(It.IsAny<long>()), Times.Never);
            _updateOnlyRepoMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Email()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = new RequestUpdateUserJson
            {
                Name = "Updated Name",
                Email = "invalid-email"
            };

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _readOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.INVALID_EMAIL);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(request.Email), Times.Once);
            _updateOnlyRepoMock.Verify(r => r.GetById(It.IsAny<long>()), Times.Never);
            _updateOnlyRepoMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Email_Already_Registered()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = new RequestUpdateUserJson
            {
                Name = "Updated Name",
                Email = "registered@email.com"
            };

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _readOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(true);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.EMAIL_ALREADY_REGISTERED);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(request.Email), Times.Once);
            _updateOnlyRepoMock.Verify(r => r.GetById(It.IsAny<long>()), Times.Never);
            _updateOnlyRepoMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Should_Propagate_When_Commit_Fails()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var request = new RequestUpdateUserJson
            {
                Name = "Updated Name",
                Email = loggedUser.Email
            };
            var expectedException = new InvalidOperationException("commit failed");

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _updateOnlyRepoMock.Setup(r => r.GetById(loggedUser.Id)).ReturnsAsync(loggedUser);
            _updateOnlyRepoMock.Setup(r => r.Update(It.Is<User>(u =>
                u.Id == loggedUser.Id &&
                u.Name == request.Name &&
                u.Email == request.Email))).Verifiable();
            _unitOfWorkMock.Setup(u => u.Commit()).ThrowsAsync(expectedException);

            // Act
            var exception = await Should.ThrowAsync<InvalidOperationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.ShouldBe(expectedException);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _readOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Never);
            _updateOnlyRepoMock.Verify(r => r.GetById(loggedUser.Id), Times.Once);
            _updateOnlyRepoMock.Verify(r => r.Update(It.Is<User>(u =>
                u.Id == loggedUser.Id &&
                u.Name == request.Name &&
                u.Email == request.Email)), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }
    }
}
