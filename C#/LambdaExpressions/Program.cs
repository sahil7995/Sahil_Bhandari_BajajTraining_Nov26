namespace LambdaExpressions;

internal class Program
{
    static void Main(string[] args)
      {
        //single line lambda expression -void function
        var message =() => Console.WriteLine("single line lambda expression - void function"); 
        message();

        var Square= (int x) => x * x; //single line lambda expression -return function
        Console.WriteLine(Square(5));

        var SalesNetProfit = (double cogs, double expense, double actualSales, double getPercent) =>
        {
            double netProfit = actualSales - (cogs + expense);
            double percent = (netProfit / actualSales) * 100;
            return percent;
        };
        Console.WriteLine(SalesNetProfit(80, 200, 1000, 10)); //multi line lambda expression -return function
    }
}
