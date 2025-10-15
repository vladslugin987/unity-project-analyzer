namespace UnityProjectAnalyzer.Models;

public class GameObjectNode
{
    public string FileId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<GameObjectNode> Children { get; set; }

    public GameObjectNode()
    {
        Children = new List<GameObjectNode>();
    }
}

public class SceneHierarchy
{
    public string ScenePath { get; set; } = string.Empty;
    public List<GameObjectNode> RootNodes { get; set; }

    public SceneHierarchy()
    {
        RootNodes = new List<GameObjectNode>();
    }
}
