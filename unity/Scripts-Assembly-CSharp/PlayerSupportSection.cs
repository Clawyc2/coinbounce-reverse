using Mobsmile.Settings;

public sealed class PlayerSupportSection : IContactUsSection
{
	private const string SaveKey = "CoinGame_SaveData";

	public string Title => null;

	public string Read()
	{
		return null;
	}

	private static bool TryParse(string json, out SaveData data)
	{
		data = null;
		return false;
	}

	private static string Or(string value)
	{
		return null;
	}
}
