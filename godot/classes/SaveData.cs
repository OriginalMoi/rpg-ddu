using Godot;

public class SaveData
{
	public string dataPath;
	
	public SaveData(string path) 
	{
		dataPath = path;
	}
	
	public void Set(string section, string key, Variant value) 
	{
		var cfg = new ConfigFile();
		cfg.Load(dataPath);
		cfg.SetValue(section, key, value);
		cfg.Save(dataPath);
	}
	
	public Variant Get(string section, string key, Variant fallback) 
	{
		var cfg = new ConfigFile();
		cfg.Load(dataPath);
		return cfg.GetValue(section, key, fallback);
	}
}
