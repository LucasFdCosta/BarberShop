using AutoMapper;
using BarberShop.Application.UseCases.Billings.GetAll;
using BarberShop.Communication.Enums;
using BarberShop.Communication.Requests;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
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
        public async Task Success_Should_Return_Default_Paginated_Response()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var firstBilling = BillingFactory.Build(loggedUser.Id);
            var secondBilling = BillingFactory.Build(loggedUser.Id);
            FilterBillingsRequest? capturedRequest = null;

            _loggedUserMock.Setup(user => user.GetUser()).ReturnsAsync(loggedUser);
            _repoMock
                .Setup(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()))
                .Callback<FilterBillingsRequest>(request => capturedRequest = request)
                .ReturnsAsync(new FilteredBillings
                {
                    Count = 2,
                    Billings = [firstBilling, secondBilling]
                });

            // Act
            var response = await _useCase.Execute(new RequestFilterBillingsJson());

            // Assert
            response.Count.ShouldBe(2);
            response.Page.ShouldBe(1);
            response.PageSize.ShouldBe(20);
            response.TotalPages.ShouldBe(1);
            response.HasNextPage.ShouldBeFalse();
            response.HasPreviousPage.ShouldBeFalse();
            response.Billings.Count.ShouldBe(2);
            response.Billings.ShouldContain(billing => billing.Id == firstBilling.Id);
            response.Billings.ShouldContain(billing => billing.Id == secondBilling.Id);

            capturedRequest.ShouldNotBeNull();
            capturedRequest.UserId.ShouldBe(loggedUser.Id);
            capturedRequest.Page.ShouldBe(1);
            capturedRequest.PageSize.ShouldBe(20);
            capturedRequest.SortBy.ShouldBe("id");
            capturedRequest.OrderAscending.ShouldBeFalse();

            _loggedUserMock.Verify(user => user.GetUser(), Times.Once);
            _repoMock.Verify(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()), Times.Once);
        }

        [Fact]
        public async Task Success_Should_Forward_All_Filters_To_Repository_Request()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            FilterBillingsRequest? capturedRequest = null;
            var request = new RequestFilterBillingsJson
            {
                Page = 2,
                PageSize = 10,
                SortBy = "customerName",
                SortDirection = "asc",
                StartDate = new DateOnly(2026, 3, 1),
                EndDate = new DateOnly(2026, 3, 31),
                Status = BillingStatus.Paid,
                PaymentMethod = PaymentMethod.Pix,
                CustomerName = "  John  ",
                BarberName = "  Lucas ",
                ServiceName = "  Beard "
            };

            _loggedUserMock.Setup(user => user.GetUser()).ReturnsAsync(loggedUser);
            _repoMock
                .Setup(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()))
                .Callback<FilterBillingsRequest>(filter => capturedRequest = filter)
                .ReturnsAsync(new FilteredBillings
                {
                    Count = 0,
                    Billings = []
                });

            // Act
            var response = await _useCase.Execute(request);

            // Assert
            response.Count.ShouldBe(0);
            response.Page.ShouldBe(2);
            response.PageSize.ShouldBe(10);
            response.TotalPages.ShouldBe(0);
            response.HasNextPage.ShouldBeFalse();
            response.HasPreviousPage.ShouldBeTrue();
            response.Billings.ShouldBeEmpty();

            capturedRequest.ShouldNotBeNull();
            capturedRequest.UserId.ShouldBe(loggedUser.Id);
            capturedRequest.Page.ShouldBe(2);
            capturedRequest.PageSize.ShouldBe(10);
            capturedRequest.SortBy.ShouldBe("customername");
            capturedRequest.OrderAscending.ShouldBeTrue();
            capturedRequest.StartDate.ShouldBe(request.StartDate);
            capturedRequest.EndDate.ShouldBe(request.EndDate);
            capturedRequest.Status.ShouldBe(BarberShop.Domain.Enums.BillingStatus.Paid);
            capturedRequest.PaymentMethod.ShouldBe(BarberShop.Domain.Enums.PaymentMethod.Pix);
            capturedRequest.CustomerName.ShouldBe("John");
            capturedRequest.BarberName.ShouldBe("Lucas");
            capturedRequest.ServiceName.ShouldBe("Beard");
        }

        [Theory]
        [InlineData("date", "asc", "date", true)]
        [InlineData("price", "desc", "price", false)]
        public async Task Success_Should_Forward_Explicit_Sort(string sortBy, string sortDirection, string expectedSortBy, bool expectedAscending)
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            FilterBillingsRequest? capturedRequest = null;

            _loggedUserMock.Setup(user => user.GetUser()).ReturnsAsync(loggedUser);
            _repoMock
                .Setup(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()))
                .Callback<FilterBillingsRequest>(request => capturedRequest = request)
                .ReturnsAsync(new FilteredBillings());

            // Act
            await _useCase.Execute(new RequestFilterBillingsJson
            {
                SortBy = sortBy,
                SortDirection = sortDirection
            });

            // Assert
            capturedRequest.ShouldNotBeNull();
            capturedRequest.SortBy.ShouldBe(expectedSortBy);
            capturedRequest.OrderAscending.ShouldBe(expectedAscending);
        }

        [Fact]
        public async Task Success_Should_Return_Empty_Page_With_Metadata()
        {
            // Arrange
            var loggedUser = UserFactory.Build();

            _loggedUserMock.Setup(user => user.GetUser()).ReturnsAsync(loggedUser);
            _repoMock
                .Setup(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()))
                .ReturnsAsync(new FilteredBillings
                {
                    Count = 0,
                    Billings = []
                });

            // Act
            var response = await _useCase.Execute(new RequestFilterBillingsJson());

            // Assert
            response.Count.ShouldBe(0);
            response.Page.ShouldBe(1);
            response.PageSize.ShouldBe(20);
            response.TotalPages.ShouldBe(0);
            response.HasNextPage.ShouldBeFalse();
            response.HasPreviousPage.ShouldBeFalse();
            response.Billings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Success_Should_Calculate_Metadata_For_Later_Pages()
        {
            // Arrange
            var loggedUser = UserFactory.Build();
            var billing = BillingFactory.Build(loggedUser.Id);

            _loggedUserMock.Setup(user => user.GetUser()).ReturnsAsync(loggedUser);
            _repoMock
                .Setup(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()))
                .ReturnsAsync(new FilteredBillings
                {
                    Count = 41,
                    Billings = [billing]
                });

            var response = await _useCase.Execute(new RequestFilterBillingsJson
            {
                Page = 3,
                PageSize = 20
            });

            // Assert
            response.Count.ShouldBe(41);
            response.Page.ShouldBe(3);
            response.PageSize.ShouldBe(20);
            response.TotalPages.ShouldBe(3);
            response.HasNextPage.ShouldBeFalse();
            response.HasPreviousPage.ShouldBeTrue();
            response.Billings.Count.ShouldBe(1);
        }

        [Fact]
        public async Task Error_Invalid_Page()
        {
            // Arrange
            var request = new RequestFilterBillingsJson
            {
                Page = 0
            };

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(() => _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_BILLINGS_PAGE);
            _loggedUserMock.Verify(user => user.GetUser(), Times.Never);
            _repoMock.Verify(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Page_Size()
        {
            // Arrange
            var request = new RequestFilterBillingsJson
            {
                PageSize = 51
            };

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(() => _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_BILLINGS_PAGE_SIZE);
            _loggedUserMock.Verify(user => user.GetUser(), Times.Never);
            _repoMock.Verify(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()), Times.Never);
        }

        [Fact]
        public async Task Error_Unsupported_Sort_By()
        {
            // Arrange
            var request = new RequestFilterBillingsJson
            {
                SortBy = "invalidField"
            };

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(() => _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_BILLINGS_SORT_BY);
            _loggedUserMock.Verify(user => user.GetUser(), Times.Never);
            _repoMock.Verify(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()), Times.Never);
        }

        [Fact]
        public async Task Error_Unsupported_Sort_Direction()
        {
            // Arrange
            var request = new RequestFilterBillingsJson
            {
                SortDirection = "sideways"
            };

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(() => _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_BILLINGS_SORT_DIRECTION);
            _loggedUserMock.Verify(user => user.GetUser(), Times.Never);
            _repoMock.Verify(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Status()
        {
            // Arrange
            var request = new RequestFilterBillingsJson
            {
                Status = (BillingStatus)999
            };

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(() => _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_STATUS);
            _loggedUserMock.Verify(user => user.GetUser(), Times.Never);
            _repoMock.Verify(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Payment_Method()
        {
            // Arrange
            var request = new RequestFilterBillingsJson
            {
                PaymentMethod = (PaymentMethod)999
            };

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(() => _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_PAYMENT_METHOD);
            _loggedUserMock.Verify(user => user.GetUser(), Times.Never);
            _repoMock.Verify(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()), Times.Never);
        }

        [Fact]
        public async Task Error_Invalid_Date_Range()
        {
            // Arrange
            var request = new RequestFilterBillingsJson
            {
                StartDate = new DateOnly(2026, 3, 31),
                EndDate = new DateOnly(2026, 3, 1)
            };

            // Act
            var exception = await Should.ThrowAsync<ErrorOnValidationException>(() => _useCase.Execute(request));

            // Assert
            exception.GetErrors().ShouldContain(ResourceErrorMessages.INVALID_BILLINGS_DATE_RANGE);
            _loggedUserMock.Verify(user => user.GetUser(), Times.Never);
            _repoMock.Verify(repo => repo.Filter(It.IsAny<FilterBillingsRequest>()), Times.Never);
        }
    }
}
