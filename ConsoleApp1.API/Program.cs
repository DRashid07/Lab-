using ClassLibrary1.Application;
using ClassLibrary1.Domain.Entities;

namespace ConsoleApp1.API
{
    internal class Program
    {
        static IStudentService service = new StudentService();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1.Add Student 2.Add Task 3.Complete Task 4.List Tasks 5.Exit");
                
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Name: ");
                        service.AddStudent(new Student { Name = Console.ReadLine() });
                        break;
                    case "2":
                        Console.Write("Student ID: ");
                        int.TryParse(Console.ReadLine(), out int sid);
                        Console.Write("Title: ");
                        var title = Console.ReadLine();
                        Console.Write("Due Date (yyyy-mm-dd): ");
                        DateTime.TryParse(Console.ReadLine(), out DateTime due);
                        service.AddTaskToStudent(sid, new Assignment { Title = title, DueDate = due });
                        break;
                    case "3":
                        Console.Write("Student ID: ");
                        int.TryParse(Console.ReadLine(), out int sid2);
                        Console.Write("Task ID: ");
                        int.TryParse(Console.ReadLine(), out int tid);
                        service.CompleteTask(sid2, tid);
                        break;
                    case "4":
                        Console.Write("Student ID: ");
                        int.TryParse(Console.ReadLine(), out int sid3);
                        var tasks = service.GetStudentTasks(sid3);
                        foreach (var t in tasks)
                            Console.WriteLine($"{t.Id}. {t.Title} - {(t.IsCompleted ? "Done" : "Pending")}");
                        Console.ReadKey();
                        break;
                    case "5":
                        return;
                }
            }
        }
    }
}
