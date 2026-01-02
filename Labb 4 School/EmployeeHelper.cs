using Labb_4_School.Data;
using Labb_4_School.Models;
using Spectre.Console;

namespace Labb_4_School
{
    internal class EmployeeHelper
    {
        public static void EmployeeMenu(SchoolDBContext context, List<Employee> employees)
        {
            AnsiConsole.Clear();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Employee Menu[/]")
                    .AddChoices("All employees", "Employees in one category", "Add new employee", "Number of teachers", "Back to main menu"));

            switch (choice)
            {
                case "All employees":
                    foreach (var employee in employees)
                    {
                        AnsiConsole.MarkupLine($"{employee.EmployeeId}. {employee.Title} - {employee.FirstName} {employee.LastName}");
                    }
                    AnsiConsole.MarkupLine("\nPress any key to continue...");
                    Console.ReadKey();
                    EmployeeMenu(context, employees);
                    break;

                case "Employees in one category":
                    var selectedCategory = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("Choose category:")
                            .AddChoices("Teacher", "Administrator", "Principal", "Counselor", "Librarian", "IT Support", "Back to menu"));

                    if (selectedCategory != "Back to menu")
                    {
                        var filtered = employees.Where(e => e.Title == selectedCategory).ToList();
                        if (!filtered.Any())
                        {

                            AnsiConsole.MarkupLine("No employees found in this category.");
                        }
                        else
                        {
                            filtered.ForEach(e => AnsiConsole.MarkupLine($"{e.FirstName} {e.LastName} - {e.Title}"));
                        }
                    }
                    AnsiConsole.MarkupLine("\nPress any key to continue...");
                    Console.ReadKey();
                    EmployeeMenu(context, employees);
                    break;

                case "Add new employee":
                    AddEmployee(context, employees);
                    EmployeeMenu(context, employees);
                    break;

                case "Number of teachers":
                    CountTeacher(employees);
                    EmployeeMenu(context, employees);
                    break;

                case "Back to main menu":
                    MenuHelper.ShowMenu();
                    break;
            }
        }

        public static void AddEmployee(SchoolDBContext context, List<Employee> employees)
        {
            string title, firstName, lastName;

            while (true)
            {
               AnsiConsole.MarkupLine("Please write a work title: ");
                title = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(title)) break;
            }

            while (true)
            {
                AnsiConsole.MarkupLine("Please write a firstname: ");
                firstName = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(firstName)) break;
            }

            while (true)
            {
                AnsiConsole.MarkupLine("Please write a lastname: ");
                lastName = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(lastName)) break;
            }

            if (context.Employees.Any(e => e.FirstName == firstName && e.LastName == lastName && e.Title == title))
            {
                AnsiConsole.MarkupLine("Employee already exists!");
                Console.ReadKey();
                return;
            }

            var newEmployee = new Employee()
            {
                Title = title,
                FirstName = firstName,
                LastName = lastName
            };

            context.Employees.Add(newEmployee);
            context.SaveChanges();
            employees.Add(newEmployee);

            AnsiConsole.MarkupLine("\nEmployee saved!");
            AnsiConsole.MarkupLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void CountTeacher(List<Employee> employees)
        {
            int teacherAmount = employees.Count(e => e.Title == "Teacher");
            Console.WriteLine($"It is {teacherAmount} people who work as teachers.");
            AnsiConsole.MarkupLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}