using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T204 : T107
{
	private int fld_1414;

	public T204(int _0002)
	{
		if (true)
		{
			fld_1414 = 2;
		}
		if (_0002 != 2 && _0002 != 5)
		{
			if (0 == 0)
			{
				fld_1414 = 2;
			}
		}
		else if (2u != 0)
		{
			fld_1414 = _0002;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		double num = mth_1193() / 13.0;
		double num2;
		if (8u != 0)
		{
			num2 = num;
		}
		double num3 = mth_1221();
		double num4;
		if (true)
		{
			num4 = num3;
		}
		if (6u != 0)
		{
			base.mth_1226();
		}
		string text = mth_1189().PadLeft(fld_1414, '0').Substring(0, fld_1414);
		string text2;
		if (5u != 0)
		{
			text2 = text;
		}
		if (fld_1414 == 2)
		{
			if (3u != 0)
			{
				mth_420(Supplement.fld_2062);
			}
		}
		else if (0 == 0)
		{
			mth_420(Supplement.fld_2063);
		}
		string empty = string.Empty;
		if (3u != 0)
		{
			string text3 = empty;
		}
		if (mth_419() == Supplement.fld_2062)
		{
			int num6;
			try
			{
				int num5 = int.Parse(text2, CultureInfo.InvariantCulture);
				if (6u != 0)
				{
					num6 = num5;
				}
			}
			catch
			{
				throw new BarcodeException(11002);
			}
			string text4;
			if (8u != 0)
			{
				text4 = "OO";
			}
			if (num6 % 4 == 1)
			{
				if (4u != 0)
				{
					text4 = "OE";
				}
			}
			if (num6 % 4 == 2)
			{
				text4 = "EO";
			}
			if (num6 % 4 == 3)
			{
				text4 = "EE";
			}
			mth_1229("112", "bwb");
			string text3;
			if (text4[0] == 'E')
			{
				if (T107.mth_431(text2[0]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				else if (T107.mth_432(text2[0]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				text3 = (string)fld_896[text2[0]];
			}
			else
			{
				if (T107.mth_431(text2[0]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				else if (T107.mth_432(text2[0]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				text3 = (string)fld_897[text2[0]];
			}
			mth_1229(text3, "wbwb");
			mth_1222(num4);
			mth_1229("11", "wb");
			if (text4[1] == 'E')
			{
				if (T107.mth_431(text2[1]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				else if (T107.mth_432(text2[1]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				text3 = (string)fld_896[text2[1]];
			}
			else
			{
				if (T107.mth_431(text2[1]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				else if (T107.mth_432(text2[1]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				text3 = (string)fld_897[text2[1]];
			}
			mth_1229(text3, "wbwb");
			mth_1222(num4);
		}
		else
		{
			bool flag = true;
			int num7 = 0;
			int num8 = 0;
			for (int num9 = text2.Length - 1; num9 >= 0; num9--)
			{
				if (flag)
				{
					num7 += int.Parse(text2[num9].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				else
				{
					num8 += int.Parse(text2[num9].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				flag = !flag;
			}
			string text5 = (num7 * 3 + num8 * 9).ToString(CultureInfo.InvariantCulture);
			string text6 = fld_898[int.Parse(text5.Substring(text5.Length - 1, 1), CultureInfo.InvariantCulture)];
			mth_1229("112", "bwb");
			for (int i = 0; i < 5; i++)
			{
				string text3;
				if (text6[i] == 'E')
				{
					if (T107.mth_431(text2[i]) && mth_429())
					{
						mth_1222(num4 + num2);
					}
					else if (T107.mth_432(text2[i]) && mth_429())
					{
						mth_1222(num4 - num2);
					}
					text3 = (string)fld_896[text2[i]];
				}
				else
				{
					if (T107.mth_431(text2[i]) && mth_429())
					{
						mth_1222(num4 - num2);
					}
					else if (T107.mth_432(text2[i]) && mth_429())
					{
						mth_1222(num4 + num2);
					}
					text3 = (string)fld_897[text2[i]];
				}
				mth_1229(text3, "wbwb");
				mth_1222(num4);
				if (i < 4)
				{
					mth_1229("11", "wb");
				}
			}
		}
		if (mth_1201())
		{
			mth_1186(text2);
		}
	}
}
