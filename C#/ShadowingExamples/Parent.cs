namespace ShadowingExamples;

internal class Parent
{
    public void Display()
    {
        Console.WriteLine("Parent class DIsplay Method");
    }
}

internal class Child: Parent
{
    public new void Display()
    {
        Console.WriteLine("Child class DIsplay Method");
    }
}
