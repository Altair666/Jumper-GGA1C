using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T194 : T15
{
	public T194()
	{
		_ = -1;
		if (8 == 0)
		{
		}
	}

	public override string mth_1189()
	{
		_ = 4;
		if (7 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (Regex.IsMatch(p_0, "(^\\d{9}$)|(^\\d{10}$)"))
		{
			if (true)
			{
				base.mth_1190(p_0);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_1275()
	{
		try
		{
			int num = T172.mth_1244(mth_1189());
			int num2;
			if (true)
			{
				num2 = num;
			}
			string p_ = base.mth_1189() + num2;
			if (uint.MaxValue != 0)
			{
				base.mth_1190(p_);
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		if (0 == 0)
		{
			mth_1229("nnnn", "bwbw");
		}
		for (int i = 0; i < mth_1189().Length; i += 2)
		{
			string text = (string)fld_1318[mth_1189()[i]];
			string text2 = (string)fld_1318[mth_1189()[i + 1]];
			for (int j = 0; j < 5; j++)
			{
				mth_1229(text[j].ToString(CultureInfo.InvariantCulture), "b");
				mth_1229(text2[j].ToString(CultureInfo.InvariantCulture), "w");
			}
		}
		mth_1229("wnn", "bwb");
		if (mth_1201())
		{
			mth_1186(mth_1189());
		}
	}
}
