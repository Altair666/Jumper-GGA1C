using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T192 : T15
{
	public T192()
	{
		_ = 0;
		if (6 == 0)
		{
		}
	}

	public override string mth_1189()
	{
		_ = 1;
		if (2 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (Regex.IsMatch(p_0, "^\\d{11}$"))
		{
			if (4u != 0)
			{
				base.mth_1190(p_0);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_1275()
	{
		string text = mth_1189();
		string text2;
		if (uint.MaxValue != 0)
		{
			text2 = text;
		}
		try
		{
			int num = T172.mth_1246(text2);
			int num2;
			if (3u != 0)
			{
				num2 = num;
			}
			string text3 = text2 + num2;
			if (5u != 0)
			{
				text2 = text3;
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		mth_1229("nnnn", "bwbw");
		for (int i = 0; i < text2.Length; i += 2)
		{
			string text4 = (string)fld_1318[text2[i]];
			string text5 = (string)fld_1318[text2[i + 1]];
			for (int j = 0; j < 5; j++)
			{
				mth_1229(text4[j].ToString(CultureInfo.InvariantCulture), "b");
				mth_1229(text5[j].ToString(CultureInfo.InvariantCulture), "w");
			}
		}
		mth_1229("wnn", "bwb");
		if (mth_1201())
		{
			mth_1186(text2.Substring(0, 11) + "-" + text2.Substring(11));
		}
	}
}
