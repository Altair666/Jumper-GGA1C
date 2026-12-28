using System;
using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T200 : T172
{
	private Hashtable fld_1402;

	private Hashtable fld_1403;

	private string[] fld_1404;

	private bool fld_1405;

	private static string fld_1406;

	private static string fld_1407;

	private static string fld_1408;

	public T200()
	{
		if (4u != 0)
		{
			fld_1405 = true;
		}
		if (uint.MaxValue != 0)
		{
			mth_1398();
		}
		if (0 == 0)
		{
			mth_1399();
		}
		mth_1400();
	}

	static T200()
	{
		if (true)
		{
			fld_1406 = "bwbwbw";
		}
		if (2u != 0)
		{
			fld_1407 = "^[0-9A-Z\\-.$/\\+%\\*\\s]*$";
		}
		if (2u != 0)
		{
			fld_1408 = "^[\\000-\\177]*$";
		}
	}

	public bool mth_1391()
	{
		_ = 7;
		if (false)
		{
		}
		return fld_1405;
	}

	public void mth_1392(bool p_0)
	{
		bool flag = p_0;
		if (uint.MaxValue != 0)
		{
			fld_1405 = flag;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!mth_1394(mth_1189()))
		{
			throw new BarcodeException(11000);
		}
		if (2u != 0)
		{
			base.mth_1226();
		}
		mth_1396();
	}

	public bool mth_1394(string p_0)
	{
		_ = 7;
		if (-1 == 0)
		{
		}
		if (fld_1405)
		{
			_ = 6;
			if (1 == 0)
			{
			}
			return Regex.IsMatch(p_0, fld_1408);
		}
		_ = 0;
		if (3 == 0)
		{
		}
		return Regex.IsMatch(p_0, fld_1407);
	}

	public string mth_1395()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2;
			if (5u != 0)
			{
				arrayList2 = arrayList;
			}
			int num = mth_1189().Length - 1;
			int num2;
			if (2u != 0)
			{
				num2 = num;
			}
			char c2 = default;
			while (num2 >= 0)
			{
				string obj = fld_1404[mth_1234(mth_1189()[num2])];
				string text;
				if (6u != 0)
				{
					text = obj;
				}
				if (text.Length == 3)
				{
					Hashtable hashtable = fld_1403;
					char c = text[2];
					if (0 == 0)
					{
						c2 = c;
					}
					arrayList2.Add((int)hashtable[c2.ToString(CultureInfo.InvariantCulture)]);
					arrayList2.Add((int)fld_1403[text.Substring(0, 2)]);
				}
				else
				{
					Hashtable hashtable2 = fld_1403;
					char c3 = text[0];
					if (0 == 0)
					{
						c2 = c3;
					}
					arrayList2.Add((int)hashtable2[c2.ToString(CultureInfo.InvariantCulture)]);
				}
				int num3 = num2 - 1;
				if (uint.MaxValue != 0)
				{
					num2 = num3;
				}
			}
			int[] array = (int[])arrayList2.ToArray(typeof(int));
			int[] array2;
			if (uint.MaxValue != 0)
			{
				array2 = array;
			}
			int num4 = 1;
			int num5 = 2;
			int num6 = 0;
			int num7 = 0;
			for (int i = 0; i < array2.Length; i++)
			{
				num6 += array2[i] * num4;
				num7 += array2[i] * num5;
				num4++;
				num5++;
				if (num4 > 20)
				{
					num4 = 1;
				}
				if (num5 > 15)
				{
					num5 = 1;
				}
			}
			int num8 = num6 % 47;
			int num9 = (num7 + num6) % 47;
			bool flag = true;
			string text2 = "0";
			if (num8 != 0)
			{
				flag = false;
				foreach (string key in fld_1403.Keys)
				{
					if ((int)fld_1403[key] == num8)
					{
						text2 = key;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				throw new BarcodeException(13000);
			}
			string text4 = "0";
			if (num9 != 0)
			{
				flag = false;
				foreach (string key2 in fld_1403.Keys)
				{
					if ((int)fld_1403[key2] == num9)
					{
						text4 = key2;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				throw new BarcodeException(13000);
			}
			return text2 + text4;
		}
		throw new BarcodeException(13000);
	}

	protected virtual void mth_1396()
	{
		string p_ = fld_1406;
		if (3u != 0)
		{
			mth_1229("111141", p_);
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		for (; i < mth_1189().Length; i++)
		{
			if (fld_1405)
			{
				string obj = fld_1404[mth_1234(mth_1189()[i])];
				string text;
				if (6u != 0)
				{
					text = obj;
				}
				string text3;
				if (text.Length == 3)
				{
					string text2 = text.Substring(0, 2);
					if (true)
					{
						text3 = text2;
					}
					string p_2 = text3;
					if (8u != 0)
					{
						mth_1397(p_2);
					}
					char c = text[2];
					char c2;
					if (2u != 0)
					{
						c2 = c;
					}
					text3 = c2.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					text3 = text[0].ToString(CultureInfo.InvariantCulture);
				}
				mth_1397(text3);
			}
			else
			{
				mth_1397(mth_1189()[i].ToString(CultureInfo.InvariantCulture));
			}
		}
		if (mth_1203())
		{
			try
			{
				string text4 = mth_1395();
				string text5 = string.Empty;
				string text6 = string.Empty;
				switch (text4.Length)
				{
				case 2:
					text5 = text4[0].ToString();
					text6 = text4[1].ToString();
					break;
				case 3:
					if (text4[0] == '_')
					{
						text5 = text4.Substring(0, 2);
						text6 = text4.Substring(2, 1);
					}
					else
					{
						text5 = text4.Substring(0, 1);
						text6 = text4.Substring(1, 2);
					}
					break;
				case 4:
					text5 = text4.Substring(0, 2);
					text6 = text4.Substring(2, 2);
					break;
				}
				mth_1229((string)fld_1402[text5], fld_1406);
				mth_1229((string)fld_1402[text6], fld_1406);
				mth_1188(text5.Substring(0, 1) + text6.Substring(0, 1));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		mth_1229("1111411", fld_1406 + "b");
		if (mth_1201())
		{
			string text7 = mth_1189();
			if (mth_1203() && mth_1199())
			{
				text7 += mth_1187().ToString();
			}
			if (mth_1197())
			{
				text7 = "*" + text7 + "*";
			}
			mth_1186(text7);
		}
	}

	private void mth_1397(string p_0)
	{
		string p_1 = (string)fld_1402[p_0];
		string p_2 = fld_1406;
		if (6u != 0)
		{
			mth_1229(p_1, p_2);
		}
	}

	private void mth_1398()
	{
		Hashtable hashtable = new Hashtable();
		if (uint.MaxValue != 0)
		{
			fld_1402 = hashtable;
		}
		fld_1402.Add("0", "131112");
		fld_1402.Add("1", "111213");
		fld_1402.Add("2", "111312");
		fld_1402.Add("3", "111411");
		fld_1402.Add("4", "121113");
		fld_1402.Add("5", "121212");
		fld_1402.Add("6", "121311");
		fld_1402.Add("7", "111114");
		fld_1402.Add("8", "131211");
		fld_1402.Add("9", "141111");
		fld_1402.Add("A", "211113");
		fld_1402.Add("B", "211212");
		fld_1402.Add("C", "211311");
		fld_1402.Add("D", "221112");
		fld_1402.Add("E", "221211");
		fld_1402.Add("F", "231111");
		fld_1402.Add("G", "112113");
		fld_1402.Add("H", "112212");
		fld_1402.Add("I", "112311");
		fld_1402.Add("J", "122112");
		fld_1402.Add("K", "132111");
		fld_1402.Add("L", "111123");
		fld_1402.Add("M", "111222");
		fld_1402.Add("N", "111321");
		fld_1402.Add("O", "121122");
		fld_1402.Add("P", "131121");
		fld_1402.Add("Q", "212112");
		fld_1402.Add("R", "212211");
		fld_1402.Add("S", "211122");
		fld_1402.Add("T", "211221");
		fld_1402.Add("U", "221121");
		fld_1402.Add("V", "222111");
		fld_1402.Add("W", "112122");
		fld_1402.Add("X", "112221");
		fld_1402.Add("Y", "122121");
		fld_1402.Add("Z", "123111");
		fld_1402.Add("-", "121131");
		fld_1402.Add(".", "311112");
		fld_1402.Add(" ", "311211");
		fld_1402.Add("$", "321111");
		fld_1402.Add("/", "112131");
		fld_1402.Add("+", "113121");
		fld_1402.Add("%", "211131");
		fld_1402.Add("_1", "121221");
		fld_1402.Add("_2", "312111");
		fld_1402.Add("_3", "311121");
		fld_1402.Add("_4", "122211");
	}

	private void mth_1399()
	{
		Hashtable hashtable = new Hashtable();
		if (4u != 0)
		{
			fld_1403 = hashtable;
		}
		fld_1403.Add("0", 0);
		fld_1403.Add("1", 1);
		fld_1403.Add("2", 2);
		fld_1403.Add("3", 3);
		fld_1403.Add("4", 4);
		fld_1403.Add("5", 5);
		fld_1403.Add("6", 6);
		fld_1403.Add("7", 7);
		fld_1403.Add("8", 8);
		fld_1403.Add("9", 9);
		fld_1403.Add("A", 10);
		fld_1403.Add("B", 11);
		fld_1403.Add("C", 12);
		fld_1403.Add("D", 13);
		fld_1403.Add("E", 14);
		fld_1403.Add("F", 15);
		fld_1403.Add("G", 16);
		fld_1403.Add("H", 17);
		fld_1403.Add("I", 18);
		fld_1403.Add("J", 19);
		fld_1403.Add("K", 20);
		fld_1403.Add("L", 21);
		fld_1403.Add("M", 22);
		fld_1403.Add("N", 23);
		fld_1403.Add("O", 24);
		fld_1403.Add("P", 25);
		fld_1403.Add("Q", 26);
		fld_1403.Add("R", 27);
		fld_1403.Add("S", 28);
		fld_1403.Add("T", 29);
		fld_1403.Add("U", 30);
		fld_1403.Add("V", 31);
		fld_1403.Add("W", 32);
		fld_1403.Add("X", 33);
		fld_1403.Add("Y", 34);
		fld_1403.Add("Z", 35);
		fld_1403.Add("-", 36);
		fld_1403.Add(".", 37);
		fld_1403.Add(" ", 38);
		fld_1403.Add("$", 39);
		fld_1403.Add("/", 40);
		fld_1403.Add("+", 41);
		fld_1403.Add("%", 42);
		fld_1403.Add("_1", 43);
		fld_1403.Add("_2", 44);
		fld_1403.Add("_3", 45);
		fld_1403.Add("_4", 46);
		fld_1403.Add("*", 0);
	}

	private void mth_1400()
	{
		string[] array = new string[128]
		{
			"_2U", "_1A", "_1B", "_1C", "_1D", "_1E", "_1F", "_1G", "_1H", "_1I",
			"_1J", "_1K", "_1L", "_1M", "_1N", "_1O", "_1P", "_1Q", "_1R", "_1S",
			"_1T", "_1U", "_1V", "_1W", "_1X", "_1Y", "_1Z", "_2A", "_2B", "_2C",
			"_2D", "_2E", " ", "_3A", "_3B", "_3C", "_3D", "_3E", "_3F", "_3G",
			"_3H", "_3I", "_3J", "_3K", "_3L", "-", ".", "_3O", "0", "1",
			"2", "3", "4", "5", "6", "7", "8", "9", "_3Z", "_2F",
			"_2G", "_2H", "_2I", "_2J", "_2V", "A", "B", "C", "D", "E",
			"F", "G", "H", "I", "J", "K", "L", "M", "N", "O",
			"P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y",
			"Z", "_2K", "_2L", "_2M", "_2N", "_2O", "_2W", "_4A", "_4B", "_4C",
			"_4D", "_4E", "_4F", "_4G", "_4H", "_4I", "_4J", "_4K", "_4L", "_4M",
			"_4N", "_4O", "_4P", "_4Q", "_4R", "_4S", "_4T", "_4U", "_4V", "_4W",
			"_4X", "_4Y", "_4Z", "_2P", "_2Q", "_2R", "_2S", "_2T"
		};
		if (5u != 0)
		{
			fld_1404 = array;
		}
	}
}
