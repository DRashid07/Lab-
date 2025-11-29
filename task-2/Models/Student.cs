namespace task_2.Models
{
    internal class Student
    {
        public string Name { get; set; }
        public int GPA { get; set; }
        public Student(string name, int gpa)
        {
            Name = name;
            GPA = gpa;
        }
    }
}
