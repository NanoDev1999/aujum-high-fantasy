// OptionsMenuScript.cs
using Godot;

public partial class OptionsMenuScript : Control
{

	[Signal] public delegate void OptionsClosedEventHandler();

	private OptionButton _resolutionsOptionButton;
	private CheckBox _windowedModeOptionButton;
	private CheckBox _borderlessModeOptionButton;
	private Button _saveOptionsButton;
	private Button _cancelOptionsButton;

	private readonly Vector2I[] _resolutionOptionsArray = new Vector2I[]
	{
		new Vector2I(1280, 720),
		new Vector2I(1920, 1080),
		new Vector2I(2560, 1440)
	};


	public override void _Ready()
	{
		_resolutionsOptionButton = GetNode<OptionButton>("OptionsBoxContainer/ResolutionsHBoxContainer/ResolutionsOptionButton");
		_windowedModeOptionButton = GetNode<CheckBox>("OptionsBoxContainer/WindowedModeHBoxContainer/WindowedModeOptionButton");
		_borderlessModeOptionButton = GetNode<CheckBox>("OptionsBoxContainer/BorderlessModeHBoxContainer/BorderlessModeOptionButton");
		_saveOptionsButton = GetNode<Button>("OptionsBoxContainer/OptionsActionHBoxContainer/SaveOptionsButton");
		_cancelOptionsButton = GetNode<Button>("OptionsBoxContainer/OptionsActionHBoxContainer/CancelOptionsButton");

		_resolutionsOptionButton.ItemSelected += OnResolutionsOptionButtonItemSelected;
		_windowedModeOptionButton.Toggled += OnWindowedModeOptionButtonToggled;
		_borderlessModeOptionButton.Toggled += OnBorderlessModeOptionButtonToggled;
		_saveOptionsButton.Pressed += OnSaveOptionsButtonPressed;
		_cancelOptionsButton.Pressed += OnCancelOptionsButtonPressed;

		SetResolutionOptions();
		LoadControlValuesFromUserConfig();

	}

	public override void _ExitTree()
	{
		_resolutionsOptionButton.ItemSelected -= OnResolutionsOptionButtonItemSelected;
		_windowedModeOptionButton.Toggled -= OnWindowedModeOptionButtonToggled;
		_borderlessModeOptionButton.Toggled -= OnBorderlessModeOptionButtonToggled;
		_saveOptionsButton.Pressed -= OnSaveOptionsButtonPressed;
		_cancelOptionsButton.Pressed -= OnCancelOptionsButtonPressed;
	}


	public void SetResolutionOptions()
	{
		_resolutionsOptionButton.Clear();

		for (int i = 0; i < _resolutionOptionsArray.Length; i++)
		{
			Vector2I resolution = _resolutionOptionsArray[i];
			_resolutionsOptionButton.AddItem($"{resolution.X} x {resolution.Y}", i);
		}
	}



	private void OnResolutionsOptionButtonItemSelected(long selectedIndex)
	{
		int resolutionIndex = (int)selectedIndex;
		Vector2I selectedResolution = _resolutionOptionsArray[resolutionIndex];
		GlobalFunctions.Instance.SetResolution(selectedResolution.X, selectedResolution.Y);
	}

	private void OnWindowedModeOptionButtonToggled(bool isWindowedModeToggledOn)
	{
		GlobalFunctions.Instance.SetWindowedMode(isWindowedModeToggledOn);
	}

	private void OnBorderlessModeOptionButtonToggled(bool isBorderlessModeToggledOn)
	{
		GlobalFunctions.Instance.SetBorderlessMode(isBorderlessModeToggledOn);
	}

	private void OnSaveOptionsButtonPressed()
	{
		GlobalFunctions.Instance.SaveWindowedModeConfig(_windowedModeOptionButton.ButtonPressed);
		GlobalFunctions.Instance.SaveBorderlessModeConfig(_borderlessModeOptionButton.ButtonPressed);

		int selectedResolutionIndex = _resolutionsOptionButton.Selected;
		Vector2I resolution = _resolutionOptionsArray[selectedResolutionIndex];
		GlobalFunctions.Instance.SaveResolutionConfig(resolution.X, resolution.Y);
	}

	private void OnCancelOptionsButtonPressed()
	{
		GlobalFunctions.Instance.LoadConfig();
		LoadControlValuesFromUserConfig();
	}



	private void LoadControlValuesFromUserConfig()
	{
		ConfigFileManager.UserConfig userConfig = GlobalFunctions.Instance.GetUserConfig();

		_windowedModeOptionButton.SetPressedNoSignal(userConfig.IsWindowedMode);
		GD.Print($"Windowed Mode: {userConfig.IsWindowedMode}");

		_borderlessModeOptionButton.SetPressedNoSignal(userConfig.IsBorderlessMode);
		GD.Print($"Borderless Mode: {userConfig.IsBorderlessMode}");

		for (int i = 0; i < _resolutionOptionsArray.Length; i++)
		{
			if (_resolutionOptionsArray[i] == userConfig.Resolution)
			{
				_resolutionsOptionButton.Select(i);
				return;
			}
		}
	}


	public void CancelOptionsAndCloseOptionsMenu()
	{
		GlobalFunctions.Instance.LoadConfig();
		LoadControlValuesFromUserConfig();
		EmitSignal(SignalName.OptionsClosed);
	}





}