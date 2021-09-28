using AutoMapper;
using MES.Application.ViewModels;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Commands.University;

namespace MES.Application.AutoMapper
{
    public class ViewModelToDomainProfile : Profile
    {
        public ViewModelToDomainProfile()
        {
            CreateMap<CourseViewModel, CreateCourseCommand>()
                .ConstructUsing(c => new CreateCourseCommand(c.Name, c.Description, c.ImageUrl));

            CreateMap<SystemLanguageViewModel, CreateSystemLanguageCommand>()
                .ConstructUsing(c => new CreateSystemLanguageCommand(c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));

            CreateMap<SystemTranslateViewModel, CreateSystemTranslateCommand>()
                .ConstructUsing(c => new CreateSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));

            CreateMap<SystemTranslateViewModel, EditSystemTranslateCommand>()
                .ConstructUsing(c => new EditSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));
        }
    }
}
