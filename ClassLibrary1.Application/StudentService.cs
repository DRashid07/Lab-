using ClassLibrary1.Domain.Entities;

namespace ClassLibrary1.Application
{
    public class StudentService : IStudentService
    {
        public List<Student> Students { get; set; } = [];
        private int _nextStudentId = 1;
        private int _nextTaskId = 1;

        public bool AddStudent(Student student)
        {
            if (student == null || string.IsNullOrWhiteSpace(student.Name))
                return false;

            student.Id = _nextStudentId++;
            Students.Add(student);
            return true;
        }
        
        public List<Student> GetStudents()
        {
            return Students;
        }

        public Student? GetStudentById(int studentId)
        {
            return Students.FirstOrDefault(s => s.Id == studentId);
        }

        public bool AddTaskToStudent(int studentId, Assignment assignment)
        {
            var student = GetStudentById(studentId);
            if (student == null || assignment == null)
                return false;

            assignment.Id = _nextTaskId++;
            assignment.IsCompleted = false;
            student.Assignments.Add(assignment);
            return true;
        }

        public bool CompleteTask(int studentId, int taskId)
        {
            var student = GetStudentById(studentId);
            if (student == null)
                return false;

            var task = student.Assignments.FirstOrDefault(a => a.Id == taskId);
            if (task == null)
                return false;

            task.IsCompleted = true;
            return true;
        }

        public List<Assignment> GetStudentTasks(int studentId)
        {
            var student = GetStudentById(studentId);
            return student?.Assignments ?? [];
        }
    }
}
