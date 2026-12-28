using Neodynamic.SDK.Barcode;

internal class T126 : T11
{
	internal static string fld_951;

	private string fld_952;

	public T126()
	{
		string empty = string.Empty;
		if (8u != 0)
		{
			fld_952 = empty;
		}
	}

	static T126()
	{
		if (true)
		{
			fld_951 = "^(99M(\\d{6}[A-Z0-9\\-]{12}|\\d{9}[A-Z0-9\\-]{9}))$";
		}
	}

	public override string mth_1189()
	{
		_ = 7;
		if (2 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (3u != 0)
		{
			fld_952 = p_0;
		}
		if (!T172.mth_1250(fld_952, fld_951))
		{
			throw new BarcodeException(11000);
		}
		if (6u != 0)
		{
			base.mth_1190(p_0);
		}
	}

	protected override void mth_74()
	{
		if (4u != 0)
		{
			mth_1204(p_0: true);
		}
		char c;
		if (2u != 0)
		{
			c = 'Ó';
		}
		string p_ = c + fld_952;
		if (4u != 0)
		{
			base.mth_1190(p_);
		}
		base.mth_74();
		if (mth_1201())
		{
			mth_1186(fld_952);
		}
	}
}
