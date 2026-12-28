using Neodynamic.SDK.Barcode;

internal class T173 : T3
{
	private string fld_1306;

	public T173()
	{
		string empty = string.Empty;
		if (uint.MaxValue != 0)
		{
			fld_1306 = empty;
		}
		if (true)
		{
			mth_1204(p_0: true);
		}
		if (3u != 0)
		{
			mth_7(T214.fld_1694);
		}
	}

	public override string mth_1189()
	{
		_ = 0;
		if (4 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (T172.mth_1250(p_0, "^\\d{18}$"))
		{
			if (5u != 0)
			{
				fld_1306 = p_0;
			}
			if (2u != 0)
			{
				base.mth_1190(p_0);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_11()
	{
		if (5u != 0)
		{
			base.mth_11();
		}
		if (mth_1201())
		{
			string p_ = fld_1306.Substring(0, 2) + "." + fld_1306.Substring(2, 2) + "." + fld_1306.Substring(4, 6) + "." + fld_1306.Substring(10);
			if (2u != 0)
			{
				mth_1186(p_);
			}
		}
	}
}
