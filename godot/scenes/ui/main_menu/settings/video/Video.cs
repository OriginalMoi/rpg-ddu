using Godot;
using System;

public partial class Video : Control
{
	private SaveData data;
	private const string SECTION = "VIDEO";
	
	private static readonly (string Label, DisplayServer.WindowMode Mode)[] DISPLAY_MODES =
	[
		("Windowed", DisplayServer.WindowMode.Windowed),
		("Borderless Windowed", DisplayServer.WindowMode.Fullscreen),
		("Fullscreen", DisplayServer.WindowMode.ExclusiveFullscreen),
	];
	
	private static readonly Vector2I[] RESOLUTIONS =
	{
		new Vector2I(1280, 720),
		new Vector2I(1920, 1080),
		new Vector2I(2560, 1440)
	};
	
	private static readonly int[] FPS = 
	[
		0,
		30,
		60,
		120,
		144,
		165,
		240,
		360,
	];
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		data = new SaveData("user://settings.cfg");
		
		Button upButton = GetNode<Button>("Panel/HBoxContainer/up");
		upButton.Pressed += OnUpPressed;
		
		OptionButton display_modeOptionButton = GetNode<OptionButton>("Panel/VBoxContainer/display_mode");
		foreach (var option in DISPLAY_MODES)
		{
			display_modeOptionButton.AddItem(option.Label);
		}
		display_modeOptionButton.ItemSelected += OnDisplayModeSelected;
		int saved_display_mode = data.Get(SECTION, "display_mode", 0).AsInt32();
		display_modeOptionButton.Select(saved_display_mode);
		DisplayServer.WindowSetMode(DISPLAY_MODES[saved_display_mode].Mode);
		
		
		OptionButton resolutionOptionButton = GetNode<OptionButton>("Panel/VBoxContainer/resolution");
		foreach (Vector2I res in RESOLUTIONS)
		{
			resolutionOptionButton.AddItem($"{res.X} x {res.Y}");
		}
		resolutionOptionButton.ItemSelected += OnResolutionSelected;
		int saved_resolution = data.Get(SECTION, "resolution", 0).AsInt32();
		resolutionOptionButton.Select(saved_resolution);
		DisplayServer.WindowSetSize(RESOLUTIONS[saved_resolution]);
		
		OptionButton fpsOptionButton = GetNode<OptionButton>("Panel/VBoxContainer/fps");
		foreach (int fps in FPS)
		{
			fpsOptionButton.AddItem(fps == 0 ? "Unlimited" : $"{fps} FPS");
		}
		fpsOptionButton.ItemSelected += OnFpsSelected;
		int saved_fps = data.Get(SECTION, "fps", 0).AsInt32();
		fpsOptionButton.Select(saved_fps);
		Engine.MaxFps = FPS[saved_fps];
	}
	
	private void OnUpPressed() 
	{
		GetTree().ChangeSceneToFile("res://scenes/ui/main_menu/settings/settings.tscn");
	}
	
	private void OnDisplayModeSelected(long index) 
	{
		data.Set(SECTION, "display_mode", (int)index);
		DisplayServer.WindowSetMode(DISPLAY_MODES[(int)index].Mode);
	}
	
	private void OnResolutionSelected(long index) 
	{
		data.Set(SECTION, "resolution", (int)index);
		DisplayServer.WindowSetSize(RESOLUTIONS[(int)index]);
	}
	
	private void OnFpsSelected(long index) 
	{
		data.Set(SECTION, "fps", (int)index);
		Engine.MaxFps = FPS[(int)index];
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
