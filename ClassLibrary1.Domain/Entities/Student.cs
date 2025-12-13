using System.Linq.Expressions;

namespace ClassLibrary1.Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Assignment> Assignments { get; set; } = [];
    }
}
