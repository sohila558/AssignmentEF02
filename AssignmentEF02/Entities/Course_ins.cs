using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentEF02.Entities
{
    internal class Course_ins
    {
        public int InstructorId { get; set; }
        public int CourseId { get; set; }
        public string? Evaluate { get; set; }
        public Instructor Instructor { get; set; }
        public Course Course { get; set; }
    }
}
