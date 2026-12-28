using System;
using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T121 : T172
{
	private Hashtable fld_936;

	private static string fld_937;

	private static string fld_938;

	private MsiChecksum fld_939;

	public T121()
	{
		if (5u != 0)
		{
			mth_509();
		}
	}

	static T121()
	{
		if (2u != 0)
		{
			fld_937 = "bwbwbwbw";
		}
		if (6u != 0)
		{
			fld_938 = "^\\d{1,}$";
		}
	}

	public MsiChecksum mth_503()
	{
		_ = 8;
		if (1 == 0)
		{
		}
		return fld_939;
	}

	public void mth_504(MsiChecksum p_0)
	{
		if (3u != 0)
		{
			fld_939 = p_0;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_938))
		{
			throw new BarcodeException(11000);
		}
		if (6u != 0)
		{
			base.mth_1226();
		}
		mth_508();
	}

	public int mth_506(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			string empty = string.Empty;
			string text = default;
			if (0 == 0)
			{
				text = empty;
			}
			bool flag;
			if (uint.MaxValue != 0)
			{
				flag = true;
			}
			int num = default;
			if (0 == 0)
			{
				num = 0;
			}
			for (int num2 = p_0.Length - 1; num2 >= 0; num2--)
			{
				if (!flag)
				{
					num += int.Parse(p_0[num2].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				if (flag)
				{
					text = p_0[num2].ToString(CultureInfo.InvariantCulture) + text;
				}
				flag = !flag;
			}
			text = (long.Parse(text, CultureInfo.InvariantCulture) * 2).ToString(CultureInfo.InvariantCulture);
			for (int num3 = text.Length - 1; num3 >= 0; num3--)
			{
				num += int.Parse(text[num3].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
			}
			int num4 = num % 10;
			if (num4 != 0)
			{
				num4 = 10 - num4;
			}
			return num4;
		}
		throw new BarcodeException(10000);
	}

	public int mth_507(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (true)
			{
				num = 2;
			}
			int num2;
			if (8u != 0)
			{
				num2 = 0;
			}
			int num3 = p_0.Length - 1;
			int num4 = default;
			if (0 == 0)
			{
				num4 = num3;
			}
			while (num4 >= 0)
			{
				num2 += int.Parse(p_0[num4].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) * num;
				num++;
				if (num > 7)
				{
					num = 2;
				}
				num4--;
			}
			int num5 = num2 % 11;
			if (num5 == 10)
			{
				return -1;
			}
			return num5;
		}
		throw new BarcodeException(10000);
	}

	protected virtual void mth_508()
	{
		if (3u != 0)
		{
			mth_1229("wn", "bw");
		}
		int num;
		if (5u != 0)
		{
			num = 0;
		}
		while (num < mth_1189().Length)
		{
			string p_ = (string)fld_936[mth_1189()[num]];
			string p_2 = fld_937;
			if (5u != 0)
			{
				mth_1229(p_, p_2);
			}
			int num2 = num + 1;
			if (6u != 0)
			{
				num = num2;
			}
		}
		if (mth_1203())
		{
			try
			{
				string empty = string.Empty;
				string text;
				if (8u != 0)
				{
					text = empty;
				}
				int num3 = -1;
				if (mth_503() == MsiChecksum.fld_1984)
				{
					text = mth_506(mth_1189()).ToString();
				}
				else if (mth_503() == MsiChecksum.fld_1985)
				{
					text = mth_506(mth_1189()).ToString();
					text += mth_506(mth_1189() + text);
				}
				else if (mth_503() == MsiChecksum.fld_1986)
				{
					num3 = mth_507(mth_1189());
					if (num3 > -1)
					{
						text = num3.ToString();
					}
					text += mth_506(mth_1189() + text);
				}
				for (int i = 0; i < text.Length; i++)
				{
					mth_1229((string)fld_936[text[i]], fld_937);
				}
				mth_1188(text);
			}
			catch (Exception)
			{
				throw new BarcodeException(13000);
			}
		}
		mth_1229("nwn", "bwb");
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

	private void mth_509()
	{
		Hashtable hashtable = new Hashtable();
		if (8u != 0)
		{
			fld_936 = hashtable;
		}
		fld_936.Add('0', "nwnwnwnw");
		fld_936.Add('1', "nwnwnwwn");
		fld_936.Add('2', "nwnwwnnw");
		fld_936.Add('3', "nwnwwnwn");
		fld_936.Add('4', "nwwnnwnw");
		fld_936.Add('5', "nwwnnwwn");
		fld_936.Add('6', "nwwnwnnw");
		fld_936.Add('7', "nwwnwnwn");
		fld_936.Add('8', "wnnwnwnw");
		fld_936.Add('9', "wnnwnwwn");
	}
}
