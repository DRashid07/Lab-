using Microsoft.VisualBasic;
using static ClassLibrary1.Domain.Entities.Student;

namespace ClassLibrary1.Domain.Entities
{
    public class Assignment 
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }
}
