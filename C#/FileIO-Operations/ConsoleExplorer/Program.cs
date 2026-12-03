namespace ConsoleExplorer;


internal class Program
{
    static void Main(string[] args)
    {
        foreach (var drive in DriveInfo.GetDrives())
        {
            Console.WriteLine(drive.Name);
            DirectoryInfo dir = new DirectoryInfo(drive.Name);
            foreach (var item in dir.GetDirectories())
            {
                Console.WriteLine(item.Name);
                foreach (var file in dir.GetFiles())
                {
                    try
                    {
                        Console.WriteLine(file.Name);
                    }
                    catch (UnauthorizedAccessException uae)
                    {
                        Console.WriteLine(uae.Message);
                        throw;
                    }
                }
            }
        }
    }
}
