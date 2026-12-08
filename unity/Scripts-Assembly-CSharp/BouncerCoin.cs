public class BouncerCoin : SpecialCoin
{
	public override int GetIncome()
	{
		return 0;
	}

	protected override void OnPadPayout(BouncePad bouncePad, int income)
	{
	}
}
