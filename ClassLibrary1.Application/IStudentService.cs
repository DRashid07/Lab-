using ClassLibrary1.Domain.Entities;

namespace ClassLibrary1.Application
{
    public interface IStudentService
    {
        List<Student> Students { get; set; }
        bool AddStudent(Student student);
        List<Student> GetStudents();
        Student? GetStudentById(int studentId);
        bool AddTaskToStudent(int studentId, Assignment assignment);
        bool CompleteTask(int studentId, int taskId);
        List<Assignment> GetStudentTasks(int studentId);
    }
}
