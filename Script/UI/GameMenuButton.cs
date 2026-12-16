using Godot;
using System;

public partial class GameMenuButton : Button
{
	[Export] public string textToShow;
	[Export] public Label text;
	[Export] public TextureRect whiteBackground;

	Vector2 defaultscale;
	Color color;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		text.Text = textToShow;
		defaultscale = Scale;
		color = whiteBackground.Modulate;
		MouseEntered += _on_mouse_entered;
		MouseExited += _on_mouse_exited;
	}

	public void _on_mouse_exited()
	{
		Tween tween = GetTree().CreateTween();
		tween.TweenProperty(this, "scale", defaultscale, 0.1f).SetTrans(Tween.TransitionType.Linear);
		tween.TweenProperty(whiteBackground, "modulate", color, 0.05f).SetTrans(Tween.TransitionType.Linear);

		GD.Print(Scale);
	}

	public void _on_mouse_entered()
	{
		GD.Print("ENTERED");
		Tween tween = GetTree().CreateTween();
		tween.TweenProperty(this, "scale", defaultscale * 1.1f, 0.1f).SetTrans(Tween.TransitionType.Linear);
		tween.TweenProperty(whiteBackground, "modulate", Color.FromHtml("EFE71F"), 0.05f).SetTrans(Tween.TransitionType.Linear);
	}
}
