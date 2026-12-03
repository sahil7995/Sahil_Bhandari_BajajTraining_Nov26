namespace DictionaryExamples;

internal class Program
{
    static void Main(string[] args)
    {
        Dictionary<int, string> dictionary = new Dictionary<int, string>();     
        dictionary.Add(1, "One");
        dictionary.Add(2, "Two");
        dictionary.Add(3, "Three");
        foreach (var item in dictionary.Keys)
        {
            Console.WriteLine(dictionary[item]);
        }


    }
}
