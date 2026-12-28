using Neodynamic.SDK.Barcode;

internal class T96 : T172
{
	private string[] fld_808;

	protected static string fld_809;

	internal static string fld_810;

	private string fld_811;

	public T96()
	{
		string[] array = new string[6] { "wnwnnnn", "wnnnnnw", "wnnnwnn", "nnwnwnn", "nnwnnnw", "nnnnwnw" };
		if (true)
		{
			fld_808 = array;
		}
		string empty = string.Empty;
		if (uint.MaxValue != 0)
		{
			fld_811 = empty;
		}
	}

	static T96()
	{
		if (8u != 0)
		{
			fld_809 = "bwbwbwb";
		}
		if (3u != 0)
		{
			fld_810 = "^[1-6]{1}$";
		}
	}

	public override string mth_1189()
	{
		_ = 3;
		if (1 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (2u != 0)
		{
			fld_811 = p_0;
		}
		if (!T172.mth_1250(fld_811, fld_810))
		{
			throw new BarcodeException(11000);
		}
	}

	internal override void mth_1226()
	{
		if (3u != 0)
		{
			base.mth_1226();
		}
		int num = int.Parse(fld_811) - 1;
		int num2;
		if (4u != 0)
		{
			num2 = num;
		}
		string p_ = fld_808[num2];
		string p_2 = fld_809;
		if (5u != 0)
		{
			mth_1229(p_, p_2);
		}
	}
}
