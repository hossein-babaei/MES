using MES.Domain.Models.University;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MES.Domain.Interfaces.University
{
    public interface ICourseRepository
    {
        IQueryable<Course> GetCourses();
        void Add(Course course);
    }
}
