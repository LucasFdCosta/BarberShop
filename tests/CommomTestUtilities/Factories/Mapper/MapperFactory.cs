using AutoMapper;
using BarberShop.Application.Mapping;

namespace CommomTestUtilities.Factories.Mapper
{
    public class MapperFactory
    {
        public static IMapper Build()
        {
            var mapper = new MapperConfiguration(config =>
            {
                config.AddProfile(new AutoMapping());
            });

            return mapper.CreateMapper();
        }
    }
}
