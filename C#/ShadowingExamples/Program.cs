namespace ShadowingExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Shadowing Example");
            Parent parent = new Parent();
            parent.Display();
            Child child = new Child();
            child.Display();
            Parent p = new Child();
            p.Display();
            Child c = (Child)p;     // Downcasting (Valid, because 'p' actually points to a Child)
        }
    }
}
