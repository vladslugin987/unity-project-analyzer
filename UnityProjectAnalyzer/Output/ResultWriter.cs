namespace UnityProjectAnalyzer.Output;

using Models;

public class ResultWriter
{
    private readonly string _outputPath;

    public ResultWriter(string outputPath)
    {
        _outputPath = outputPath;
    }

    public void WriteSceneDump(SceneHierarchy hierarchy)
    {
        // TODO: implement
    }

    public void WriteUnusedScriptsCsv(List<ScriptInfo> unusedScripts)
    {
        // TODO: implement
    }
}
