using AutoMapper;
using BarberShop.Application.UseCases.Billings.GetAll;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using CommomTestUtilities.Factories.Entities;
using CommomTestUtilities.Factories.Mapper;
using Moq;
using Shouldly;

namespace UseCases.Tests.Billings.GetAll
{
    public class GetAllBillingsUseCaseTest
    {
        private readonly Mock<IBillingReadOnlyRepository> _repoMock;
        private readonly Mock<ILoggedUser> _loggedUserMock;
        private readonly IMapper _mapper;
        private readonly GetAllBillingsUseCase _useCase;

        public GetAllBillingsUseCaseTest()
        {
            _repoMock = new Mock<IBillingReadOnlyRepository>(MockBehavior.Strict);
            _loggedUserMock = new Mock<ILoggedUser>(MockBehavior.Strict);
            _mapper = MapperFactory.Build();

            _useCase = new GetAllBillingsUseCase(_repoMock.Object, _mapper, _loggedUserMock.Object);
        }

        [Fact]
        public async Task Success_Should_Return_Only_Logged_User_Billings()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var ownedFirst = BillingFactory.Build(loggedUser.Id);
            var ownedSecond = BillingFactory.Build(loggedUser.Id);
            var anotherUserBilling = BillingFactory.Build(loggedUser.Id + 1);

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(new List<BarberShop.Domain.Entities.Billing> { ownedFirst, anotherUserBilling, ownedSecond });

            // Act
            var response = await _useCase.Execute();

            // Assert
            response.Billings.Count.ShouldBe(2);
            response.Billings.ShouldContain(b => b.Id == ownedFirst.Id && b.CustomerName == ownedFirst.CustomerName && b.ServiceName == ownedFirst.ServiceName && b.Price == ownedFirst.Price);
            response.Billings.ShouldContain(b => b.Id == ownedSecond.Id && b.CustomerName == ownedSecond.CustomerName && b.ServiceName == ownedSecond.ServiceName && b.Price == ownedSecond.Price);
            response.Billings.ShouldNotContain(b => b.Id == anotherUserBilling.Id);
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.GetAll(), Times.Once);
        }

        [Fact]
        public async Task Success_Should_Return_Empty_List_When_User_Has_No_Billings()
        {
            // Arrange
            var loggedUser = UserFactory.Build();

            _loggedUserMock.Setup(u => u.GetUser()).ReturnsAsync(loggedUser);
            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(new List<BarberShop.Domain.Entities.Billing>
            {
                BillingFactory.Build(loggedUser.Id + 1)
            });

            // Act
            var response = await _useCase.Execute();

            // Assert
            response.Billings.ShouldBeEmpty();
            _loggedUserMock.Verify(u => u.GetUser(), Times.Once);
            _repoMock.Verify(r => r.GetAll(), Times.Once);
        }
    }
}
