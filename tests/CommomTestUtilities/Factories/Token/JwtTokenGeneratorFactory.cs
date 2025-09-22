using BarberShop.Domain.Entities;
using BarberShop.Domain.Security.Tokens;
using Moq;

namespace CommomTestUtilities.Factories.Token
{
    public class JwtTokenGeneratorFactory
    {
        public static Mock<IAccessTokenGenerator> Build()
        {
            var mock = new Mock<IAccessTokenGenerator>();

            mock.Setup(accessTokenGenerator => accessTokenGenerator.GenerateToken(It.IsAny<User>()))
                .Returns("token123");

            return mock;
        }
    }
}
