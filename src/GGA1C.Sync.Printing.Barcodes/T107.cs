using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T107 : T172
{
	private Supplement fld_892;

	private double fld_893;

	private double fld_894;

	private string fld_895;

	protected Hashtable fld_896;

	protected Hashtable fld_897;

	protected string[] fld_898;

	private bool fld_899;

	private bool fld_900;

	private bool fld_901;

	public T107()
	{
		if (true)
		{
			fld_892 = Supplement.fld_2061;
		}
		if (true)
		{
			fld_893 = 0.1;
		}
		if (6u != 0)
		{
			fld_894 = 0.15;
		}
		fld_895 = string.Empty;
		fld_899 = false;
		mth_437();
	}

	public Supplement mth_419()
	{
		_ = 4;
		if (4 == 0)
		{
		}
		return fld_892;
	}

	public void mth_420(Supplement p_0)
	{
		if (5u != 0)
		{
			fld_892 = p_0;
		}
	}

	public double mth_421()
	{
		_ = 4;
		if (5 == 0)
		{
		}
		return fld_893;
	}

	public void mth_422(double p_0)
	{
		if (4u != 0)
		{
			fld_893 = p_0;
		}
	}

	public double mth_423()
	{
		_ = 5;
		if (8 == 0)
		{
		}
		return fld_894;
	}

	public void mth_424(double p_0)
	{
		if (true)
		{
			fld_894 = p_0;
		}
	}

	public string mth_425()
	{
		_ = 2;
		if (1 == 0)
		{
		}
		return fld_895;
	}

	public void mth_426(string p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_895 = p_0;
		}
	}

	public bool mth_427()
	{
		_ = 0;
		if (2 == 0)
		{
		}
		return fld_899;
	}

	public void mth_428(bool p_0)
	{
		bool flag = p_0;
		if (uint.MaxValue != 0)
		{
			fld_899 = flag;
		}
	}

	public virtual bool mth_429()
	{
		_ = 8;
		if (1 == 0)
		{
		}
		return fld_900;
	}

	public virtual void mth_430(bool p_0)
	{
		bool flag = p_0;
		if (6u != 0)
		{
			fld_900 = flag;
		}
	}

	internal static bool mth_431(char p_0)
	{
		char c = p_0;
		_ = 4;
		if (false)
		{
		}
		if (c != '1')
		{
			char c2 = p_0;
			_ = 8;
			if (5 == 0)
			{
			}
			return c2 == '2';
		}
		return true;
	}

	internal static bool mth_432(char p_0)
	{
		char c = p_0;
		_ = 4;
		if (1 == 0)
		{
		}
		if (c != '7')
		{
			char c2 = p_0;
			_ = 8;
			if (8 == 0)
			{
			}
			return c2 == '8';
		}
		return true;
	}

	public bool mth_433()
	{
		_ = 0;
		if (8 == 0)
		{
		}
		return fld_901;
	}

	public void mth_434(bool p_0)
	{
		bool flag = p_0;
		if (5u != 0)
		{
			fld_901 = flag;
		}
	}

	public static int mth_435(string p_0)
	{
		int num;
		if (6u != 0)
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
		for (int num3 = p_0.Length - 1; num3 >= 0; num3--)
		{
			if (flag)
			{
				num2 += int.Parse(p_0[num3].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
			}
			else
			{
				num += int.Parse(p_0[num3].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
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

	public void mth_436(string p_0)
	{
		if (p_0.Length == 0 || p_0 == string.Empty || p_0 == null)
		{
			return;
		}
		double num = mth_1193() / 13.0;
		double num2;
		if (3u != 0)
		{
			num2 = num;
		}
		double num3 = mth_1221();
		double num4;
		if (8u != 0)
		{
			num4 = num3;
		}
		double p_1 = mth_1213() + fld_894;
		if (true)
		{
			mth_1214(p_1);
		}
		double num5 = mth_1213();
		double p_2;
		if (true)
		{
			p_2 = num5;
		}
		mth_1224().mth_488(p_2);
		double num6 = mth_1211();
		double p_3;
		if (6u != 0)
		{
			p_3 = num6;
		}
		double num7 = ((mth_421() > 0.0) ? mth_421() : 0.0);
		double num8;
		if (3u != 0)
		{
			num8 = num7;
		}
		if (mth_1209())
		{
			double p_4 = mth_1211() - num8;
			if (uint.MaxValue != 0)
			{
				mth_1212(p_4);
			}
		}
		else
		{
			double p_5 = mth_1191() - num8;
			if (true)
			{
				mth_1212(p_5);
			}
		}
		string empty = string.Empty;
		if (4u != 0)
		{
			string text = empty;
		}
		if (fld_892 == Supplement.fld_2062)
		{
			int num10;
			try
			{
				int num9 = int.Parse(p_0, CultureInfo.InvariantCulture);
				if (2u != 0)
				{
					num10 = num9;
				}
			}
			catch
			{
				num10 = 0;
			}
			string text2 = "OO";
			if (num10 % 4 == 1)
			{
				text2 = "OE";
			}
			if (num10 % 4 == 2)
			{
				text2 = "EO";
			}
			if (num10 % 4 == 3)
			{
				text2 = "EE";
			}
			mth_1230("112", "bwb", mth_1211(), num8);
			string text;
			if (text2[0] == 'E')
			{
				if (mth_431(p_0[0]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				else if (mth_432(p_0[0]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				text = (string)fld_896[p_0[0]];
			}
			else
			{
				if (mth_431(p_0[0]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				else if (mth_432(p_0[0]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				text = (string)fld_897[p_0[0]];
			}
			mth_1230(text, "wbwb", mth_1211(), num8);
			mth_1222(num4);
			mth_1230("11", "wb", mth_1211(), num8);
			if (text2[1] == 'E')
			{
				if (mth_431(p_0[1]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				else if (mth_432(p_0[1]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				text = (string)fld_896[p_0[1]];
			}
			else
			{
				if (mth_431(p_0[1]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				else if (mth_432(p_0[1]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				text = (string)fld_897[p_0[1]];
			}
			mth_1230(text, "wbwb", mth_1211(), num8);
			mth_1222(num4);
		}
		else
		{
			bool flag = true;
			int num11 = 0;
			int num12 = 0;
			for (int num13 = p_0.Length - 1; num13 >= 0; num13--)
			{
				if (flag)
				{
					num11 += int.Parse(p_0[num13].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				else
				{
					num12 += int.Parse(p_0[num13].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				flag = !flag;
			}
			string text3 = (num11 * 3 + num12 * 9).ToString(CultureInfo.InvariantCulture);
			string text4 = fld_898[int.Parse(text3.Substring(text3.Length - 1, 1), CultureInfo.InvariantCulture)];
			mth_1230("112", "bwb", mth_1211(), num8);
			for (int i = 0; i < 5; i++)
			{
				string text;
				if (text4[i] == 'E')
				{
					if (mth_431(p_0[i]) && mth_429())
					{
						mth_1222(num4 + num2);
					}
					else if (mth_432(p_0[i]) && mth_429())
					{
						mth_1222(num4 - num2);
					}
					text = (string)fld_896[p_0[i]];
				}
				else
				{
					if (mth_431(p_0[i]) && mth_429())
					{
						mth_1222(num4 - num2);
					}
					else if (mth_432(p_0[i]) && mth_429())
					{
						mth_1222(num4 + num2);
					}
					text = (string)fld_897[p_0[i]];
				}
				mth_1230(text, "wbwb", mth_1211(), num8);
				mth_1222(num4);
				if (i < 4)
				{
					mth_1230("11", "wb", mth_1211(), num8);
				}
			}
		}
		mth_1224().mth_490(mth_1213());
		mth_1212(p_3);
	}

	private void mth_437()
	{
		Hashtable hashtable = new Hashtable();
		if (true)
		{
			fld_896 = hashtable;
		}
		fld_896.Add('0', "1123");
		fld_896.Add('1', "1222");
		fld_896.Add('2', "2212");
		fld_896.Add('3', "1141");
		fld_896.Add('4', "2311");
		fld_896.Add('5', "1321");
		fld_896.Add('6', "4111");
		fld_896.Add('7', "2131");
		fld_896.Add('8', "3121");
		fld_896.Add('9', "2113");
		Hashtable hashtable2 = new Hashtable();
		if (8u != 0)
		{
			fld_897 = hashtable2;
		}
		fld_897.Add('0', "3211");
		fld_897.Add('1', "2221");
		fld_897.Add('2', "2122");
		fld_897.Add('3', "1411");
		fld_897.Add('4', "1132");
		fld_897.Add('5', "1231");
		fld_897.Add('6', "1114");
		fld_897.Add('7', "1312");
		fld_897.Add('8', "1213");
		fld_897.Add('9', "3112");
		string[] array = new string[10] { "EEOOO", "EOEOO", "EOOEO", "EOOOE", "OEEOO", "OOEEO", "OOOEE", "OEOEO", "OEOOE", "OOEOE" };
		if (8u != 0)
		{
			fld_898 = array;
		}
	}
}
