using task_2.Models;

namespace task_2
{
    internal class Program
    {
        static string filePath = "students.json";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== Student Management System ===");
                Console.WriteLine("1. Create Student");
                Console.WriteLine("2. Read All Students");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Exit");
                Console.Write("Select option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateStudent();
                        break;
                    case "2":
                        ReadStudents();
                        break;
                    case "3":
                        UpdateStudent();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
            }
        }

        static void CreateStudent()
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            Console.Write("Enter GPA: ");
            if (!int.TryParse(Console.ReadLine(), out int gpa))
            {
                Console.WriteLine("Invalid GPA!");
                return;
            }

            Student student = new Student(name, gpa);

            using (StreamWriter writer = new StreamWriter(filePath, append: true))
            {
                writer.WriteLine($"{student.Name},{student.GPA}");
            }

            Console.WriteLine("Student created successfully!");
        }

        
        static void ReadStudents()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("No students found!");
                return;
            }

            Console.WriteLine("\n=== Students List ===");
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                int index = 1;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 2)
                    {
                        Console.WriteLine($"{index}. Name: {parts[0]}, GPA: {parts[1]}");
                        index++;
                    }
                }
            }
        }

        
        static void UpdateStudent()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("No students found!");
                return;
            }

            List<Student> students = new List<Student>();

       
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int gpa))
                    {
                        students.Add(new Student(parts[0], gpa));
                    }
                }
            }

            
            Console.WriteLine("\n=== Students List ===");
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine($"{i + 1}. Name: {students[i].Name}, GPA: {students[i].GPA}");
            }

            Console.Write("\nEnter student number to update: ");
            if (!int.TryParse(Console.ReadLine(), out int studentIndex) || studentIndex < 1 || studentIndex > students.Count)
            {
                Console.WriteLine("Invalid student number!");
                return;
            }

            Console.Write("Enter new name (leave empty to keep current): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
            {
                students[studentIndex - 1].Name = newName;
            }

            Console.Write("Enter new GPA (leave empty to keep current): ");
            string gpaInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(gpaInput) && int.TryParse(gpaInput, out int newGpa))
            {
                students[studentIndex - 1].GPA = newGpa;
            }

          
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var student in students)
                {
                    writer.WriteLine($"{student.Name},{student.GPA}");
                }
            }

            Console.WriteLine("Student updated successfully!");
        }
    }
}
