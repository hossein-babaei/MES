using MES.Application.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace MES.Application.Interfaces
{
    public interface ICourseService
    {
        IEnumerable<CourseViewModel> GetCourses();
        void Create(CourseViewModel courseViewModel);
    }
}
