using AutoMapper;
using MES.Application.ViewModels;
using MES.Application.ViewModels.System;
using MES.Domain.Models;
using MES.Domain.Models.University;

namespace MES.Application.AutoMapper
{
    public class DomainToViewModelProfile : Profile
    {
        public DomainToViewModelProfile()
        {
            CreateMap<Course, CourseViewModel>();
            CreateMap<SystemLanguage, SystemLanguageViewModel>();
        }
    }
}
