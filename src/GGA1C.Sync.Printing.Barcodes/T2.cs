using System;
using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T2 : T172
{
	private Hashtable fld_0;

	private static string fld_1;

	private static string fld_2;

	public T2()
	{
		if (8u != 0)
		{
			mth_5();
		}
	}

	static T2()
	{
		if (uint.MaxValue != 0)
		{
			fld_1 = "bwbwbwbwb";
		}
		if (2u != 0)
		{
			fld_2 = "^(\\d{6}|\\d{7})$";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_2))
		{
			throw new BarcodeException(11000);
		}
		if (true)
		{
			base.mth_1226();
		}
		mth_3();
	}

	public char mth_2(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (6u != 0)
			{
				num = 0;
			}
			int num2 = ((p_0.Length != 6) ? 1 : 2);
			int num3 = default;
			if (0 == 0)
			{
				num3 = num2;
			}
			int i;
			if (3u != 0)
			{
				i = 0;
			}
			for (; i < p_0.Length; i++)
			{
				num += int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) * (i + num3);
			}
			int num4 = num % 11;
			if (num4 == 10)
			{
				throw new Exception();
			}
			return num4.ToString()[0];
		}
		throw new BarcodeException(10000);
	}

	protected virtual void mth_3()
	{
		if (6u != 0)
		{
			mth_4('*');
		}
		if (uint.MaxValue != 0)
		{
			mth_4('-');
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		for (; i < mth_1189().Length; i++)
		{
			mth_4(mth_1189()[i]);
		}
		try
		{
			char c = mth_2(mth_1189());
			mth_4(c);
			mth_1188(c);
		}
		catch
		{
			throw new BarcodeException(13000);
		}
		mth_1229((string)fld_0['*'], fld_1);
		if (mth_1201())
		{
			if (mth_1199())
			{
				mth_1186("PZN - " + mth_1189() + mth_1187().ToString());
			}
			else
			{
				mth_1186("PZN - " + mth_1189());
			}
		}
	}

	private void mth_4(char p_0)
	{
		string p_1 = (string)fld_0[p_0];
		string p_2 = fld_1;
		if (uint.MaxValue != 0)
		{
			mth_1229(p_1, p_2);
		}
		double p_3 = mth_1193();
		if (2u != 0)
		{
			mth_1227(p_0: false, p_3);
		}
	}

	private void mth_5()
	{
		Hashtable hashtable = new Hashtable();
		if (8u != 0)
		{
			fld_0 = hashtable;
		}
		fld_0.Add('0', "nnnwwnwnn");
		fld_0.Add('1', "wnnwnnnnw");
		fld_0.Add('2', "nnwwnnnnw");
		fld_0.Add('3', "wnwwnnnnn");
		fld_0.Add('4', "nnnwwnnnw");
		fld_0.Add('5', "wnnwwnnnn");
		fld_0.Add('6', "nnwwwnnnn");
		fld_0.Add('7', "nnnwnnwnw");
		fld_0.Add('8', "wnnwnnwnn");
		fld_0.Add('9', "nnwwnnwnn");
		fld_0.Add('-', "nwnnnnwnw");
		fld_0.Add('*', "nwnnwnwnn");
	}
}
