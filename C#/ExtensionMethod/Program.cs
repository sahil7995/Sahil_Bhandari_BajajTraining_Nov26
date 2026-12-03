namespace ExtensionMethod;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("extension method");
        Sales sales=new Sales();
        Console.WriteLine(sales.SalesNetProfit(12000,13000,150000,18));
    }
}
