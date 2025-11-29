using ConsoleApp13.Models;

namespace ConsoleApp13
{
    public class Program
    {
        static void Main(string[] args)
        {
            string filePath = "numbers.txt";
            Random random = new Random();
            List<Number> numbers = new List<Number>();

            
            for (int i = 0; i < 100; i++)
            {
                numbers.Add(new Number(random.Next(1, 2000000000)));
            }

            
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var number in numbers)
                {
                    writer.WriteLine(number.Value);
                }
            }

            Console.WriteLine("100 random integers written to file.");

            
            int sum = 0;
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (int.TryParse(line, out int value))
                    {
                        sum += value;
                    }
                }
            }

            
            Console.WriteLine($"Sum of all numbers: {sum}");
            Console.ReadKey();
        }
    }
}
