using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T211 : T15
{
	private ItfHmark fld_1435;

	private ItfHmark fld_1436;

	public T211()
	{
		_ = 6;
		if (8 == 0)
		{
		}
	}

	public override string mth_1189()
	{
		_ = -1;
		if (7 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (Regex.IsMatch(p_0, "^\\d{13}$"))
		{
			if (6u != 0)
			{
				base.mth_1190(p_0);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	public ItfHmark mth_1436()
	{
		_ = -1;
		if (6 == 0)
		{
		}
		return fld_1435;
	}

	public void mth_1437(ItfHmark p_0)
	{
		if (7u != 0)
		{
			fld_1435 = p_0;
		}
	}

	public ItfHmark mth_1438()
	{
		_ = 3;
		if (4 == 0)
		{
		}
		return fld_1436;
	}

	public void mth_1439(ItfHmark p_0)
	{
		if (0 == 0)
		{
			fld_1436 = p_0;
		}
	}

	protected override void mth_1275()
	{
		string text2;
		try
		{
			int num = mth_1274();
			int num2;
			if (4u != 0)
			{
				num2 = num;
			}
			char c = char.Parse(num2.ToString(CultureInfo.InvariantCulture));
			char c2;
			if (8u != 0)
			{
				c2 = c;
			}
			string text = base.mth_1189() + c2;
			if (7u != 0)
			{
				text2 = text;
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		if (5u != 0)
		{
			mth_1229("nnnn", "bwbw");
		}
		for (int i = 0; i < text2.Length; i += 2)
		{
			string text3 = (string)fld_1318[text2[i]];
			string text4 = (string)fld_1318[text2[i + 1]];
			for (int j = 0; j < 5; j++)
			{
				mth_1229(text3[j].ToString(CultureInfo.InvariantCulture), "b");
				mth_1229(text4[j].ToString(CultureInfo.InvariantCulture), "w");
			}
		}
		mth_1229("wnn", "bwb");
		if (mth_1201())
		{
			mth_1186(text2[0] + " " + text2.Substring(1, 2) + " " + text2.Substring(3, 5) + " " + text2.Substring(8, 5) + " " + text2.Substring(13));
		}
	}
}
