namespace TwoDArray;

internal class Program
{
    static void Main(string[] args)
    {
        int[,] a = new int[3,4]{{ 1, 2, 3,5 }, { 4, 5 ,6,3}, { 7, 8, 9,5 } };
        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < a.GetLength(1); j++)
            {
                Console.Write(a[i, j]+" ");

            }
            Console.WriteLine();

        }
    }
}
