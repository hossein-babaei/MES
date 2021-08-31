using MES.Domain.Interfaces;
using MES.Domain.Interfaces.University;
using MES.Domain.Models;
using MES.Domain.Models.University;
using MES.Infra.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MES.Infra.Data.Repository.University
{
    public class CourseRepository : ICourseRepository
    {
        private ApplicationDbContext _ctx;

        public CourseRepository(ApplicationDbContext ctx)
        {
            _ctx = ctx;
        }

        public void Add(Course course)
        {
            _ctx.Courses.Add(course);
            _ctx.SaveChanges();
        }

        public IQueryable<Course> GetCourses()
        {
            return _ctx.Courses;
        }
    }
}
