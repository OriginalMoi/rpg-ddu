using Godot;
using System;

public partial class Keybinds : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Button upButton = GetNode<Button>("Panel/HBoxContainer/up");
		upButton.Pressed += OnUpPressed;
		
	}
	
	private void OnUpPressed() 
	{
		GetTree().ChangeSceneToFile("res://scenes/ui/main_menu/settings/settings.tscn");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
