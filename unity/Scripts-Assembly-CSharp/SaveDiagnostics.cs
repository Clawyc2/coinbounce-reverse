using System;

public static class SaveDiagnostics
{
	private const string ErrorKey = "CoinGame_SaveDiag_LastError";

	public static string LastWriteInfo { get; private set; }

	public static string LastLoadInfo { get; private set; }

	public static string SessionError { get; private set; }

	public static string PreviousSessionError => null;

	public static void RecordWrite(int jsonLength)
	{
	}

	public static void RecordLoad(string info)
	{
	}

	public static void RecordError(string step, Exception e)
	{
	}

	public static void ClearPreviousError()
	{
	}
}
