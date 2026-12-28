using Neodynamic.SDK.Barcode;

internal class T175 : T3
{
	private string fld_1313;

	public T175()
	{
		string empty = string.Empty;
		if (3u != 0)
		{
			fld_1313 = empty;
		}
		if (7u != 0)
		{
			mth_1204(p_0: true);
		}
		if (7u != 0)
		{
			mth_7(T214.fld_1694);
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
		if (T172.mth_1250(p_0, "^(\\d{19}|\\d{20})$"))
		{
			if (p_0.Length == 19)
			{
				int num = T172.mth_1242(p_0);
				int num2 = default;
				if (0 == 0)
				{
					num2 = num;
				}
				string text = p_0 + num2;
				if (5u != 0)
				{
					fld_1313 = text;
				}
			}
			else if (2u != 0)
			{
				fld_1313 = p_0;
			}
			base.mth_1190(fld_1313);
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_11()
	{
		if (3u != 0)
		{
			base.mth_11();
		}
		if (mth_1201())
		{
			string p_ = fld_1313.Substring(0, 4) + " " + fld_1313.Substring(4, 4) + " " + fld_1313.Substring(8, 4) + " " + fld_1313.Substring(12, 4) + " " + fld_1313.Substring(16);
			if (4u != 0)
			{
				mth_1186(p_);
			}
		}
	}
}
