using AssignmentEF02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentEF02.Configration
{
    internal class Course_Ins_Configration : IEntityTypeConfiguration<Course_ins>
    {
        public void Configure(EntityTypeBuilder<Course_ins> C)
        {
            C.HasKey(C => new { C.CourseId, C.InstructorId });

            C.Property(C => C.Evaluate)
             .IsRequired()
             .HasColumnType("varchar");
        }
    }
}
