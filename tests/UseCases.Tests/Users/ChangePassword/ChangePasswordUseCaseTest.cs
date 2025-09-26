using BarberShop.Application.UseCases.Users.ChangePassword;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Domain.Services;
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
    }
}
