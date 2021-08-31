using MES.Domain.Core.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace MES.Domain.Commands.University
{
    public abstract class CourseCommand : Command
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public string ImageUrl { get; protected set; }
    }
}
