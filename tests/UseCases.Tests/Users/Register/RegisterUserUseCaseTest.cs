using AutoMapper;
using BarberShop.Application.UseCases.Users.Register;
using BarberShop.Communication.Requests;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Domain.Security.Tokens;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using Moq;
using Shouldly;

namespace UseCases.Tests.Users.Register
{
    public class RegisterUserUseCaseTest
    {
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IPasswordEncrypter> _passwordEncrypterMock;
        private readonly Mock<IUserReadOnlyRepository> _userReadOnlyRepoMock;
        private readonly Mock<IUserWriteOnlyRepository> _userWriteOnlyRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IAccessTokenGenerator> _accessTokenGeneratorMock;
        private readonly RegisterUserUseCase _useCase;

        public RegisterUserUseCaseTest()
        {
            _mapperMock = new Mock<IMapper>();
            _passwordEncrypterMock = new Mock<IPasswordEncrypter>();
            _userReadOnlyRepoMock = new Mock<IUserReadOnlyRepository>();
            _userWriteOnlyRepoMock = new Mock<IUserWriteOnlyRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _accessTokenGeneratorMock = new Mock<IAccessTokenGenerator>();

            _useCase = new RegisterUserUseCase(
                _mapperMock.Object,
                _passwordEncrypterMock.Object,
                _userReadOnlyRepoMock.Object,
                _userWriteOnlyRepoMock.Object,
                _unitOfWorkMock.Object,
                _accessTokenGeneratorMock.Object
            );
        }

        [Fact]
        public async Task Success_Should_Register_User()
        {
            // Arrange
            var request = new RequestRegisterUserJson
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "!Aa123456"
            };

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = "encryptedPassword"
            };

            _mapperMock.Setup(m => m.Map<User>(request)).Returns(user);
            _passwordEncrypterMock.Setup(p => p.Encrypt(request.Password)).Returns("encryptedPassword");
            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);
            _userWriteOnlyRepoMock.Setup(r => r.Add(user)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);
            _accessTokenGeneratorMock.Setup(a => a.GenerateToken(user)).Returns("token123");

            // Act
            var response = await _useCase.Execute(request);

            // Assert
            response.ShouldNotBeNull();
            response.Name.ShouldBe(request.Name);
            response.Token.ShouldBe("token123");
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(request.Email), Times.Once);
            _mapperMock.Verify(m => m.Map<User>(request), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Encrypt(request.Password), Times.Once);
            _userWriteOnlyRepoMock.Verify(r => r.Add(user), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(user), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task Error_Empty_name(string name)
        {
            // Arrange
            var request = new RequestRegisterUserJson
            {
                Name = name,
                Email = "test@example.com",
                Password = "!Aa123456"
            };

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.NAME_REQUIRED);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
            _mapperMock.Verify(m => m.Map<User>(It.IsAny<RequestRegisterUserJson>()), Times.Never);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task Error_Empty_Email(string email)
        {
            // Arrange
            var request = new RequestRegisterUserJson
            {
                Name = "Test user",
                Email = email,
                Password = "!Aa123456"
            };

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.EMAIL_REQUIRED);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
            _mapperMock.Verify(m => m.Map<User>(It.IsAny<RequestRegisterUserJson>()), Times.Never);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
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
        public async Task Error_Invalid_Password(string password)
        {
            // Arrange
            var request = new RequestRegisterUserJson
            {
                Name = "Test user",
                Email = "test@example.com",
                Password = password
            };

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.INVALID_PASSWORD);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
            _mapperMock.Verify(m => m.Map<User>(It.IsAny<RequestRegisterUserJson>()), Times.Never);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Email()
        {
            // Arrange
            var request = new RequestRegisterUserJson
            {
                Name = "Test user",
                Email = "test",
                Password = "!Aa123456"
            };

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.INVALID_EMAIL);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
            _mapperMock.Verify(m => m.Map<User>(It.IsAny<RequestRegisterUserJson>()), Times.Never);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Error_Already_Registered_Email()
        {
            // Arrange
            var request = new RequestRegisterUserJson
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "!Aa123456"
            };

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(true);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.EMAIL_ALREADY_REGISTERED);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
            _mapperMock.Verify(m => m.Map<User>(It.IsAny<RequestRegisterUserJson>()), Times.Never);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }
    }
}
