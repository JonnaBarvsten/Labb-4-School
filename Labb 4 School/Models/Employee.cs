using System;
using System.Collections.Generic;

namespace Labb_4_School.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string Title { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public DateOnly? HireDate { get; set; }

    public int? Salary { get; set; }

    public virtual ICollection<ClassTeacher> ClassTeachers { get; set; } = new List<ClassTeacher>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}
