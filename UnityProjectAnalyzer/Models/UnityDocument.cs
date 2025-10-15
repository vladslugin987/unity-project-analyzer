namespace UnityProjectAnalyzer.Models;

public class UnityDocument
{
    public string FileId { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public Dictionary<string, object> Data { get; set; }

    public UnityDocument()
    {
        Data = new Dictionary<string, object>();
    }
}
