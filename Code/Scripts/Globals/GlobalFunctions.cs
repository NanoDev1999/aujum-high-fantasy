// GlobalFunctions.cs

using Godot;

public partial class GlobalFunctions : Node
{

    public static GlobalFunctions Instance { get; private set; }

    private readonly ConfigFileManager _configFileManager = new ConfigFileManager();

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _ExitTree()
    {
        Instance = null;
    }

    // Configuration Functions
    public void LoadConfig()
    {
        _configFileManager.LoadConfig();
    }

    public ConfigFileManager.UserConfig GetUserConfig()
    {
        return _configFileManager.GetUserConfig();
    }

    public void SaveWindowedModeConfig(bool newWindowedModeValue)
    {
        _configFileManager.SaveWindowedModeConfig(newWindowedModeValue);
    }

    public void SaveBorderlessModeConfig(bool newBorderlessModeValue)
    {
        _configFileManager.SaveBorderlessModeConfig(newBorderlessModeValue);
    }

    public void SaveResolutionConfig(int newResolutionWidth, int newResolutionHeight)
    {
        _configFileManager.SaveResolutionConfig(newResolutionWidth, newResolutionHeight);
    }

    public void SetWindowedMode(bool newWindowedModeValue)
    {
        _configFileManager.SetWindowedMode(newWindowedModeValue);
    }

    public void SetBorderlessMode(bool newBorderlessModeValue)
    {
        _configFileManager.SetBorderlessMode(newBorderlessModeValue);
    }

    public void SetResolution(int newResolutionWidth, int newResolutionHeight)
    {
        _configFileManager.SetResolution(newResolutionWidth, newResolutionHeight);
    }




}