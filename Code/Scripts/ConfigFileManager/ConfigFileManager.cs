// ConfigFileManager.cs
using Godot;

public class ConfigFileManager
{
    // Config File Path
    private ConfigFile _configFile = new ConfigFile();

    public class UserConfig
    {
        public Vector2I Resolution { get; set; } = new Vector2I(1920, 1080);
        public bool IsWindowedMode { get; set; } = true;
        public bool IsBorderlessMode { get; set; } = false;
    }

    // Current Display Config Values
    private UserConfig _userConfig = new UserConfig();


    // Display Section Keys
    private const string DisplaySection = "display";
    private const string ResolutionWidthKey = "resolution_width";
    private const string ResolutionHeightKey = "resolution_height";
    private const string WindowedModeKey = "windowed_mode";
    private const string BorderlessModeKey = "borderless_mode";



    public UserConfig GetUserConfig()
    {
        return _userConfig;
    }



    public void LoadConfig()
    {
        // Check Config File Existence
        if (!FileAccess.FileExists(GlobalVariables.UserConfigFilePath))
        {
            CreateDefaultConfigFile();  // Create if not found.
        }


        // Load Config File
        _configFile = new ConfigFile();
        _configFile.Load(GlobalVariables.UserConfigFilePath);


        // Get Settings
        _userConfig.IsWindowedMode = (bool)_configFile.GetValue(DisplaySection, WindowedModeKey, _userConfig.IsWindowedMode);
        _userConfig.IsBorderlessMode = (bool)_configFile.GetValue(DisplaySection, BorderlessModeKey, _userConfig.IsBorderlessMode);

        int resolutionWidth = (int)_configFile.GetValue(DisplaySection, ResolutionWidthKey, _userConfig.Resolution.X);
        int resolutionHeight = (int)_configFile.GetValue(DisplaySection, ResolutionHeightKey, _userConfig.Resolution.Y);
        _userConfig.Resolution = new Vector2I(resolutionWidth, resolutionHeight);


        // Load Settings
        SetWindowedMode(_userConfig.IsWindowedMode);
        SetBorderlessMode(_userConfig.IsBorderlessMode);
        SetResolution(_userConfig.Resolution.X, _userConfig.Resolution.Y);
    }


    private void CreateDefaultConfigFile()
    {

        _userConfig = new UserConfig();

        _configFile = new ConfigFile();
        _configFile.SetValue(DisplaySection, ResolutionWidthKey, _userConfig.Resolution.X);
        _configFile.SetValue(DisplaySection, ResolutionHeightKey, _userConfig.Resolution.Y);
        _configFile.SetValue(DisplaySection, WindowedModeKey, _userConfig.IsWindowedMode);
        _configFile.SetValue(DisplaySection, BorderlessModeKey, _userConfig.IsBorderlessMode);

        _configFile.Save(GlobalVariables.UserConfigFilePath);
    }



    public void SaveWindowedModeConfig(bool newWindowedModeValue)
    {
        _userConfig.IsWindowedMode = newWindowedModeValue;
        _configFile.SetValue(DisplaySection, WindowedModeKey, newWindowedModeValue);
        _configFile.Save(GlobalVariables.UserConfigFilePath);
    }

    public void SaveBorderlessModeConfig(bool newBorderlessModeValue)
    {
        _userConfig.IsBorderlessMode = newBorderlessModeValue;
        _configFile.SetValue(DisplaySection, BorderlessModeKey, newBorderlessModeValue);
        _configFile.Save(GlobalVariables.UserConfigFilePath);
    }

    public void SaveResolutionConfig(int newResolutionWidth, int newResolutionHeight)
    {
        _userConfig.Resolution = new Vector2I(newResolutionWidth, newResolutionHeight);
        _configFile.SetValue(DisplaySection, ResolutionWidthKey, newResolutionWidth);
        _configFile.SetValue(DisplaySection, ResolutionHeightKey, newResolutionHeight);
        _configFile.Save(GlobalVariables.UserConfigFilePath);
    }


    public void SetWindowedMode(bool isWindowed)
    {
        if (isWindowed)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
            CenterWindowOnCurrentScreen();
        }
        else
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        }
    }

    public void SetBorderlessMode(bool isBorderless)
    {
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, isBorderless);
    }

    public void SetResolution(int newResolutionWidth, int newResolutionHeight)
    {
        DisplayServer.WindowSetSize(new Vector2I(newResolutionWidth, newResolutionHeight));
    }




    public void CenterWindowOnCurrentScreen()
    {
        int screenIndex = DisplayServer.WindowGetCurrentScreen();
        Rect2I usableScreenRectangle = DisplayServer.ScreenGetUsableRect(screenIndex);
        Vector2I decoratedWindowSize = DisplayServer.WindowGetSizeWithDecorations();

        int xPosition = usableScreenRectangle.Position.X + ((usableScreenRectangle.Size.X - decoratedWindowSize.X) / 2);
        int yPosition = usableScreenRectangle.Position.Y + ((usableScreenRectangle.Size.Y - decoratedWindowSize.Y) / 2);

        Vector2I centeredPosition = new Vector2I(xPosition, yPosition);

        DisplayServer.WindowSetPosition(centeredPosition);
    }

}