// MainMenuScript.cs
using Godot;

public partial class MainMenuScript : Control
{
	private VBoxContainer _mainMenuButtonsVBoxContainer;
	private Button _exitButton;

	private VBoxContainer _soloCampaignButtonsVBoxContainer;
	private Button _soloCampaignButton;
	private Button _newSoloCampaignButton;
	private Button _loadSoloCampaignButton;
	private Button _backSoloCampaignButton;


	private VBoxContainer _newSoloCampaignVBoxContainer;
	private Button _forcesOfGoodCampaignButton;
	private Button _forcesOfEvilCampaignButton;
	private Button _forcesOfIndependenceCampaignButton;

	private VBoxContainer _friendCampaignButtonsVBoxContainer;
	private Button _friendCampaignButton;
	private Button _newFriendCampaignButton;
	private Button _loadFriendCampaignButton;
	private Button _backFriendCampaignButton;

	private VBoxContainer _optionsButtonsVBoxContainer;
	private Button _optionsButton;
	private Button _backOptionsButton;

	private OptionsMenuScript _optionsMenuScene;










	public override void _Ready()
	{


		_mainMenuButtonsVBoxContainer = GetNode<VBoxContainer>("MainMenuButtonsVBoxContainer");
		_exitButton = GetNode<Button>("MainMenuButtonsVBoxContainer/ExitButton");
		_exitButton.Pressed += OnExitButtonPressed;

		_soloCampaignButtonsVBoxContainer = GetNode<VBoxContainer>("SoloCampaignButtonsVBoxContainer");
		_soloCampaignButton = GetNode<Button>("MainMenuButtonsVBoxContainer/SoloCampaignButton");
		_newSoloCampaignButton = GetNode<Button>("SoloCampaignButtonsVBoxContainer/NewSoloCampaignButton");

		_newSoloCampaignVBoxContainer = GetNode<VBoxContainer>("NewSoloCampaignVBoxContainer");
		_forcesOfGoodCampaignButton = GetNode<Button>("NewSoloCampaignVBoxContainer/ForcesOfGoodCampaignButton");
		_forcesOfEvilCampaignButton = GetNode<Button>("NewSoloCampaignVBoxContainer/ForcesOfEvilCampaignButton");
		_forcesOfIndependenceCampaignButton = GetNode<Button>("NewSoloCampaignVBoxContainer/ForcesOfIndependenceCampaignButton");





		_loadSoloCampaignButton = GetNode<Button>("SoloCampaignButtonsVBoxContainer/LoadSoloCampaignButton");
		_backSoloCampaignButton = GetNode<Button>("SoloCampaignButtonsVBoxContainer/BackSoloCampaignButton");

		_friendCampaignButtonsVBoxContainer = GetNode<VBoxContainer>("FriendCampaignButtonsVBoxContainer");
		_friendCampaignButton = GetNode<Button>("MainMenuButtonsVBoxContainer/FriendCampaignButton");
		_newFriendCampaignButton = GetNode<Button>("FriendCampaignButtonsVBoxContainer/NewFriendCampaignButton");
		_loadFriendCampaignButton = GetNode<Button>("FriendCampaignButtonsVBoxContainer/LoadFriendCampaignButton");
		_backFriendCampaignButton = GetNode<Button>("FriendCampaignButtonsVBoxContainer/BackFriendCampaignButton");

		_optionsButtonsVBoxContainer = GetNode<VBoxContainer>("OptionsButtonsVBoxContainer");
		_optionsButton = GetNode<Button>("MainMenuButtonsVBoxContainer/OptionsButton");
		_backOptionsButton = GetNode<Button>("OptionsButtonsVBoxContainer/BackOptionsButton");
		_optionsMenuScene = GetNode<OptionsMenuScript>("OptionsMenuScene");

		_soloCampaignButton.Pressed += OnSoloCampaignButtonPressed;
		_newSoloCampaignButton.Pressed += OnNewSoloCampaignButtonPressed;
		_loadSoloCampaignButton.Pressed += OnLoadSoloCampaignButtonPressed;
		_backSoloCampaignButton.Pressed += OnBackSoloCampaignButtonPressed;

		_forcesOfGoodCampaignButton.Pressed += OnForcesOfGoodCampaignButtonPressed;
		_forcesOfEvilCampaignButton.Pressed += OnForcesOfEvilCampaignButtonPressed;
		_forcesOfIndependenceCampaignButton.Pressed += OnForcesOfIndependenceCampaignButtonPressed;



		_friendCampaignButton.Pressed += OnFriendCampaignButtonPressed;
		_newFriendCampaignButton.Pressed += OnNewFriendCampaignButtonPressed;
		_loadFriendCampaignButton.Pressed += OnLoadFriendCampaignButtonPressed;
		_backFriendCampaignButton.Pressed += OnBackFriendCampaignButtonPressed;


		_optionsButton.Pressed += OnOptionsButtonPressed;
		_backOptionsButton.Pressed += OnBackOptionsButtonPressed;
		_optionsMenuScene.OptionsClosed += OnOptionsMenuClosed;














		ReturnToMainMenu();
	}

	public override void _ExitTree()
	{
		_exitButton.Pressed -= OnExitButtonPressed;

		_soloCampaignButton.Pressed -= OnSoloCampaignButtonPressed;
		_newSoloCampaignButton.Pressed -= OnNewSoloCampaignButtonPressed;
		_loadSoloCampaignButton.Pressed -= OnLoadSoloCampaignButtonPressed;
		_backSoloCampaignButton.Pressed -= OnBackSoloCampaignButtonPressed;

		_forcesOfGoodCampaignButton.Pressed -= OnForcesOfGoodCampaignButtonPressed;
		_forcesOfEvilCampaignButton.Pressed -= OnForcesOfEvilCampaignButtonPressed;
		_forcesOfIndependenceCampaignButton.Pressed -= OnForcesOfIndependenceCampaignButtonPressed;


		_friendCampaignButton.Pressed -= OnFriendCampaignButtonPressed;
		_newFriendCampaignButton.Pressed -= OnNewFriendCampaignButtonPressed;
		_loadFriendCampaignButton.Pressed -= OnLoadFriendCampaignButtonPressed;
		_backFriendCampaignButton.Pressed -= OnBackFriendCampaignButtonPressed;


		_optionsButton.Pressed -= OnOptionsButtonPressed;
		_backOptionsButton.Pressed -= OnBackOptionsButtonPressed;
		_optionsMenuScene.OptionsClosed -= OnOptionsMenuClosed;











	}

	private void HideAllMenus()
	{
		_mainMenuButtonsVBoxContainer.Visible = false;
		_soloCampaignButtonsVBoxContainer.Visible = false;
		_friendCampaignButtonsVBoxContainer.Visible = false;
		_optionsMenuScene.Visible = false;
		_optionsButtonsVBoxContainer.Visible = false;
		_newSoloCampaignVBoxContainer.Visible = false;
	}

	private void ReturnToMainMenu()
	{
		HideAllMenus();
		_mainMenuButtonsVBoxContainer.Visible = true;
	}

	private void OnSoloCampaignButtonPressed()
	{
		HideAllMenus();
		_soloCampaignButtonsVBoxContainer.Visible = true;
	}

	private void OnFriendCampaignButtonPressed()
	{
		HideAllMenus();
		_friendCampaignButtonsVBoxContainer.Visible = true;
	}

	private void OnOptionsButtonPressed()
	{
		HideAllMenus();
		_optionsMenuScene.Visible = true;
		_optionsButtonsVBoxContainer.Visible = true;
	}

	private void OnOptionsMenuClosed()
	{
		ReturnToMainMenu();
	}

	private void OnExitButtonPressed()
	{
		GetTree().Quit();
	}

	private void OnNewSoloCampaignButtonPressed()
	{
		_newSoloCampaignVBoxContainer.Visible = true;
	}

	private void OnLoadSoloCampaignButtonPressed()
	{
		_newSoloCampaignVBoxContainer.Visible = false;
	}

	private void OnBackSoloCampaignButtonPressed()
	{
		ReturnToMainMenu();
	}

	private void OnNewFriendCampaignButtonPressed()
	{
		GD.Print("New Friend Campaign selected.");
	}

	private void OnLoadFriendCampaignButtonPressed()
	{
		GD.Print("Load Friend Campaign selected.");
	}


	private void OnForcesOfGoodCampaignButtonPressed()
	{
		GetTree().ChangeSceneToFile(GlobalVariables.ForcesOfGoodLevel1ScenePath);
	}

	private void OnForcesOfEvilCampaignButtonPressed()
	{
		GD.Print("Forces of Evil Campaign selected.");
	}

	private void OnForcesOfIndependenceCampaignButtonPressed()
	{
		GD.Print("Forces of Independence Campaign selected.");
	}


	private void OnBackFriendCampaignButtonPressed()
	{
		ReturnToMainMenu();
	}

	private void OnBackOptionsButtonPressed()
	{
		_optionsMenuScene.CancelOptionsAndCloseOptionsMenu();
	}
}