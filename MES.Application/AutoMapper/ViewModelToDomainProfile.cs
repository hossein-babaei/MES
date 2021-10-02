using AutoMapper;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Models;

namespace MES.Application.AutoMapper
{
    public class ViewModelToDomainProfile : Profile
    {
        public ViewModelToDomainProfile()
        {
            CreateMap<SystemLanguageViewModel, CreateSystemLanguageCommand>()
                .ConstructUsing(c => new CreateSystemLanguageCommand(c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<SystemLanguageViewModel, EditSystemLanguageCommand>()
                .ConstructUsing(c => new EditSystemLanguageCommand(c.Id, c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<CreateSystemLanguageCommand, SystemLanguage>();
            CreateMap<EditSystemLanguageCommand, SystemLanguage>();

            CreateMap<SystemTranslateViewModel, CreateSystemTranslateCommand>()
                .ConstructUsing(c => new CreateSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));
            CreateMap<CreateSystemTranslateCommand, SystemTranslate>();
            CreateMap<EditSystemTranslateCommand, SystemTranslate>();

            CreateMap<CreateSystemHelpCommand, SystemHelp>();
            CreateMap<EditSystemHelpCommand, SystemHelp>();

            CreateMap<SystemTranslateViewModel, EditSystemTranslateCommand>()
                .ConstructUsing(c => new EditSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));

        }
    }
}
