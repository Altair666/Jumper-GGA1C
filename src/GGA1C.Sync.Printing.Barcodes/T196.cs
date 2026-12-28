using Neodynamic.SDK.Barcode;

internal class T196 : T172
{
	private string fld_1391;

	private static string fld_1392;

	internal string fld_1393;

	public T196()
	{
		string empty = string.Empty;
		if (4u != 0)
		{
			fld_1391 = empty;
		}
		string empty2 = string.Empty;
		if (0 == 0)
		{
			fld_1393 = empty2;
		}
	}

	static T196()
	{
		if (6u != 0)
		{
			fld_1392 = "^(11|87|45|92|59|62|44)\\d{8}[0-9A-Za-z\\s#]*$";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_1392))
		{
			throw new BarcodeException(11000);
		}
		if (0 == 0)
		{
			base.mth_1226();
		}
		mth_1377();
	}

	protected virtual void mth_1377()
	{
		string text = T99.mth_298(mth_1189(), out fld_1393);
		string text2 = default;
		if (0 == 0)
		{
			text2 = text;
		}
		if (text2 != null)
		{
			int i = default;
			if (0 == 0)
			{
				i = 0;
			}
			for (; i < text2.Length; i++)
			{
				char p_ = text2[i];
				if (4u != 0)
				{
					mth_1241(p_);
				}
			}
		}
		if (mth_1189().Length > 10)
		{
			fld_1391 = mth_1189().Substring(0, 2) + " " + mth_1189().Substring(2, 8) + " " + mth_1189().Substring(10);
		}
		else
		{
			fld_1391 = mth_1189().Substring(0, 2) + " " + mth_1189().Substring(2, 8);
		}
		mth_1188(" " + fld_1393);
		mth_1186(fld_1391);
	}
}
