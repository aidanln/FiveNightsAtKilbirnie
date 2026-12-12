using Godot;
using System;

public partial class WarningMessage : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AnimationPlayer animPlayer = GetNode<AnimationPlayer>("warning_screen/fade_anim");
        
        // connect to the AnimationFinished event using Godot 4's C# event system
        animPlayer.AnimationFinished += OnAnimationFinished;
        
        // play the animation
        animPlayer.Play("fade_in_out");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnAnimationFinished(StringName animName)
    {
        if (animName == "fade_in_out")
        {
            // transition to main menu scene
            GetTree().ChangeSceneToFile("res://Scenes/main_menu.tscn");
        }
    }
}
