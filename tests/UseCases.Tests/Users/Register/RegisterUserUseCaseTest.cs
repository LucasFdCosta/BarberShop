using BarberShop.Application.UseCases.Users.Register;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Domain.Security.Tokens;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using CommomTestUtilities.Factories.Mapper;
using CommomTestUtilities.Factories.Requests;
using CommomTestUtilities.Factories.Token;
using Moq;
using Shouldly;

namespace UseCases.Tests.Users.Register
{
    public class RegisterUserUseCaseTest
    {
        private readonly Mock<IPasswordEncrypter> _passwordEncrypterMock;
        private readonly Mock<IUserReadOnlyRepository> _userReadOnlyRepoMock;
        private readonly Mock<IUserWriteOnlyRepository> _userWriteOnlyRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IAccessTokenGenerator> _accessTokenGeneratorMock;
        private readonly RegisterUserUseCase _useCase;

        public RegisterUserUseCaseTest()
        {
            var mapper = MapperFactory.Build();
            _passwordEncrypterMock = new Mock<IPasswordEncrypter>(MockBehavior.Strict);
            _userReadOnlyRepoMock = new Mock<IUserReadOnlyRepository>(MockBehavior.Strict);
            _userWriteOnlyRepoMock = new Mock<IUserWriteOnlyRepository>(MockBehavior.Strict);
            _unitOfWorkMock = new Mock<IUnitOfWork>(MockBehavior.Strict);
            _accessTokenGeneratorMock = JwtTokenGeneratorFactory.Build();

            _useCase = new RegisterUserUseCase(
                mapper,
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
            var request = RequestRegisterUserJsonFactory.Build();

            _passwordEncrypterMock.Setup(p => p.Encrypt(request.Password)).Returns("encryptedPassword");
            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);
            _userWriteOnlyRepoMock.Setup(r => r.Add(It.IsAny<User>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

            // Act
            var response = await _useCase.Execute(request);

            // Assert
            response.ShouldNotBeNull();
            response.Name.ShouldBe(request.Name);
            response.Token.ShouldNotBeNullOrWhiteSpace();
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(request.Email), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Encrypt(request.Password), Times.Once);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task Error_Empty_name(string name)
        {
            // Arrange
            var request = RequestRegisterUserJsonFactory.Build();
            request.Name = name;

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.NAME_REQUIRED);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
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
            var request = RequestRegisterUserJsonFactory.Build();
            request.Email = email;

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.EMAIL_REQUIRED);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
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
            var request = RequestRegisterUserJsonFactory.Build();
            request.Password = password;

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.INVALID_PASSWORD);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Email()
        {
            // Arrange
            var request = RequestRegisterUserJsonFactory.Build();
            request.Email = "test";

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(false);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.INVALID_EMAIL);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Error_Already_Registered_Email()
        {
            // Arrange
            var request = RequestRegisterUserJsonFactory.Build();

            _userReadOnlyRepoMock.Setup(r => r.IsEmailAlreadyInUse(request.Email)).ReturnsAsync(true);

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(async () => await _useCase.Execute(request));

            // Assert
            exception.GetErrors()
                .ShouldHaveSingleItem()
                .ShouldBe(ResourceErrorMessages.EMAIL_ALREADY_REGISTERED);
            _userReadOnlyRepoMock.Verify(r => r.IsEmailAlreadyInUse(It.IsAny<string>()), Times.Once);
            _passwordEncrypterMock.Verify(p => p.Encrypt(It.IsAny<string>()), Times.Never);
            _userWriteOnlyRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Commit(), Times.Never);
            _accessTokenGeneratorMock.Verify(a => a.GenerateToken(It.IsAny<User>()), Times.Never);
        }
    }
}
