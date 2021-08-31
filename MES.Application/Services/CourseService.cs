using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces;
using MES.Application.ViewModels;
using MES.Domain.Commands;
using MES.Domain.Commands.University;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.University;
//using MES.Domain.Core.Bus;
//using MES.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MES.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;

        public CourseService(ICourseRepository courseRepository, IMediatorHandler bus, IMapper autoMapper)
        {
            _courseRepository = courseRepository;
            _bus = bus;
            _autoMapper = autoMapper;
        }

        public void Create(CourseViewModel courseViewModel)
        {
            _bus.SendCommand(_autoMapper.Map<CreateCourseCommand>(courseViewModel));
        }

        public IEnumerable<CourseViewModel> GetCourses()
        {
            return _courseRepository.GetCourses().ProjectTo<CourseViewModel>(_autoMapper.ConfigurationProvider);
        }
    }
}
