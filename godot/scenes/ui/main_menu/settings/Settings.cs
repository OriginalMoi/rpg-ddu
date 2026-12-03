using Godot;
using System;

public partial class Settings : Control
{	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Button upButton = GetNode<Button>("Panel/HBoxContainer/up");
		upButton.Pressed += OnUpPressed;
		
		Button audioButton = GetNode<Button>("Panel/VBoxContainer/audio");
		audioButton.Pressed += OnAudioPressed;		
		
		Button videoButton = GetNode<Button>("Panel/VBoxContainer/video");
		videoButton.Pressed += OnVideoPressed;
		
		Button keybindsButton = GetNode<Button>("Panel/VBoxContainer/keybinds");
		keybindsButton.Pressed += OnKeybindsPressed;	
	}
	
	private void OnUpPressed() 
	{
		GetTree().ChangeSceneToFile("res://scenes/ui/main_menu/main_menu.tscn");
	}
	
	private void OnAudioPressed() 
	{
		GetTree().ChangeSceneToFile("res://scenes/ui/main_menu/settings/audio/audio.tscn");
	}
	
	private void OnVideoPressed() 
	{
		GetTree().ChangeSceneToFile("res://scenes/ui/main_menu/settings/video/video.tscn");
	} 
	
	private void OnKeybindsPressed() 
	{
		GetTree().ChangeSceneToFile("res://scenes/ui/main_menu/settings/keybinds/keybinds.tscn");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
