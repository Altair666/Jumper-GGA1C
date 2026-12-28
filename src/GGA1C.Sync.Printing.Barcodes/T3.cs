using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T3 : T172
{
	private string[] fld_3;

	private int[] fld_4;

	private int[] fld_5;

	private int[] fld_6;

	private T214 fld_7;

	private static string fld_8;

	private static string fld_9;

	private static string fld_10;

	private static string fld_11;

	private static string fld_12;

	public T3()
	{
		if (3u != 0)
		{
			mth_15();
		}
		if (uint.MaxValue != 0)
		{
			fld_7 = T214.fld_1691;
		}
		if (7u != 0)
		{
			mth_1204(p_0: true);
		}
	}

	static T3()
	{
		if (8u != 0)
		{
			fld_8 = "bwbwbw";
		}
		if (5u != 0)
		{
			fld_9 = "^[\\000-\\137\\u012C\\u012D\\u012E\\u012F]*$";
		}
		if (2u != 0)
		{
			fld_10 = "^[\\040-\\177\\u012C\\u012D\\u012E\\u012F]*$";
		}
		fld_11 = "^(([0-9]{2})+?)*$";
		fld_12 = "^[\\000-\\177\\xC9-\\xCB\\u012C\\u012D\\u012E\\u012F]*$";
	}

	public T214 mth_6()
	{
		_ = 6;
		if (5 == 0)
		{
		}
		return fld_7;
	}

	public void mth_7(T214 p_0)
	{
		if (4u != 0)
		{
			fld_7 = p_0;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!mth_9(mth_1189()))
		{
			throw new BarcodeException(11000);
		}
		if (0 == 0)
		{
			base.mth_1226();
		}
		mth_11();
	}

	public bool mth_9(string p_0)
	{
		string empty = string.Empty;
		string pattern;
		if (2u != 0)
		{
			pattern = empty;
		}
		T214 t = fld_7;
		T214 t2;
		if (7u != 0)
		{
			t2 = t;
		}
		switch (t2)
		{
		case T214.fld_1691:
		{
			string text = fld_12;
			if (2u != 0)
			{
				pattern = text;
			}
			break;
		}
		case T214.fld_1692:
			pattern = fld_9;
			break;
		case T214.fld_1693:
			pattern = fld_10;
			break;
		case T214.fld_1694:
			pattern = fld_11;
			break;
		}
		return Regex.IsMatch(p_0, pattern);
	}

	public int mth_10()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			if (8u != 0)
			{
				int num = 0;
			}
			int num2;
			if (uint.MaxValue != 0)
			{
				num2 = 0;
			}
			int[] array = new int[0];
			int[] array2;
			if (8u != 0)
			{
				array2 = array;
			}
			T214 t = fld_7;
			T214 t2 = default;
			if (0 == 0)
			{
				t2 = t;
			}
			switch (t2)
			{
			case T214.fld_1692:
				num2 = 103;
				array2 = fld_4;
				break;
			case T214.fld_1693:
				num2 = 104;
				array2 = fld_5;
				break;
			case T214.fld_1694:
				num2 = 105;
				array2 = fld_6;
				break;
			}
			int num3 = 1;
			int num4 = 0;
			for (int i = 0; i < mth_1189().Length; i++)
			{
				if (fld_7 == T214.fld_1694)
				{
					string text = mth_1189()[i].ToString(CultureInfo.InvariantCulture);
					if (++i < mth_1189().Length)
					{
						text += mth_1189()[i].ToString(CultureInfo.InvariantCulture);
					}
					num4 = int.Parse(text);
					int num = T172.mth_1238(array2, num4);
					if (num == -1)
					{
						throw new BarcodeException(13000);
					}
					num2 += num * num3;
				}
				else
				{
					num4 = mth_1189()[i];
					int num = T172.mth_1238(array2, num4);
					if (num == -1)
					{
						throw new BarcodeException(13000);
					}
					num2 += num * num3;
				}
				num3++;
			}
			int num5 = num2 % 103;
			try
			{
				return array2[num5];
			}
			catch
			{
				throw new BarcodeException(13000);
			}
		}
		throw new BarcodeException(13000);
	}

	protected virtual void mth_11()
	{
		if (fld_7 == T214.fld_1691)
		{
			if (0 == 0)
			{
				mth_13();
			}
		}
		else
		{
			int[] array = new int[0];
			int[] p_;
			if (4u != 0)
			{
				p_ = array;
			}
			T214 t = fld_7;
			T214 t2;
			if (3u != 0)
			{
				t2 = t;
			}
			switch (t2)
			{
			case T214.fld_1692:
			{
				int[] array3 = fld_4;
				if (5u != 0)
				{
					p_ = array3;
				}
				string p_2 = fld_8;
				if (2u != 0)
				{
					mth_1229("211412", p_2);
				}
				break;
			}
			case T214.fld_1693:
			{
				int[] array2 = fld_5;
				if (uint.MaxValue != 0)
				{
					p_ = array2;
				}
				mth_1229("211214", fld_8);
				break;
			}
			case T214.fld_1694:
				p_ = fld_6;
				mth_1229("211232", fld_8);
				break;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < mth_1189().Length; i++)
			{
				if (fld_7 == T214.fld_1694)
				{
					string text = mth_1189()[i].ToString(CultureInfo.InvariantCulture);
					if (++i < mth_1189().Length)
					{
						text += mth_1189()[i].ToString(CultureInfo.InvariantCulture);
					}
					num2 = int.Parse(text);
					if (num != -1)
					{
						mth_1229(fld_3[num2], fld_8);
					}
				}
				else
				{
					num2 = mth_1189()[i];
					num = T172.mth_1238(p_, num2);
					if (num != -1)
					{
						mth_1229(fld_3[num], fld_8);
					}
				}
			}
			try
			{
				int p_3 = mth_10();
				num = T172.mth_1238(p_, p_3);
				if (num != -1)
				{
					mth_1229(fld_3[num], fld_8);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			mth_1229("2331112", "bwbwbwb");
		}
		if (!mth_1201())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num3 = 0;
		for (int j = 0; j < mth_1189().Length; j++)
		{
			num3 = mth_1189()[j];
			if (num3 != 201 && num3 != 202 && num3 != 203 && num3 != 300 && num3 != 301 && num3 != 302 && num3 != 303)
			{
				stringBuilder.Append(mth_1189()[j]);
			}
		}
		mth_1186(stringBuilder.ToString());
	}

	private int mth_12(int p_0)
	{
		int num = default;
		if (0 == 0)
		{
			num = 0;
		}
		while (p_0 < mth_1189().Length && mth_1189()[p_0] >= '0' && mth_1189()[p_0] <= '9')
		{
			int num2 = num + 1;
			if (0 == 0)
			{
				num = num2;
			}
			int num3 = p_0 + 1;
			if (3u != 0)
			{
				p_0 = num3;
			}
		}
		return num;
	}

	private void mth_13()
	{
		char c = mth_1189()[0];
		int num = default;
		if (0 == 0)
		{
			num = c;
		}
		if (num == 201 || num == 202 || num == 203)
		{
			if (true)
			{
				mth_14();
			}
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = default;
		if (0 == 0)
		{
			list2 = list;
		}
		int num2;
		if (true)
		{
			num2 = 0;
		}
		char c2;
		if (6u != 0)
		{
			c2 = 'B';
		}
		int num3;
		if (4u != 0)
		{
			num3 = 104;
		}
		int num4 = mth_12(0);
		int num5;
		if (6u != 0)
		{
			num5 = num4;
		}
		if ((mth_1189().Length == 2 && num5 == 2) || (mth_1189().Length >= 4 && num5 >= 4))
		{
			if (6u != 0)
			{
				c2 = 'C';
			}
			if (true)
			{
				num3 = 105;
			}
			if (num5 % 2 != 0)
			{
				int num6 = num5 - 1;
				if (uint.MaxValue != 0)
				{
					num5 = num6;
				}
			}
			for (int i = 0; i < num5; i += 2)
			{
				num = int.Parse(mth_1189()[i].ToString(CultureInfo.InvariantCulture) + mth_1189()[i + 1].ToString(CultureInfo.InvariantCulture));
				list2.Add(num);
			}
			num2 += num5;
		}
		else if (num < 32)
		{
			c2 = 'A';
			num3 = 103;
			list2.Add(T172.mth_1238(fld_4, num));
			num2++;
		}
		else
		{
			c2 = 'B';
			num3 = 104;
			list2.Add(T172.mth_1238(fld_5, num));
			num2++;
		}
		switch (c2)
		{
		case 'A':
			mth_1229("211412", fld_8);
			break;
		case 'B':
			mth_1229("211214", fld_8);
			break;
		case 'C':
			mth_1229("211232", fld_8);
			break;
		}
		while (num2 < mth_1189().Length)
		{
			switch (c2)
			{
			case 'A':
				num5 = mth_12(num2);
				if (num5 >= 4)
				{
					if (num5 % 2 != 0)
					{
						list2.Add(T172.mth_1238(fld_4, mth_1189()[num2]));
						num5--;
						num2++;
					}
					c2 = 'C';
					list2.Add(99);
					for (int k = num2; k < num2 + num5; k += 2)
					{
						num = int.Parse(mth_1189()[k].ToString(CultureInfo.InvariantCulture) + mth_1189()[k + 1].ToString(CultureInfo.InvariantCulture));
						list2.Add(num);
					}
					num2 += num5;
				}
				else if ((mth_1189()[num2] >= '\0' && mth_1189()[num2] <= '_') || (mth_1189()[num2] >= 'Ĭ' && mth_1189()[num2] <= 'į'))
				{
					list2.Add(T172.mth_1238(fld_4, mth_1189()[num2]));
					num2++;
				}
				else
				{
					c2 = 'B';
					list2.Add(100);
					list2.Add(T172.mth_1238(fld_5, mth_1189()[num2]));
					num2++;
				}
				break;
			case 'B':
				num5 = mth_12(num2);
				if (num5 >= 4)
				{
					if (num5 % 2 != 0)
					{
						list2.Add(T172.mth_1238(fld_5, mth_1189()[num2]));
						num5--;
						num2++;
					}
					c2 = 'C';
					list2.Add(99);
					for (int j = num2; j < num2 + num5; j += 2)
					{
						num = int.Parse(mth_1189()[j].ToString(CultureInfo.InvariantCulture) + mth_1189()[j + 1].ToString(CultureInfo.InvariantCulture));
						list2.Add(num);
					}
					num2 += num5;
				}
				else if ((mth_1189()[num2] >= ' ' && mth_1189()[num2] <= '\u007f') || (mth_1189()[num2] >= 'Ĭ' && mth_1189()[num2] <= 'į'))
				{
					list2.Add(T172.mth_1238(fld_5, mth_1189()[num2]));
					num2++;
				}
				else
				{
					c2 = 'A';
					list2.Add(101);
					list2.Add(T172.mth_1238(fld_4, mth_1189()[num2]));
					num2++;
				}
				break;
			case 'C':
				num5 = mth_12(num2);
				if (num5 == 1)
				{
					if (mth_1189().Length < num2 + 1)
					{
						if (mth_1189()[num2 + 1] <= '\u001f')
						{
							c2 = 'A';
							list2.Add(101);
						}
						else
						{
							c2 = 'B';
							list2.Add(100);
						}
					}
					else
					{
						c2 = 'B';
						list2.Add(100);
					}
				}
				else if (mth_1189()[num2] <= '\u001f')
				{
					c2 = 'A';
					list2.Add(101);
				}
				else
				{
					c2 = 'B';
					list2.Add(100);
				}
				break;
			}
		}
		int[] array = list2.ToArray();
		for (int l = 0; l < array.Length; l++)
		{
			mth_1229(fld_3[array[l]], fld_8);
			num3 += array[l] * (l + 1);
		}
		int num7 = num3 % 103;
		mth_1229(fld_3[num7], fld_8);
		mth_1229("2331112", "bwbwbwb");
	}

	private void mth_14()
	{
		char c;
		if (6u != 0)
		{
			c = 'A';
		}
		int num;
		if (5u != 0)
		{
			num = 103;
		}
		char c2 = mth_1189()[0];
		int num2;
		if (4u != 0)
		{
			num2 = c2;
		}
		if (num2 == 201)
		{
			if (uint.MaxValue != 0)
			{
				c = 'A';
			}
			if (3u != 0)
			{
				num = 103;
			}
		}
		if (num2 == 202)
		{
			if (4u != 0)
			{
				c = 'B';
			}
			num = 104;
		}
		if (num2 == 203)
		{
			c = 'C';
			num = 105;
		}
		switch (c)
		{
		case 'A':
			mth_1229("211412", fld_8);
			break;
		case 'B':
			mth_1229("211214", fld_8);
			break;
		case 'C':
			mth_1229("211232", fld_8);
			break;
		}
		ArrayList arrayList = new ArrayList();
		int num3 = 0;
		for (int i = 1; i < mth_1189().Length; i++)
		{
			num3 = mth_1189()[i];
			switch (num3)
			{
			case 201:
				c = 'A';
				arrayList.Add(101);
				continue;
			case 202:
				c = 'B';
				arrayList.Add(100);
				continue;
			case 203:
				c = 'C';
				arrayList.Add(99);
				continue;
			}
			switch (c)
			{
			case 'C':
				num2 = int.Parse(mth_1189()[i].ToString(CultureInfo.InvariantCulture) + mth_1189()[i + 1].ToString(CultureInfo.InvariantCulture));
				arrayList.Add(num2);
				i++;
				break;
			case 'A':
				num2 = T172.mth_1238(fld_4, num3);
				arrayList.Add(num2);
				break;
			case 'B':
				num2 = T172.mth_1238(fld_5, num3);
				arrayList.Add(num2);
				break;
			}
		}
		int[] array = (int[])arrayList.ToArray(typeof(int));
		for (int j = 0; j < array.Length; j++)
		{
			mth_1229(fld_3[array[j]], fld_8);
			num += array[j] * (j + 1);
		}
		int num4 = num % 103;
		mth_1229(fld_3[num4], fld_8);
		mth_1229("2331112", "bwbwbwb");
	}

	private void mth_15()
	{
		string[] array = new string[103]
		{
			"212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312", "132212", "221213",
			"221312", "231212", "112232", "122132", "122231", "113222", "123122", "123221", "223211", "221132",
			"221231", "213212", "223112", "312131", "311222", "321122", "321221", "312212", "322112", "322211",
			"212123", "212321", "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
			"231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121", "313121", "211331",
			"231131", "213113", "213311", "213131", "311123", "311321", "331121", "312113", "312311", "332111",
			"314111", "221411", "431111", "111224", "111422", "121124", "121421", "141122", "141221", "112214",
			"112412", "122114", "122411", "142112", "142211", "241211", "221114", "413111", "241112", "134111",
			"111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112", "421211", "212141",
			"214121", "412121", "111143", "111341", "131141", "114113", "114311", "411113", "411311", "113141",
			"114131", "311141", "411131"
		};
		if (true)
		{
			fld_3 = array;
		}
		int[] array2 = new int[103];
		if (2u != 0)
		{
			__RvaInit.Load(array2, "200000002100000022000000230000002400000025000000260000002700000028000000290000002A0000002B0000002C0000002D0000002E0000002F000000300000003100000032000000330000003400000035000000360000003700000038000000390000003A0000003B0000003C0000003D0000003E0000003F000000400000004100000042000000430000004400000045000000460000004700000048000000490000004A0000004B0000004C0000004D0000004E0000004F000000500000005100000052000000530000005400000055000000560000005700000058000000590000005A0000005B0000005C0000005D0000005E0000005F000000000000000100000002000000030000000400000005000000060000000700000008000000090000000A0000000B0000000C0000000D0000000E0000000F000000100000001100000012000000130000001400000015000000160000001700000018000000190000001A0000001B0000001C0000001D0000001E0000001F0000002E0100002D0100003001000033010000320100002F0100002C010000");
		}
		if (5u != 0)
		{
			fld_4 = array2;
		}
		int[] array3 = new int[103];
		if (2u != 0)
		{
			__RvaInit.Load(array3, "200000002100000022000000230000002400000025000000260000002700000028000000290000002A0000002B0000002C0000002D0000002E0000002F000000300000003100000032000000330000003400000035000000360000003700000038000000390000003A0000003B0000003C0000003D0000003E0000003F000000400000004100000042000000430000004400000045000000460000004700000048000000490000004A0000004B0000004C0000004D0000004E0000004F000000500000005100000052000000530000005400000055000000560000005700000058000000590000005A0000005B0000005C0000005D0000005E0000005F000000600000006100000062000000630000006400000065000000660000006700000068000000690000006A0000006B0000006C0000006D0000006E0000006F000000700000007100000072000000730000007400000075000000760000007700000078000000790000007A0000007B0000007C0000007D0000007E0000007F0000002E0100002D01000030010000330100002F010000310100002C010000");
		}
		if (6u != 0)
		{
			fld_5 = array3;
		}
		int[] array4 = new int[103];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array4, "000000000100000002000000030000000400000005000000060000000700000008000000090000000A0000000B0000000C0000000D0000000E0000000F000000100000001100000012000000130000001400000015000000160000001700000018000000190000001A0000001B0000001C0000001D0000001E0000001F000000200000002100000022000000230000002400000025000000260000002700000028000000290000002A0000002B0000002C0000002D0000002E0000002F000000300000003100000032000000330000003400000035000000360000003700000038000000390000003A0000003B0000003C0000003D0000003E0000003F000000400000004100000042000000430000004400000045000000460000004700000048000000490000004A0000004B0000004C0000004D0000004E0000004F000000500000005100000052000000530000005400000055000000560000005700000058000000590000005A0000005B0000005C0000005D0000005E0000005F0000006000000061000000620000006300000032010000310100002C010000");
		}
		if (7u != 0)
		{
			fld_6 = array4;
		}
	}
}
