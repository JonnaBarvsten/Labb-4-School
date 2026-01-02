using Labb_4_School.Data;
using Spectre.Console;
using Microsoft.EntityFrameworkCore;

namespace Labb_4_School
{
    internal class ClassHelper
    {
        public static void ClassMenu(SchoolDBContext context)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[green]Classes[/]\n");

            var classes = context.Classes
                .Include(c => c.Students)
                .ToList();

            foreach (var c in classes)
            {
                AnsiConsole.MarkupLine($"[yellow]{c.ClassId}[/] - {c.ClassName}");
            }

            AnsiConsole.MarkupLine("\nType class ID and press Enter:");

            string input = Console.ReadLine();

            if (!int.TryParse(input, out int classId))
            {
                AnsiConsole.MarkupLine("[red]You must enter a number.[/]");
                AnsiConsole.MarkupLine("Press any key to try again...");
                Console.ReadKey();
                ClassMenu(context);
                return;
            }

            var selectedClass = classes.FirstOrDefault(c => c.ClassId == classId);

            if (selectedClass == null)
            {
                AnsiConsole.MarkupLine("[red]Class not found.[/]");
                AnsiConsole.MarkupLine("Press any key to try again...");
                Console.ReadKey();
                ClassMenu(context);
                return;
            }

            AnsiConsole.Clear();
            AnsiConsole.MarkupLine($"[green]Students in {selectedClass.ClassName}[/]\n");

            if (selectedClass.Students.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No students in this class.[/]");
            }
            else
            {
                foreach (var student in selectedClass.Students)
                {
                    Console.WriteLine($"{student.FirstName} {student.LastName}");
                }
            }

            AnsiConsole.MarkupLine("\nPress any key to continue...");
            Console.ReadKey();
            AnsiConsole.Clear();
            MenuHelper.ShowMenu();
        }
    }
}