using System.Security.Cryptography.X509Certificates;

namespace OneDArray;

internal class Program
{
    static void Main(string[] args)
    {
        int[] numbers = {10,20,30,40,50};

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine(numbers[i]);
        }

        string[] str = { "pune", "Mumbai", "bangalore" };
        for (int i = 0; i < str.Length; i++)
        {
            Console.WriteLine(str[i]);
        }
        Orders o1= new Orders(35,DateTime.Now,58);
        Orders o1 = new Orders(35, DateTime.Now, 58);
        Orders o1 = new Orders(35, DateTime.Now, 58);




    }
}
