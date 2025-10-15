using UnityProjectAnalyzer;

if (args.Length != 2)
{
    Console.WriteLine("Usage: UnityProjectAnalyzer <unity_project_path> <output_folder_path>");
    return 1;
}

string projectPath = args[0];
string outputPath = args[1];

if (!Directory.Exists(projectPath))
{
    Console.WriteLine($"Error: Project path does not exist: {projectPath}");
    return 1;
}

if (!Directory.Exists(outputPath))
{
    try
    {
        Directory.CreateDirectory(outputPath);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: Cannot create output directory: {ex.Message}");
        return 1;
    }
}

Console.WriteLine($"Analyzing Unity project: {projectPath}");
Console.WriteLine($"Output will be written to: {outputPath}");

var analyzer = new ProjectAnalyzer(projectPath, outputPath);
analyzer.Analyze();

Console.WriteLine("Analysis complete!");
return 0;
