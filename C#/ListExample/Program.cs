using System.Collections;

namespace ListExample;

internal class Program
{
    static void Main(string[] args)
    {
        List<string> numbers = new List<string>();
        numbers.Add("One");
        numbers.Add("Two");
        numbers.Add("Three");
        foreach (var item in numbers)
        {
            Console.WriteLine(item);
        }
        
    }
}
