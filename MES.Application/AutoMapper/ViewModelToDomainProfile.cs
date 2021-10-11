using AutoMapper;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemColumn;
using MES.Domain.Commands.System.SystemEnum;
using MES.Domain.Commands.System.SystemEnumValue;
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
            CreateMap<SystemColumnViewModel, CreateSystemColumnCommand>()
                .ConstructUsing(c => new CreateSystemColumnCommand(c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));
            CreateMap<SystemColumnViewModel, EditSystemColumnCommand>()
                .ConstructUsing(c => new EditSystemColumnCommand(c.Id, c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));
            CreateMap<SystemColumnViewModel, DeleteSystemColumnCommand>()
                .ConstructUsing(c => new DeleteSystemColumnCommand(c.Id, c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));
            CreateMap<CreateSystemColumnCommand, SystemColumn>();
            CreateMap<EditSystemColumnCommand, SystemColumn>();
            CreateMap<DeleteSystemColumnCommand, SystemColumn>();

            CreateMap<SystemEnumViewModel, CreateSystemEnumCommand>()
                .ConstructUsing(c => new CreateSystemEnumCommand(c.Name));
            CreateMap<SystemEnumViewModel, EditSystemEnumCommand>()
                .ConstructUsing(c => new EditSystemEnumCommand(c.Id, c.Name));
            CreateMap<SystemEnumViewModel, DeleteSystemEnumCommand>()
                .ConstructUsing(c => new DeleteSystemEnumCommand(c.Id, c.Name));
            CreateMap<CreateSystemEnumCommand, SystemEnum>();
            CreateMap<EditSystemEnumCommand, SystemEnum>();
            CreateMap<DeleteSystemEnumCommand, SystemEnum>();

            CreateMap<SystemEnumValueViewModel, CreateSystemEnumValueCommand>()
                .ConstructUsing(c => new CreateSystemEnumValueCommand(c.EnumValName, c.EnumValValue, c.EnumId));
            CreateMap<SystemEnumValueViewModel, EditSystemEnumValueCommand>()
                .ConstructUsing(c => new EditSystemEnumValueCommand(c.Id, c.EnumValName, c.EnumValValue, c.EnumId));
            CreateMap<SystemEnumValueViewModel, DeleteSystemEnumValueCommand>()
                .ConstructUsing(c => new DeleteSystemEnumValueCommand(c.Id, c.EnumValName, c.EnumValValue, c.EnumId));
            CreateMap<CreateSystemEnumValueCommand, SystemEnumValue>();
            CreateMap<EditSystemEnumValueCommand, SystemEnumValue>();
            CreateMap<DeleteSystemEnumValueCommand, SystemEnumValue>();

            CreateMap<CreateSystemHelpCommand, SystemHelp>();
            CreateMap<EditSystemHelpCommand, SystemHelp>();
            CreateMap<DeleteSystemHelpCommand, SystemHelp>();

            CreateMap<SystemLanguageViewModel, CreateSystemLanguageCommand>()
                .ConstructUsing(c => new CreateSystemLanguageCommand(c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<SystemLanguageViewModel, EditSystemLanguageCommand>()
                .ConstructUsing(c => new EditSystemLanguageCommand(c.Id, c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<SystemLanguageViewModel, DeleteSystemLanguageCommand>()
                .ConstructUsing(c => new DeleteSystemLanguageCommand(c.Id, c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<CreateSystemLanguageCommand, SystemLanguage>();
            CreateMap<EditSystemLanguageCommand, SystemLanguage>();
            CreateMap<DeleteSystemLanguageCommand, SystemLanguage>();

            CreateMap<SystemTranslateViewModel, CreateSystemTranslateCommand>()
                .ConstructUsing(c => new CreateSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));
            CreateMap<CreateSystemTranslateCommand, SystemTranslate>();
            CreateMap<EditSystemTranslateCommand, SystemTranslate>();
            CreateMap<DeleteSystemTranslateCommand, SystemTranslate>();

            CreateMap<SystemTranslateViewModel, EditSystemTranslateCommand>()
                .ConstructUsing(c => new EditSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));

        }
    }
}
