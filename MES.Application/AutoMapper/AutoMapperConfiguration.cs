using AutoMapper;

namespace MES.Application.AutoMapper
{
    public class AutoMapperConfiguration
    {
        public static MapperConfiguration RegisterMappings()
        {
            return new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new ViewModelToCommandProfile());
                cfg.AddProfile(new DomainToViewModelProfile());
                cfg.AddProfile(new ViewToCommandProfile());
                cfg.AddProfile(new CommandToViewModelProfile());
                cfg.AddProfile(new CommandToDomainProfile());
                cfg.AddProfile(new ViewModelToViewModelProfile());
                cfg.AddProfile(new ViewToViewModelProfile());
            });
        }
    }
}
