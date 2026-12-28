using System;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T99
{
	private static int[,] fld_820;

	private static int[] fld_821;

	private static string fld_822;

	private static string fld_823;

	private static string[] fld_824;

	private static int[] fld_825;

	private static int fld_826;

	private static bool fld_827;

	public T99()
	{
		_ = 6;
		if (4 == 0)
		{
		}
	}

	static T99()
	{
		int[,] array = new int[64, 64];
		if (6u != 0)
		{
			fld_820 = array;
		}
		int[] array2 = new int[5];
		if (uint.MaxValue != 0)
		{
			fld_821 = array2;
		}
		if (2u != 0)
		{
			fld_822 = "00010210111220212230";
		}
		if (7u != 0)
		{
			fld_823 = "000001002010011012020021022100101102110111112120121122200201202210211212220221023030031032033103113123130131132133203213223230231232233303313323330331332333222300301302310311312320321322003013";
		}
		string[] array3 = new string[64]
		{
			"000", "001", "002", "003", "010", "011", "012", "013", "020", "021",
			"022", "023", "030", "031", "032", "033", "100", "101", "102", "103",
			"110", "111", "112", "113", "120", "121", "122", "123", "130", "131",
			"132", "133", "200", "201", "202", "203", "210", "211", "212", "213",
			"220", "221", "222", "223", "230", "231", "232", "233", "300", "301",
			"302", "303", "310", "311", "312", "313", "320", "321", "322", "323",
			"330", "331", "332", "333"
		};
		if (8u != 0)
		{
			fld_824 = array3;
		}
		int[] array4 = new int[100];
		if (true)
		{
			fld_825 = array4;
		}
		if (4u != 0)
		{
			fld_826 = 0;
		}
		if (2u != 0)
		{
			fld_827 = false;
		}
	}

	private static void mth_293()
	{
		if (fld_827)
		{
			return;
		}
		int num;
		if (3u != 0)
		{
			num = 67;
		}
		int num2;
		if (7u != 0)
		{
			num2 = 64;
		}
		int i;
		if (7u != 0)
		{
			i = 0;
		}
		for (; i < 64; i++)
		{
			fld_820[0, i] = 0;
			fld_820[1, i] = i;
		}
		int num3 = 1;
		for (i = 0; i < 64; i++)
		{
			int num4 = num3 * 2;
			if (num4 >= num2)
			{
				num4 ^= num;
			}
			for (int j = 0; j < 64; j++)
			{
				fld_820[num4, j] = fld_820[num3, j] * 2;
				if (fld_820[num4, j] >= num2)
				{
					fld_820[num4, j] ^= num;
				}
			}
			num3 = num4;
		}
		fld_821[0] = 48;
		fld_821[1] = 17;
		fld_821[2] = 29;
		fld_821[3] = 30;
		fld_821[4] = 1;
		fld_827 = true;
	}

	private static string mth_294(string p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (4u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		if (true)
		{
			int num = 0;
		}
		int i = default;
		if (0 == 0)
		{
			i = 0;
		}
		for (; i < p_0.Length; i++)
		{
			byte b = (byte)p_0[i];
			stringBuilder2.Append(startIndex: (b > 64 && b < 91) ? ((b - 65) * 3) : ((b > 96 && b < 123) ? ((b - 97) * 3 + 78) : ((b > 47 && b < 58) ? ((b - 48) * 3 + 156) : (b switch
			{
				32 => fld_823.Length - 6,
				35 => fld_823.Length - 3,
				_ => 32,
			}))), value: fld_823, count: 3);
		}
		return stringBuilder2.ToString();
	}

	private static string mth_295(int[] p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (true)
		{
			stringBuilder2 = stringBuilder;
		}
		int num;
		if (uint.MaxValue != 0)
		{
			num = 0;
		}
		while (num < 4)
		{
			stringBuilder2.Append(fld_824[p_0[num]]);
			int num2 = num + 1;
			if (true)
			{
				num = num2;
			}
		}
		return stringBuilder2.ToString();
	}

	private static void mth_296(string p_0, ref int[] p_1)
	{
		int num = p_0.Length / 3;
		int num2;
		if (5u != 0)
		{
			num2 = num;
		}
		int i;
		if (uint.MaxValue != 0)
		{
			i = 1;
		}
		for (; i <= num2; i++)
		{
			string text = p_0.Substring((i - 1) * 3, 3);
			string text2;
			if (8u != 0)
			{
				text2 = text;
			}
			for (int j = 0; j < 64; j++)
			{
				if (fld_824[j] == text2)
				{
					p_1[i - 1] = j;
					break;
				}
			}
		}
	}

	private static string mth_297(string p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (7u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		for (; i < p_0.Length; i++)
		{
			char c = p_0[i];
			char c2;
			if (uint.MaxValue != 0)
			{
				c2 = c;
			}
			int startIndex = int.Parse(c2.ToString()) * 2;
			stringBuilder2.Append(fld_822, startIndex, 2);
		}
		return stringBuilder2.ToString();
	}

	public static string mth_298(string p_0, out string p_1)
	{
		try
		{
			if (6u != 0)
			{
				mth_293();
			}
			string text = p_0.Substring(0, 2);
			string text2 = default;
			if (0 == 0)
			{
				text2 = text;
			}
			string text3 = p_0.Substring(2, 8);
			string p_2;
			if (2u != 0)
			{
				p_2 = text3;
			}
			string empty = string.Empty;
			string text4;
			if (3u != 0)
			{
				text4 = empty;
			}
			T92 t = default;
			switch (text2)
			{
			case "59":
				if (5u != 0)
				{
					t.fld_803 = 5;
				}
				if (3u != 0)
				{
					t.fld_802 = 16;
				}
				if (6u != 0)
				{
					t.fld_801 = 59;
				}
				try
				{
					text4 = p_0.Substring(10, 5);
				}
				catch
				{
					text4 = p_0.Substring(10);
				}
				break;
			case "62":
			case "44":
				t.fld_803 = 10;
				t.fld_802 = 31;
				t.fld_801 = 62;
				try
				{
					text4 = p_0.Substring(10, 10);
				}
				catch
				{
					text4 = p_0.Substring(10);
				}
				break;
			default:
				t.fld_803 = 0;
				t.fld_802 = 0;
				t.fld_801 = 11;
				break;
			}
			t.fld_804 = 'C';
			string text5 = mth_297(text2);
			string text6 = mth_297(p_2);
			string text7 = string.Empty;
			if (text4 != null && text4.Length > 0)
			{
				text7 = mth_294(text4);
			}
			int num = text7.Length;
			if (t.fld_801 == 59)
			{
				while (num < 16)
				{
					num++;
					text7 += "3";
				}
			}
			else if (t.fld_801 == 62)
			{
				while (num < 30)
				{
					num++;
					text7 += "3";
				}
			}
			string text8 = text5 + text6 + text7;
			while (text8.Length % 3 != 0)
			{
				text8 += "3";
			}
			fld_826 = text8.Length / 3;
			mth_296(text8, ref fld_825);
			int[] p_3 = new int[4];
			mth_299(fld_826, ref fld_825, ref p_3);
			p_1 = p_3[0] + " " + p_3[1] + " " + p_3[2] + " " + p_3[3];
			string text9 = mth_295(p_3);
			return "13" + text8 + text9 + "13";
		}
		catch (Exception ex)
		{
			throw new BarcodeException(12000, BarcodeException.prp_1505[12000] + " " + ex.Message);
		}
	}

	private static void mth_299(int p_0, ref int[] p_1, ref int[] p_2)
	{
		int[] array = new int[31];
		int[] array2;
		if (4u != 0)
		{
			array2 = array;
		}
		int num = p_0 + 4;
		int num2;
		if (6u != 0)
		{
			num2 = num;
		}
		array2[0] = 0;
		array2[1] = 0;
		array2[2] = 0;
		array2[3] = 0;
		int i;
		if (6u != 0)
		{
			i = 4;
		}
		for (; i <= num2 - 1; i++)
		{
			array2[i] = p_1[num2 - 1 - i];
		}
		for (i = p_0 - 1; i >= 0; i--)
		{
			for (int j = 0; j <= 4; j++)
			{
				array2[i + j] ^= fld_820[fld_821[j], array2[i + 4]];
			}
		}
		for (i = 0; i <= 3; i++)
		{
			p_2[i] = array2[3 - i];
		}
	}
}
