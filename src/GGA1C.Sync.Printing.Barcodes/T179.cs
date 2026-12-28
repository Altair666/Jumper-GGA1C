using System;
using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T179 : T172
{
	protected Hashtable fld_1318;

	public static string fld_1319;

	public T179()
	{
		_ = -1;
		if (6 == 0)
		{
		}
		_ = 1;
		if (4 == 0)
		{
		}
		mth_1276();
	}

	static T179()
	{
		if (7u != 0)
		{
			fld_1319 = "^\\d{1,}$";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_1319))
		{
			throw new BarcodeException(11000);
		}
		if (0 == 0)
		{
			base.mth_1226();
		}
		mth_1275();
	}

	public int mth_1274()
	{
		try
		{
			if (mth_1189() != null && mth_1189().Length > 0)
			{
				int num;
				if (2u != 0)
				{
					num = 0;
				}
				int num2 = default;
				if (0 == 0)
				{
					num2 = 0;
				}
				bool flag;
				if (6u != 0)
				{
					flag = true;
				}
				for (int num3 = mth_1189().Length - 1; num3 >= 0; num3--)
				{
					if (flag)
					{
						num2 += int.Parse(mth_1189()[num3].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
					}
					else
					{
						num += int.Parse(mth_1189()[num3].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
					}
					flag = !flag;
				}
				int num4 = (num2 * 3 + num) % 10;
				if (num4 != 0)
				{
					num4 = 10 - num4;
				}
				return num4;
			}
			throw new BarcodeException(13000);
		}
		catch
		{
			throw new BarcodeException(13000);
		}
	}

	protected virtual void mth_1275()
	{
		if (6u != 0)
		{
			mth_1229("wwwwnw", "bwbwbw");
		}
		int i;
		if (7u != 0)
		{
			i = 0;
		}
		for (; i < mth_1189().Length; i++)
		{
			string text = (string)fld_1318[mth_1189()[i]];
			string text2;
			if (2u != 0)
			{
				text2 = text;
			}
			int j;
			if (uint.MaxValue != 0)
			{
				j = 0;
			}
			for (; j < text2.Length; j++)
			{
				mth_1229(text2[j].ToString(CultureInfo.InvariantCulture), "b");
				mth_1229("w", "w");
			}
		}
		if (mth_1203())
		{
			try
			{
				char c = char.Parse(mth_1274().ToString(CultureInfo.InvariantCulture));
				string text3 = (string)fld_1318[c];
				for (int k = 0; k < text3.Length; k++)
				{
					mth_1229(text3[k].ToString(CultureInfo.InvariantCulture), "b");
					mth_1229("w", "w");
				}
				mth_1188(c);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		mth_1229("wwnww", "bwbwb");
		if (mth_1201())
		{
			if (mth_1203() && mth_1199())
			{
				mth_1186(mth_1189() + mth_1187().ToString());
			}
			else
			{
				mth_1186(mth_1189());
			}
		}
	}

	protected virtual void mth_1276()
	{
		Hashtable hashtable = new Hashtable();
		if (7u != 0)
		{
			fld_1318 = hashtable;
		}
		fld_1318.Add('0', "nnwwn");
		fld_1318.Add('1', "wnnnw");
		fld_1318.Add('2', "nwnnw");
		fld_1318.Add('3', "wwnnn");
		fld_1318.Add('4', "nnwnw");
		fld_1318.Add('5', "wnwnn");
		fld_1318.Add('6', "nwwnn");
		fld_1318.Add('7', "nnnww");
		fld_1318.Add('8', "wnnwn");
		fld_1318.Add('9', "nwnwn");
	}
}
