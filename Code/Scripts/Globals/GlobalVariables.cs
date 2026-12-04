// GlobalVariables.cs

using Godot;

public partial class GlobalVariables : Node
{
    public const string GameTitle = "Aujum High Fantasy";
    public const string UserConfigFilePath = "user://UserConfig.cfg";


    // Forces of Good Levels
    public const string ForcesOfGoodLevel1ScenePath = "res://Scenes/FoGLevelScenes/FoGLevel1Scene/FoGLevel1Scene.tscn";

    public static GlobalVariables Instance { get; private set; }

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _ExitTree()
    {
        Instance = null;
    }
}