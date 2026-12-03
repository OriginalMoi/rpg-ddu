using Godot;
using System;

public partial class Audio : Control
{
	private SaveData data;
	private const string SECTION = "AUDIO";
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		data = new SaveData("user://settings.cfg");
		
		Button upButton = GetNode<Button>("Panel/HBoxContainer/up");
		upButton.Pressed += OnUpPressed;
		
		StartBus(GetNode<HSlider>("Panel/VBoxContainer/master"), "Master");
		StartBus(GetNode<HSlider>("Panel/VBoxContainer/sfx"), "sfx");
		StartBus(GetNode<HSlider>("Panel/VBoxContainer/music"), "music");
	}
	
	private void StartBus(HSlider slider, string busName) 
	{
		slider.MinValue = 0;
		slider.MaxValue = 1;
		slider.Step = 0.01;
		
		int bus = AudioServer.GetBusIndex(busName);
		slider.Value = data.Get(SECTION, busName, 1.0f).AsSingle();
		
		slider.ValueChanged += v => 
		{
			AudioServer.SetBusVolumeLinear(bus, (float)v);
			data.Set(SECTION, busName, (float)v);
		};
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
