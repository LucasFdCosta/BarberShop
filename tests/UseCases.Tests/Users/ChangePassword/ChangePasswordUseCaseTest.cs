using BarberShop.Application.UseCases.Users.ChangePassword;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using CommomTestUtilities.Factories.Entities;
using CommomTestUtilities.Factories.Requests;
using Moq;
using Shouldly;

namespace UseCases.Tests.Users.ChangePassword
{
    public class ChangePasswordUseCaseTest
    {
        private readonly Mock<IUserUpdateOnlyRepository> _userUpdateOnlyRepositoryMock;
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly Mock<IPasswordEncrypter> _passwordEncrypterMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly ChangePasswordUseCase _useCase;

        public ChangePasswordUseCaseTest()
        {
            _userUpdateOnlyRepositoryMock = new Mock<IUserUpdateOnlyRepository>(MockBehavior.Strict);
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);
            _passwordEncrypterMock = new Mock<IPasswordEncrypter>(MockBehavior.Strict);
            _unitOfWorkMock = new Mock<IUnitOfWork>(MockBehavior.Strict);

            _useCase = new ChangePasswordUseCase(
                _userUpdateOnlyRepositoryMock.Object,
                _loggedUserMock.Object,
                _passwordEncrypterMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task Success_Should_Change_User_Password()
        {
            // Arrange
            var request = RequestChangePasswordJsonFactory.Build();
            var user = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, user.Password)).Returns(true);
            _userUpdateOnlyRepositoryMock.Setup(r => r.GetById(user.Id)).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Encrypt(request.NewPassword)).Returns("newEncryptedPassword");
            _userUpdateOnlyRepositoryMock.Setup(r => r.Update(It.Is<User>(u => u.Password == "newEncryptedPassword"))).Verifiable();
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _useCase.Execute(request);

            // Assert
            await act.ShouldNotThrowAsync();
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(request.Password, It.IsAny<string>()), Times.Once);
            _userUpdateOnlyRepositoryMock.Verify(r => r.GetById(user.Id), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Encrypt(request.NewPassword), Times.Once);
            _userUpdateOnlyRepositoryMock.Verify(r => r.Update(It.Is<User>(u => u.Password == "newEncryptedPassword")), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }

        [Fact]
        public async Task Error_Wrong_Current_Password()
        {
            // Arrange
            var request = RequestChangePasswordJsonFactory.Build();
            var user = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, user.Password)).Returns(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.WRONG_PASSWORD);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(request.Password, user.Password), Times.Once);
            _userUpdateOnlyRepositoryMock.Verify(r => r.GetById(It.IsAny<long>()), Times.Never);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userUpdateOnlyRepositoryMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        [InlineData("123")]
        [InlineData("123456789")]
        [InlineData("12345678a")]
        [InlineData("1234567Aa")]
        [InlineData("Aabcdefgh")]
        [InlineData("Aabcdefg1")]
        public async Task Error_Invalid_New_Password(string newPassword)
        {
            // Arrange
            var request = RequestChangePasswordJsonFactory.Build();
            request.NewPassword = newPassword;

            var user = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, user.Password)).Returns(true);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.INVALID_PASSWORD);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(request.Password, user.Password), Times.Once);
            _userUpdateOnlyRepositoryMock.Verify(r => r.GetById(It.IsAny<long>()), Times.Never);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userUpdateOnlyRepositoryMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Should_Return_Both_Validation_Messages_When_Current_Password_Is_Wrong_And_New_Password_Is_Invalid()
        {
            // Arrange
            var request = RequestChangePasswordJsonFactory.Build();
            request.NewPassword = "123";

            var user = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, user.Password)).Returns(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors().Count.ShouldBe(2);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_PASSWORD);
            exception.GetErrors().ShouldContain(ResourceErrorMessages.WRONG_PASSWORD);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(request.Password, user.Password), Times.Once);
            _userUpdateOnlyRepositoryMock.Verify(r => r.GetById(It.IsAny<long>()), Times.Never);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userUpdateOnlyRepositoryMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Should_Propagate_When_GetById_Fails()
        {
            // Arrange
            var request = RequestChangePasswordJsonFactory.Build();
            var user = UserFactory.Build();
            var expectedException = new InvalidOperationException("get by id failed");

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, user.Password)).Returns(true);
            _userUpdateOnlyRepositoryMock.Setup(r => r.GetById(user.Id)).ThrowsAsync(expectedException);

            // Act
            var exception = await Should.ThrowAsync<InvalidOperationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.ShouldBe(expectedException);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(request.Password, user.Password), Times.Once);
            _userUpdateOnlyRepositoryMock.Verify(r => r.GetById(user.Id), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userUpdateOnlyRepositoryMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task Error_Should_Propagate_When_Commit_Fails()
        {
            // Arrange
            var request = RequestChangePasswordJsonFactory.Build();
            var user = UserFactory.Build();
            var currentPassword = user.Password;
            var expectedException = new InvalidOperationException("commit failed");

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, currentPassword)).Returns(true);
            _userUpdateOnlyRepositoryMock.Setup(r => r.GetById(user.Id)).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Encrypt(request.NewPassword)).Returns("newEncryptedPassword");
            _userUpdateOnlyRepositoryMock.Setup(r => r.Update(It.Is<User>(u => u.Password == "newEncryptedPassword"))).Verifiable();
            _unitOfWorkMock.Setup(u => u.Commit()).ThrowsAsync(expectedException);

            // Act
            var exception = await Should.ThrowAsync<InvalidOperationException>(async () =>
                await _useCase.Execute(request));

            // Assert
            exception.ShouldBe(expectedException);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(request.Password, currentPassword), Times.Once);
            _userUpdateOnlyRepositoryMock.Verify(r => r.GetById(user.Id), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Encrypt(request.NewPassword), Times.Once);
            _userUpdateOnlyRepositoryMock.Verify(r => r.Update(It.Is<User>(u => u.Password == "newEncryptedPassword")), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        }
    }
}
