using BarberShop.Application.UseCases.Users.Login;
using BarberShop.Communication.Requests;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Domain.Security.Tokens;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using Moq;
using Shouldly;

namespace UseCases.Tests.Users.Login
{
    public class LoginUseCaseTest
    {
        private readonly Mock<IPasswordEncrypter> _passwordEncrypterMock;
        private readonly Mock<IUserReadOnlyRepository> _userReadOnlyRepoMock;
        private readonly Mock<IAccessTokenGenerator> _accessTokenGeneratorMock;
        private readonly LoginUseCase _useCase;

        public LoginUseCaseTest()
        {
            _passwordEncrypterMock = new Mock<IPasswordEncrypter>();
            _userReadOnlyRepoMock = new Mock<IUserReadOnlyRepository>();
            _accessTokenGeneratorMock = new Mock<IAccessTokenGenerator>();

            _useCase = new LoginUseCase(
                _userReadOnlyRepoMock.Object,
                _passwordEncrypterMock.Object,
                _accessTokenGeneratorMock.Object
            );
        }

        [Fact]
        public async Task Success_Should_Login_User()
        {
            // Arrange
            var request = new RequestLoginJson
            {
                Email = "test@example.com",
                Password = "!Aa123456"
            };

            var user = new User
            {
                Name = "Test User",
                Email = request.Email,
                Password = "encryptedPassword"
            };

            _userReadOnlyRepoMock.Setup(r => r.GetUserByEmail(request.Email)).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, user.Password)).Returns(true);
            _accessTokenGeneratorMock.Setup(a => a.GenerateToken(user)).Returns("token123");

            // Act
            var response = await _useCase.Execute(request);

            // Assert
            response.ShouldNotBeNull();
            response.Name.ShouldBe(user.Name);
            response.Token.ShouldBe("token123");
            _userReadOnlyRepoMock.Verify(r => r.GetUserByEmail(request.Email), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(request.Password, user.Password), Times.Once);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(user), Times.Once);
        }

        [Fact]
        public async Task Error_User_Not_Found()
        {
            // Arrange
            var request = new RequestLoginJson
            {
                Email = "test@example.com"
            };

            _userReadOnlyRepoMock.Setup(r => r.GetUserByEmail(It.IsAny<string>())).ReturnsAsync((User?)null);

            // Act
            var exception = await Should.ThrowAsync<InvalidLoginException>(async () => 
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.INVALID_LOGIN_CREDENTIALS);
            _userReadOnlyRepoMock.Verify(r => r.GetUserByEmail(request.Email), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Error_Wrong_Password()
        {
            // Arrange
            var request = new RequestLoginJson
            {
                Email = "test@example.com",
                Password = "!Aa123456"
            };

            var user = new User
            {
                Name = "Test User",
                Email = request.Email,
                Password = "encryptedPassword"
            };

            _userReadOnlyRepoMock.Setup(r => r.GetUserByEmail(request.Email)).ReturnsAsync(user);

            // Act
            var exception = await Should.ThrowAsync<InvalidLoginException>(async () => 
                await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.INVALID_LOGIN_CREDENTIALS);
            _userReadOnlyRepoMock.Verify(r => r.GetUserByEmail(request.Email), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }
    }
}
