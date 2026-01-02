using Labb_4_School.Data;
using Spectre.Console;
using Microsoft.EntityFrameworkCore;

namespace Labb_4_School
{
    internal class CourseHelper
    {
        public static void CourseMenu(SchoolDBContext context)
        {
            AnsiConsole.Clear();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Courses Menu[/]")
                    .AddChoices(new[] { "Active Courses", "Back to main menu" }));

            switch (choice)
            {
                case "Back to main menu":
                    MenuHelper.ShowMenu();
                    break; 

                case "Active Courses":
                    var activeCourses = context.StudentCourses
                                               .Where(sc => sc.IsActive)
                                               .Select(sc => sc.Course)
                                               .ToList();

                    AnsiConsole.MarkupLine("[yellow]All active courses:[/]");
                    foreach (var course in activeCourses)
                    {
                        AnsiConsole.MarkupLine($"ID {course.CourseId}: {course.CourseName}");
                    }

                    AnsiConsole.MarkupLine("\nPress any key to continue...");
                    Console.ReadKey();
                    AnsiConsole.Clear();
                    MenuHelper.ShowMenu();
                    break;
            }
        }
    }
}