using System.Security.Cryptography;

namespace Constructor;

internal class Person
{
    protected Person()
    {
        Console.WriteLine("Default Constructor of person class ");
    }
    public String ContactName { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public int CustomerId { get; set; }
}
internal class Customer : Person
{
    static Customer()
    {
        Console.WriteLine("Static constructor of customer class ");
    }
        
    public Customer()
    {
        Console.WriteLine("Default constructor of customer classs");
    }
    public Customer(string contactName, string city, string state, int customerId)
    {
        ContactName = contactName;
        City= city;
        State= state; ;
        CustomerId = customerId;
    }

    public Customer(Customer customer)
    {
        Console.WriteLine("Copy constructor of Customer class");
        ContactName=customer.ContactName;
        City= customer.City;
        State   = customer.State;
        CustomerId = customer.CustomerId;
    }
}
