using UserLogs.Models;

namespace UserLogs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string logFilePath = "userlogs.txt";
            Time logEntry = new Time
            {
                Timestamp = DateTime.Now
            };
            Console.WriteLine();
        }
    }
}
