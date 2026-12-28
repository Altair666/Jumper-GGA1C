using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T117 : T15
{
	public T117()
	{
		_ = 2;
		if (6 == 0)
		{
		}
	}

	public override string mth_1189()
	{
		_ = -1;
		if (1 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (Regex.IsMatch(p_0, "^\\d{13}$"))
		{
			if (uint.MaxValue != 0)
			{
				base.mth_1190(p_0);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_1275()
	{
		string text = mth_1189().Replace(".", string.Empty);
		string text2;
		if (uint.MaxValue != 0)
		{
			text2 = text;
		}
		if (mth_1203())
		{
			try
			{
				int num = T172.mth_1243(text2);
				int num2;
				if (5u != 0)
				{
					num2 = num;
				}
				string text3 = text2 + num2;
				if (3u != 0)
				{
					text2 = text3;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		if (4u != 0)
		{
			mth_1229("nnnn", "bwbw");
		}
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
			mth_1186(text2.Substring(0, 5) + "." + text2.Substring(5, 3) + "." + text2.Substring(8, 3) + "." + text2.Substring(11, 2) + " " + text2.Substring(13));
		}
	}
}
