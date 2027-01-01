using System.IO;

Console.WriteLine("Enter The Folder Path: ");
string? folderPath = Console.ReadLine();
// Console.WriteLine($"Entered path: {folderPath}");


if (string.IsNullOrWhiteSpace(folderPath))
{
    Console.WriteLine("Please enter a folder path!");

}
else
{ 
    if (Directory.Exists(folderPath))
        {
            Console.WriteLine("Folder Exists!");

            
            string[] files = Directory.GetFiles(folderPath);
                
                if (files.Length > 0)
                 {
                    foreach (string file in files)
                        {   
                             Console.WriteLine(file);
                        }
                 }
                else
                 {
                    Console.WriteLine($"The files not found!");
                 }
            
        }
    else
        {
            Console.WriteLine("Folder not found!");
        }
} 

