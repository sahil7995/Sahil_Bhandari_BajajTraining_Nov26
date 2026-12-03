namespace Constructor;

internal class Program
{
    static void Main(string[] args)
    {
        Customer customer1  = new Customer();
        Customer customer2 = new Customer("pravin ","pune","maharahstra",53);
        Console.WriteLine(customer2.ContactName);
        }
}
