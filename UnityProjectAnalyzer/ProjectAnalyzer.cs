namespace UnityProjectAnalyzer;

using Models;
using Output;

public class ProjectAnalyzer
{
    private readonly string _projectPath;
    private readonly string _outputPath;

    public ProjectAnalyzer(string projectPath, string outputPath)
    {
        _projectPath = projectPath;
        _outputPath = outputPath;
    }

    public void Analyze()
    {
        // TODO: orchestrate parsing and analysis
    }
}
