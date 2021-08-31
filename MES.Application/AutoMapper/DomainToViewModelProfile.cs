using AutoMapper;
using MES.Application.ViewModels;
using MES.Domain.Models;
using MES.Domain.Models.University;
using System;
using System.Collections.Generic;
using System.Text;

namespace MES.Application.AutoMapper
{
    public class DomainToViewModelProfile : Profile
    {
        public DomainToViewModelProfile()
        {
            CreateMap<Course, CourseViewModel>();
        }
    }
}
