namespace UnityProjectAnalyzer;

using Models;

public class SceneParser
{
    public SceneHierarchy ParseScene(string scenePath)
    {
        // TODO: implement YAML parsing
        return new SceneHierarchy { ScenePath = scenePath };
    }
}
