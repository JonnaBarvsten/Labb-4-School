using Spectre.Console;
using Labb_4_School.Models;
using Labb_4_School.Data;
using Microsoft.EntityFrameworkCore;

namespace Labb_4_School
{
    internal class StudentHelper
    {
        public static void StudentMenu(SchoolDBContext context)
        {
                AnsiConsole.Clear();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[green]Students Menu[/]")
                        .AddChoices("View by Firstname", "View by Lastname", "Add Student", "Student Info", "Set Grade", "Back to Main Menu"));

                switch (choice)
                {
                    case "Back to Main Menu":
                        MenuHelper.ShowMenu();
                        break;

                    case "Add Student":
                        AddStudent(context);
                        StudentMenu(context);
                        break;

                    case "View by Firstname":
                    case "View by Lastname":
                        var orderChoice = AnsiConsole.Prompt(
                            new SelectionPrompt<string>()
                                .Title("[green]Choose order:[/]")
                                .AddChoices("Ascending", "Descending"));
                        var students = context.Students.ToList();
                        SortPrintStudents(students, choice.Contains("Firstname") ? 1 : 2, orderChoice == "Ascending" ? 1 : 2);
                        AnsiConsole.MarkupLine("\nPress any key to return...");
                        Console.ReadKey();
                        StudentMenu(context);
                        break;

                    case "Student Info":
                        StudentInfo(context);
                        StudentMenu(context);
                        break;

                    case "Set Grade":
                        StudentCourseHelper.SetGrade(context);
                        StudentMenu(context);
                        break;
                }
        }
        public static void SortPrintStudents(List<Student> students, int choice, int secondchoice)
        {
            switch (choice)
            {
                case 1:
                    switch (secondchoice)
                    {
                        case 1:
                            students = students.OrderBy(s => s.FirstName).ToList();
                            break;
                        case 2:
                            students = students.OrderByDescending(s => s.FirstName).ToList();
                            break;
                    }
                    break;

                case 2:
                    switch (secondchoice)
                    {
                        case 1:
                            students = students.OrderBy(s => s.LastName).ToList();
                            break;
                        case 2:
                            students = students.OrderByDescending(s => s.LastName).ToList();
                            break;
                    }
                    break;
            }

            foreach (var student in students)
            {
                AnsiConsole.MarkupLine($"{student.FirstName} {student.LastName}");
            }
        }

        public static void AddStudent(SchoolDBContext context)
        {
            AnsiConsole.MarkupLine("Please write a firstname: ");
            string firstName = Console.ReadLine()?.Trim();

            AnsiConsole.MarkupLine("Please write a lastname: ");
            string lastName = Console.ReadLine()?.Trim();

            AnsiConsole.MarkupLine("Please write socialnumber ********-*** : ");
            string socialNumber = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(socialNumber))
            {
                AnsiConsole.MarkupLine("Firstname, lastname and socialnumber cannot be empty.");
                return;
            }

            AnsiConsole.MarkupLine("Please choose classid: ");
            if (!int.TryParse(Console.ReadLine(), out int classId))
            {
                AnsiConsole.MarkupLine("Invalid class id.");
                return;
            }

            var selectedClass = context.Classes.FirstOrDefault(c => c.ClassId == classId);
            if (selectedClass == null)
            {
                AnsiConsole.MarkupLine($"No class found with ID {classId}.");
                return;
            }

            if (context.Students.Any(s => s.SocialNumber == socialNumber))
            {
                AnsiConsole.MarkupLine("Student already exists!");
                return;
            }

            var newStudent = new Student()
            {
                FirstName = firstName,
                LastName = lastName,
                SocialNumber = socialNumber,
                ClassId = classId
            };

            context.Students.Add(newStudent);
            context.SaveChanges();

            AnsiConsole.MarkupLine("Student saved successfully!");
        }

        public static void StudentInfo(SchoolDBContext context)
        {
            var studentList = context.Students.Include(s => s.Class)
                                              .Include(s => s.StudentCourses)
                                              .ThenInclude(sc => sc.Course)
                                              .ToList();

            foreach (var student in studentList)
            {
                AnsiConsole.MarkupLine($"{student.FirstName} {student.LastName} - {student.Class.ClassName}");
                foreach (var sc in student.StudentCourses)
                    AnsiConsole.MarkupLine($"Course: {sc.Course.CourseName}, Grade: {sc.Grade}");
                Console.WriteLine();
            }

            AnsiConsole.MarkupLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}