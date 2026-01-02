using Labb_4_School.Data;
using Labb_4_School.Models;
using Spectre.Console;

public static class StudentCourseHelper
{
    public static void SetGrade(SchoolDBContext context)
    {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[green]Set a grade for a student[/]\n");

            int studentId = AnsiConsole.Ask<int>("Enter [yellow]StudentID[/]:");
            var student = context.Students.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null)
            {
                AnsiConsole.MarkupLine("[red]Student not found![/]");
                return;
            }

            int courseId = AnsiConsole.Ask<int>("Enter [yellow]CourseID[/]:");
            var course = context.Courses.FirstOrDefault(c => c.CourseId == courseId);
            if (course == null)
            {
                AnsiConsole.MarkupLine("[red]Course not found![/]");
                return;
            }

            int teacherId = AnsiConsole.Ask<int>("Enter [yellow]TeacherID[/]:");
            var teacher = context.Employees.FirstOrDefault(e => e.EmployeeId == teacherId && e.Title == "Teacher");
            if (teacher == null)
            {
                AnsiConsole.MarkupLine("[red]Teacher not found![/]");
                return;
            }
            int grade = AnsiConsole.Ask<int>("Enter [yellow]Grade[/] (1-5):");

            using var transaction = context.Database.BeginTransaction();
            try
            {
                var studentCourse = context.StudentCourses
                    .FirstOrDefault(sc => sc.StudentId == studentId && sc.CourseId == courseId);

                if (studentCourse == null)
                {
                    studentCourse = new StudentCourse
                    {
                        StudentId = studentId,
                        CourseId = courseId,
                        Grade = grade,
                        GradedBy = teacherId,
                        GradeDate = DateOnly.FromDateTime(DateTime.Now),
                        IsActive = true
                    };
                    context.StudentCourses.Add(studentCourse);
                }
                else
                {
                    studentCourse.Grade = grade;
                    studentCourse.GradedBy = teacherId;
                    studentCourse.GradeDate = DateOnly.FromDateTime(DateTime.Now);
                    studentCourse.IsActive = true;
                }

                context.SaveChanges();
                transaction.Commit();

                AnsiConsole.MarkupLine("[green]Grade saved successfully![/]");
            }
            catch (Exception)
            {
                transaction.Rollback();
                AnsiConsole.MarkupLine("[red]Something went wrong. No changes were saved.[/]");
            }
        AnsiConsole.MarkupLine("\nPress any key to return...");
        Console.ReadKey();
    }
}
