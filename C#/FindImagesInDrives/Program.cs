namespace DriveImageScanner;

internal class Program
{
    // Allowed image extensions (case-insensitive)
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png"
    };

    static void Main(string[] args)
    {
        Console.WriteLine("Scanning all drives for JPEG and PNG files...\n");

        // 1. Get all drives on the machine
        DriveInfo[] allDrives = DriveInfo.GetDrives();

        foreach (DriveInfo drive in allDrives)
        {
            // Exclude C:\ drive
            if (drive.Name.Equals(@"C:\", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"[SKIPPED] Drive {drive.Name} is excluded.\n");
                continue;
            }

            // Ensure the drive is mounted and ready (skips empty CD/DVD or disconnected drives)
            if (!drive.IsReady)
            {
                Console.WriteLine($"[SKIPPED] Drive {drive.Name} is not ready.\n");
                continue;
            }

            Console.WriteLine($"Drive: {drive.Name} ({drive.DriveType}) - Label: {drive.VolumeLabel}");

            // 2. Recursively traverse from the root directory down to the last subdirectory
            ScanDirectory(drive.RootDirectory);
            Console.WriteLine();
        }

        Console.WriteLine("Scan complete.");
    }

    private static void ScanDirectory(DirectoryInfo currentDir)
    {
        try
        {
            // Print the current directory path
            Console.WriteLine($"[DIR] {currentDir.FullName}");

            // Enumerate and filter files in the current directory for .jpg, .jpeg, and .png
            foreach (FileInfo file in currentDir.EnumerateFiles())
            {
                if (AllowedExtensions.Contains(file.Extension))
                {
                    Console.WriteLine($"   -> [IMAGE] {file.Name} ({file.Length / 1024.0:F1} KB)");
                }
            }

            // Recursively dive into every subdirectory until the last leaf directory is reached
            foreach (DirectoryInfo subDir in currentDir.EnumerateDirectories())
            {
                // Skip ReparsePoints (junctions/symlinks) to prevent infinite directory loops
                if ((subDir.Attributes & FileAttributes.ReparsePoint) != 0)
                {
                    continue;
                }

                ScanDirectory(subDir);
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"   [ACCESS DENIED] {currentDir.FullName}");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"   [NOT FOUND] {currentDir.FullName}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"   [I/O ERROR] {currentDir.FullName}: {ex.Message}");
        }
    }
}