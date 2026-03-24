using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XpressLearn.Domain.Enums
{
    public enum UserRole
    {
        Student = 0,
        Instructor = 1,
        Admin = 2
    }

    public enum CourseStatus
    {
        Draft = 0,
        Published = 1,
        Archived = 2
    }
}
