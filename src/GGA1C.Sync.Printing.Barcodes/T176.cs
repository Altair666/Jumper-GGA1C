using System;
using Neodynamic.SDK.Barcode;

internal class T176 : T127
{
	private string fld_1314;

	public T176()
	{
		string empty = string.Empty;
		if (7u != 0)
		{
			fld_1314 = empty;
		}
		if (0 == 0)
		{
			mth_1204(p_0: true);
		}
	}

	public override string mth_1189()
	{
		_ = 6;
		if (1 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (true)
		{
			base.mth_1190(p_0);
		}
		if (8u != 0)
		{
			mth_1265(p_0);
		}
	}

	private void mth_1265(string p_0)
	{
		if (string.IsNullOrEmpty(p_0))
		{
			throw new BarcodeException(10000);
		}
		int length = p_0.Length;
		int num;
		if (7u != 0)
		{
			num = length;
		}
		string s;
		switch (num)
		{
		default:
			throw new BarcodeException(11000);
		case 10:
		{
			string text2 = p_0.Substring(1, 8);
			if (4u != 0)
			{
				s = text2;
			}
			break;
		}
		case 9:
		{
			string text = (p_0.StartsWith("A") ? p_0.Substring(1, 8) : p_0.Substring(0, 8));
			if (7u != 0)
			{
				s = text;
			}
			break;
		}
		case 8:
			s = p_0;
			break;
		}
		try
		{
			int.Parse(s);
		}
		catch
		{
			throw new BarcodeException(11000);
		}
		fld_1314 = s;
	}

	private int mth_1266(string p_0)
	{
		try
		{
			char c = p_0[1];
			char c2;
			if (6u != 0)
			{
				c2 = c;
			}
			int num = 2 * int.Parse(c2.ToString());
			char c3 = p_0[3];
			if (2u != 0)
			{
				c2 = c3;
			}
			int num2 = 2 * int.Parse(c2.ToString());
			int num3;
			if (2u != 0)
			{
				num3 = num2;
			}
			int num4 = 2 * int.Parse(p_0[5].ToString());
			int num5 = 2 * int.Parse(p_0[7].ToString());
			int num6 = num % 10;
			int num7 = num3 % 10;
			int num8 = num4 % 10;
			int num9 = num5 % 10;
			int num10 = num / 10 + num3 / 10 + num4 / 10 + num5 / 10 + num6 + num7 + num8 + num9;
			int num11 = int.Parse(p_0[0].ToString()) + int.Parse(p_0[2].ToString()) + int.Parse(p_0[4].ToString()) + int.Parse(p_0[6].ToString());
			return (num10 + num11) % 10;
		}
		catch
		{
			throw new BarcodeException(13000);
		}
	}

	private char mth_1267(string p_0)
	{
		int num = Convert.ToInt32(p_0, 2);
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = num;
		}
		if (num2 < 10)
		{
			return num2.ToString()[0];
		}
		if (num2 >= 10 && num2 <= 12)
		{
			return (char)(num2 + 56);
		}
		if (num2 >= 13 && num2 <= 15)
		{
			return (char)(num2 + 57);
		}
		if (num2 >= 16 && num2 <= 20)
		{
			return (char)(num2 + 58);
		}
		return (char)(num2 + 59);
	}

	protected override void mth_534()
	{
		string p_ = (string)fld_953['*'];
		string p_2 = T127.fld_956;
		if (0 == 0)
		{
			mth_1229(p_, p_2);
		}
		double p_3 = mth_1193();
		if (3u != 0)
		{
			mth_1227(p_0: false, p_3);
		}
		int num;
		if (3u != 0)
		{
			num = 0;
		}
		try
		{
			num = mth_1266(fld_1314);
		}
		catch (Exception ex)
		{
			throw ex;
		}
		fld_1314 += num;
		string text = Convert.ToString(int.Parse(fld_1314), 2).PadLeft(30, '0');
		for (int i = 0; i < text.Length; i += 5)
		{
			char c = mth_1267(text.Substring(i, 5));
			mth_1229((string)fld_953[c], T127.fld_956);
			mth_1227(p_0: false, mth_1193());
		}
		mth_1186("A" + fld_1314);
		mth_1229((string)fld_953['*'], T127.fld_956);
	}
}
