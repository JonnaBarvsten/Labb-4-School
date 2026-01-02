using System;
using System.Collections.Generic;

namespace Labb_4_School.Models;

public partial class StudentCourse
{
    public int StudentCourseId { get; set; }

    public int? Grade { get; set; }

    public DateOnly? GradeDate { get; set; }

    public int? GradedBy { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public bool IsActive { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Employee? GradedByNavigation { get; set; }

    public virtual Student Student { get; set; } = null!;
}
