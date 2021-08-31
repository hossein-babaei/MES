using AutoMapper;
using MES.Application.ViewModels;
using MES.Domain.Commands;
using MES.Domain.Commands.University;
using System;
using System.Collections.Generic;
using System.Text;

namespace MES.Application.AutoMapper
{
    public class ViewModelToDomainProfile : Profile
    {
        public ViewModelToDomainProfile()
        {
            CreateMap<CourseViewModel, CreateCourseCommand>()
                .ConstructUsing(c => new CreateCourseCommand(c.Name, c.Description, c.ImageUrl));
        }
    }
}
