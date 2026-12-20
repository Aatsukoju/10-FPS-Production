namespace METANOIA.autoload;

using Godot;

public partial class LevelManager : Node
{
	public string CurrentLevelPath { get; private set; } = "";
	//level beginning or boss beginning
	public string CheckpointId { get; set; } = "";

	public void LoadLevel(string path)
	{
		CurrentLevelPath = path;
		CheckpointId = "";
		GetTree().ChangeSceneToFile(path);
	}

	public void Respawn()
	{
		GetTree().ReloadCurrentScene();
	}
}
