using BarberShop.Domain.Security.Cryptography;
using Moq;

namespace CommomTestUtilities.Factories.Cryptography
{
    public class PasswordEncrypterFactory
    {
        private readonly Mock<IPasswordEncrypter> _mock;

        public PasswordEncrypterFactory()
        {
            _mock = new Mock<IPasswordEncrypter>();

            _mock.Setup(passwordEncrypter => passwordEncrypter.Encrypt(It.IsAny<string>()))
                .Returns("DBV#R&*12b1#");
        }

        public IPasswordEncrypter Build() => _mock.Object;
    }
}
