public class GameSaveService
{
	private const string SAVE_KEY = "CoinGame_SaveData";

	private const string BACKUP_KEY = "CoinGame_SaveData_Backup";

	public bool HasSaveKey => false;

	public void Save(SaveData data)
	{
	}

	public void Delete()
	{
	}

	public SaveData Load()
	{
		return null;
	}

	private static SaveData TryParse(string key, string label)
	{
		return null;
	}
}
