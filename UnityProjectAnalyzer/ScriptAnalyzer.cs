namespace UnityProjectAnalyzer;

using Models;

public class ScriptAnalyzer
{
    private readonly string _projectPath;

    public ScriptAnalyzer(string projectPath)
    {
        _projectPath = projectPath;
    }

    public Dictionary<string, string> BuildGuidToPathMap()
    {
        // TODO: scan .meta files
        return new Dictionary<string, string>();
    }

    public List<ScriptInfo> FindUnusedScripts(HashSet<string> usedGuids)
    {
        // TODO: implement
        return new List<ScriptInfo>();
    }
}
