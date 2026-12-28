using System;
using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T103 : T172
{
	private Hashtable fld_856;

	private static string fld_857;

	private static string fld_858;

	public T103()
	{
		if (4u != 0)
		{
			mth_359();
		}
	}

	static T103()
	{
		if (8u != 0)
		{
			fld_857 = "bwbwbw";
		}
		if (true)
		{
			fld_858 = "^[0-9\\-]*$";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_858))
		{
			throw new BarcodeException(11000);
		}
		if (true)
		{
			base.mth_1226();
		}
		mth_358();
	}

	public string mth_357()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			int num;
			if (8u != 0)
			{
				num = 1;
			}
			int num2;
			if (8u != 0)
			{
				num2 = 0;
			}
			int num3 = mth_1189().Length - 1;
			int num4;
			if (4u != 0)
			{
				num4 = num3;
			}
			while (num4 >= 0)
			{
				int num5;
				if (mth_1189()[num4] != '-')
				{
					char c = mth_1189()[num4];
					char c2;
					if (true)
					{
						c2 = c;
					}
					num5 = int.Parse(c2.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				else
				{
					num5 = 10;
				}
				int num6 = num5;
				num2 += num6 * num;
				if (++num == 11)
				{
					num = 1;
				}
				num4--;
			}
			int num7 = num2 % 11;
			string text = ((num7 == 10) ? "-" : num7.ToString(CultureInfo.InvariantCulture));
			if (mth_1189().Length <= 10)
			{
				return text;
			}
			num2 = num7;
			num = 2;
			for (int num8 = mth_1189().Length - 1; num8 >= 0; num8--)
			{
				int num9 = ((mth_1189()[num8] == '-') ? 10 : int.Parse(mth_1189()[num8].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture));
				num2 += num9 * num;
				if (++num == 10)
				{
					num = 1;
				}
			}
			int num10 = num2 % 11;
			string text2 = ((num10 == 10) ? "-" : num10.ToString(CultureInfo.InvariantCulture));
			return text + text2;
		}
		throw new BarcodeException(13000);
	}

	protected virtual void mth_358()
	{
		string p_ = fld_857;
		if (true)
		{
			mth_1229("nnwwnn", p_);
		}
		string text = mth_1189();
		string text2;
		if (uint.MaxValue != 0)
		{
			text2 = text;
		}
		if (mth_1203())
		{
			try
			{
				string p_2 = mth_357();
				if (4u != 0)
				{
					mth_1188(p_2);
				}
				text2 += mth_1187().ToString();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		for (int i = 0; i < text2.Length; i++)
		{
			string p_3 = (string)fld_856[text2[i]] + "n";
			mth_1229(p_3, fld_857);
		}
		mth_1229("nnwwn", "bwbwb");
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

	private void mth_359()
	{
		Hashtable hashtable = new Hashtable();
		if (8u != 0)
		{
			fld_856 = hashtable;
		}
		fld_856.Add('0', "nnnnw");
		fld_856.Add('1', "wnnnw");
		fld_856.Add('2', "nwnnw");
		fld_856.Add('3', "wwnnn");
		fld_856.Add('4', "nnwnw");
		fld_856.Add('5', "wnwnn");
		fld_856.Add('6', "nwwnn");
		fld_856.Add('7', "nnnww");
		fld_856.Add('8', "wnnwn");
		fld_856.Add('9', "wnnnn");
		fld_856.Add('-', "nnwnn");
	}
}
