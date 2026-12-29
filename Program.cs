using System.IO;

Console.WriteLine("Enter The Folder Path: ");
string? folderPath = Console.ReadLine();
Console.WriteLine($"Entered path: {folderPath}");


if (string.IsNullOrWhiteSpace(folderPath))
{
    Console.WriteLine("Please enter a folder path!");
}
else
{ 
    if (Directory.Exists(folderPath))
        {
            Console.WriteLine("Folder Exists!");
        }
    else
        {
            Console.WriteLine("Folder not found!");
        }
} 

