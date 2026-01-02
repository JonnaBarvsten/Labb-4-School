using Spectre.Console;
using Labb_4_School.Data;

namespace Labb_4_School
{
    internal class MenuHelper
    {
        public static void ShowMenu()
        {
            using var context = new SchoolDBContext();
            var employees = context.Employees.ToList(); 

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Main Menu[/]")
                    .AddChoices("Students", "Employees", "Courses", "View Classes", "Set Grade", "[Red]Exit[/]"));

            AnsiConsole.Clear();

            switch (choice)
            {
                case "[Red]Exit[/]":
                    AnsiConsole.MarkupLine("[yellow]Thank you for visiting![/]");
                    Environment.Exit(0);
                    break;

                case "Students":
                    StudentHelper.StudentMenu(context);
                    break;

                case "Employees":
                    EmployeeHelper.EmployeeMenu(context, employees);
                    break;

                case "Courses":
                    CourseHelper.CourseMenu(context);
                    break;
                
                case "View Classes":
                    ClassHelper.ClassMenu(context);
                    break;

                case "Set Grade":
                    StudentCourseHelper.SetGrade(context);
                    break;
            }
        }
    }
}