using AutoMapper;
using BarberShop.Application.UseCases.Users.GetAll;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Services;
using CommomTestUtilities.Factories.Entities;
using CommomTestUtilities.Factories.Mapper;
using Moq;
using Shouldly;

namespace UseCases.Tests.Users.GetUser
{
    public class GetUserUseCaseTest
    {
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly IMapper _mapper;
        private readonly GetUserUseCase _useCase;

        public GetUserUseCaseTest()
        {
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);
            _mapper = MapperFactory.Build();

            _useCase = new GetUserUseCase(_loggedUserMock.Object, _mapper);
        }

        [Fact]
        public async Task Success_Should_Return_Logged_User()
        {
            // Arrange
            var user = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(user);

            // Act
            var response = await _useCase.Execute();

            // Assert
            response.ShouldNotBeNull();
            response.Name.ShouldBe(user.Name);
            response.Email.ShouldBe(user.Email);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
        }
    }
}
