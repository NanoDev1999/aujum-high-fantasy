// StartUpScript.cs

using Godot;

public partial class StartUpScript : CanvasLayer
{
	private PackedScene _mainMenuScene;
    private ColorRect _backgroundColor;
    private TextureRect _nanoLogoTexture;

	public override void _Ready()
	{
		_mainMenuScene = GD.Load<PackedScene>("res://Scenes/MainMenuScene/MainMenuScene.tscn");
		_backgroundColor = GetNode<ColorRect>("BackgroundColorRect");
		_nanoLogoTexture = GetNode<TextureRect>("NanoLogoTextureRect");

		_nanoLogoTexture.Modulate = new Color(1f, 1f, 1f, 0f);
		_backgroundColor.Color = Colors.White;

		GlobalFunctions.Instance.LoadConfig();

		PlayStartupSequence();
	}

	private async void PlayStartupSequence()
	{
		float fadeInDuration = 1.25f;
		float holdDuration = 0.75f;
		float fadeOutDuration = 1.00f;

		Color visibleColor = new Color(1f, 1f, 1f, 1f);
		Color hiddenColor = new Color(1f, 1f, 1f, 0f);
		string modulatePropertyName = CanvasItem.PropertyName.Modulate.ToString();

		Tween fadeTween = CreateTween();

		fadeTween.TweenProperty(_nanoLogoTexture, modulatePropertyName, visibleColor, fadeInDuration);
		fadeTween.TweenInterval(holdDuration);
		fadeTween.TweenProperty(_nanoLogoTexture, modulatePropertyName, hiddenColor, fadeOutDuration);

		await ToSignal(fadeTween, Tween.SignalName.Finished);

		GetTree().ChangeSceneToPacked(_mainMenuScene);
	}
}
