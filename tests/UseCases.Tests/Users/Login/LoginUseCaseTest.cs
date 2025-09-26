using BarberShop.Application.UseCases.Users.Login;
using BarberShop.Communication.Requests;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Domain.Security.Tokens;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using CommomTestUtilities.Factories.Entities;
using CommomTestUtilities.Factories.Requests;
using CommomTestUtilities.Factories.Token;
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
            _passwordEncrypterMock = new Mock<IPasswordEncrypter>(MockBehavior.Strict);
            _userReadOnlyRepoMock = new Mock<IUserReadOnlyRepository>(MockBehavior.Strict);
            _accessTokenGeneratorMock = JwtTokenGeneratorFactory.Build();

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
            var request = RequestLoginJsonFactory.Build();

            var user = new User
            {
                Name = "Test User",
                Email = request.Email,
                Password = "encryptedPassword"
            };

            _userReadOnlyRepoMock.Setup(r => r.GetUserByEmail(request.Email)).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, user.Password)).Returns(true);

            // Act
            var response = await _useCase.Execute(request);

            // Assert
            response.ShouldNotBeNull();
            response.Name.ShouldBe(user.Name);
            response.Token.ShouldNotBeNullOrWhiteSpace();
            _userReadOnlyRepoMock.Verify(r => r.GetUserByEmail(request.Email), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Verify(request.Password, user.Password), Times.Once);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task Error_User_Not_Found()
        {
            // Arrange
            var request = RequestLoginJsonFactory.Build();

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
            var request = RequestLoginJsonFactory.Build();
            var user = UserFactory.Build();

            _userReadOnlyRepoMock.Setup(r => r.GetUserByEmail(request.Email)).ReturnsAsync(user);
            _passwordEncrypterMock.Setup(p => p.Verify(request.Password, It.IsAny<string>())).Returns(false);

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
