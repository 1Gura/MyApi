using Mapster;
using MyApi.Models;
using MyApi.Dto;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, UserDto>();
        config.NewConfig<Spending, SpendingDto>();
    }
}
