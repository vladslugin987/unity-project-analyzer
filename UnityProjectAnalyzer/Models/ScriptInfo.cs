namespace UnityProjectAnalyzer.Models;

public class ScriptInfo
{
    public string Guid { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public bool IsUsed { get; set; }
}
