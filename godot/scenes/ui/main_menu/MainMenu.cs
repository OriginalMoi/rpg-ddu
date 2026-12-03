using Godot;
using System;

public partial class MainMenu : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Button HexitButton = GetNode<Button>("Panel/HBoxContainer/exit");
		Button VexitButton = GetNode<Button>("Panel/VBoxContainer/exit");
		HexitButton.Pressed += OnExitPressed;
		VexitButton.Pressed += OnExitPressed;
		
		Button settingsButton = GetNode<Button>("Panel/VBoxContainer/settings");
		settingsButton.Pressed += OnSettingsPressed;
		
		
	}
	
	private void OnExitPressed() 
	{
		GetTree().Quit();
	}
	
	private void OnNew_GamePressed() 
	{
		
	}
	
	private void OnLoad_SavePressed() 
	{
		
	}
	
	private void OnSettingsPressed() 
	{
		GetTree().ChangeSceneToFile("res://scenes/ui/main_menu/settings/settings.tscn");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
