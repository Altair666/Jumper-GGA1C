using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T13 : T133
{
	protected int[] fld_53;

	protected int[] fld_54;

	protected int[] fld_55;

	protected int[] fld_56;

	protected int[] fld_57;

	protected int[] fld_58;

	protected int[,] fld_59;

	protected string[] fld_60;

	public T13()
	{
		int[] array = new int[7];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array, "0000000018CB020060830C0048450F004DC01600C5351E008B781E00");
		}
		if (0 == 0)
		{
			fld_53 = array;
		}
		int[] array2 = new int[7];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array2, "1C000000D802000036190000CB0000006809000001000000F8400000");
		}
		if (true)
		{
			fld_54 = array2;
		}
		int[] array3 = new int[7];
		if (2u != 0)
		{
			__RvaInit.Load(array3, "110000000D000000090000000F0000000B0000001300000007000000");
		}
		if (4u != 0)
		{
			fld_55 = array3;
		}
		int[] array4 = new int[7];
		if (5u != 0)
		{
			__RvaInit.Load(array4, "090000000D000000110000000B0000000F0000000700000013000000");
		}
		if (3u != 0)
		{
			fld_56 = array4;
		}
		int[] array5 = new int[7];
		if (5u != 0)
		{
			__RvaInit.Load(array5, "06000000050000000300000005000000040000000800000001000000");
		}
		if (4u != 0)
		{
			fld_57 = array5;
		}
		fld_58 = new int[7] { 3, 4, 6, 4, 5, 1, 8 };
		fld_59 = new int[2, 14]
		{
			{
				1, 3, 9, 27, 81, 65, 17, 51, 64, 14,
				42, 37, 22, 66
			},
			{
				20, 60, 2, 6, 18, 54, 73, 41, 34, 13,
				39, 28, 84, 74
			}
		};
		fld_60 = new string[89]
		{
			"11111111113311", "11111111123211", "11111111133111", "11111112113211", "11111112123111", "11111113113111", "11111211113211", "11111211123111", "11111212113111", "11111311113111",
			"11121111113211", "11121111123111", "11121112113111", "11121211113111", "11131111113111", "12111111113211", "12111111123111", "12111112113111", "12111211113111", "12121111113111",
			"13111111113111", "11111111212311", "11111111222211", "11111111232111", "11111112212211", "11111112222111", "11111113212111", "11111211212211", "11111211222111", "11111212212111",
			"11111311212111", "11121111212211", "11121111222111", "11121112212111", "11121211212111", "11131111212111", "12111111212211", "12111111222111", "12111112212111", "12111211212111",
			"12121111212111", "13111111212111", "11111111311311", "11111111321211", "11111112311211", "11121111311211", "12111111311211", "11111121112311", "11111121122211", "11111121132111",
			"11111122112211", "11121121112211", "11121121122111", "11121122112111", "11121221112111", "11131121112111", "12111121112211", "12111121122111", "12121121112111", "11112111112311",
			"11112111122211", "11112111132111", "11112112112211", "11112112122111", "11112211112211", "12112111112211", "12112111122111", "12112112112111", "12112211112111", "12122111112111",
			"13112111112111", "11211111112311", "11211111122211", "11211111132111", "11211112112211", "11211112122111", "11211113112111", "11211211112211", "11211211122111", "11221111112211",
			"21111111122211", "21111111132111", "21111112112211", "21111112122111", "21111113112111", "21111211122111", "21111212112111", "21121111122111", "21111111221211"
		};
	}

	protected override short mth_130()
	{
		return 3;
	}

	protected override int mth_570()
	{
		return 7;
	}

	protected override string mth_132(long p_0)
	{
		int num = default;
		if (0 == 0)
		{
			num = 2013571;
		}
		if (fld_994 > 0)
		{
			long num2 = p_0 - 10000000000000L;
			if (uint.MaxValue != 0)
			{
				p_0 = num2;
			}
			long num3 = p_0 + 2015133531096L;
			if (0 == 0)
			{
				p_0 = num3;
			}
		}
		long num4 = p_0 / num;
		long num5;
		if (2u != 0)
		{
			num5 = num4;
		}
		long num6 = p_0 % num;
		int num7 = (int)num5;
		int num8 = (int)num6;
		int num9 = mth_133(num7);
		int num10 = mth_133(num8);
		if (num9 == -1 || num10 == -1)
		{
			throw new BarcodeException(11000);
		}
		int p_1 = (num7 - fld_53[num9]) / fld_54[num9];
		int p_2 = (num7 - fld_53[num9]) % fld_54[num9];
		int p_3 = (num8 - fld_53[num10]) / fld_54[num10];
		int p_4 = (num8 - fld_53[num10]) % fld_54[num10];
		fld_988 = mth_577(1, num9, p_1, p_2);
		fld_989 = mth_577(2, num10, p_3, p_4);
		int num11 = mth_135(new string[2] { fld_988, fld_989 });
		fld_992 = fld_60[num11];
		StringBuilder stringBuilder = new StringBuilder("11");
		stringBuilder.Append(fld_988);
		stringBuilder.Append(fld_992);
		stringBuilder.Append(fld_989);
		stringBuilder.Append("11");
		return stringBuilder.ToString();
	}

	protected int mth_133(int p_0)
	{
		_ = 8;
		if (5 == 0)
		{
		}
		if (p_0 >= 0)
		{
			_ = 2;
			if (6 == 0)
			{
			}
			if (p_0 <= 183063)
			{
				return 0;
			}
		}
		_ = 2;
		if (1 == 0)
		{
		}
		if (p_0 >= 183064 && p_0 <= 820063)
		{
			return 1;
		}
		if (p_0 >= 820064 && p_0 <= 1000775)
		{
			return 2;
		}
		if (p_0 >= 1000776 && p_0 <= 1491020)
		{
			return 3;
		}
		if (p_0 >= 1491021 && p_0 <= 1979844)
		{
			return 4;
		}
		if (p_0 >= 1979845 && p_0 <= 1996938)
		{
			return 5;
		}
		if (p_0 >= 1996939 && p_0 <= 2013570)
		{
			return 6;
		}
		return -1;
	}

	protected override string mth_577(int p_0, int p_1, int p_2, int p_3)
	{
		int[] array = mth_576(p_2, fld_55[p_1], fld_57[p_1], 1);
		int[] array2;
		if (3u != 0)
		{
			array2 = array;
		}
		int[] array3 = mth_576(p_3, fld_56[p_1], fld_58[p_1], 0);
		int[] array4;
		if (5u != 0)
		{
			array4 = array3;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (6u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		for (int i = 0; i < array2.Length; i++)
		{
			stringBuilder2.Append(array2[i].ToString());
			stringBuilder2.Append(array4[i].ToString());
		}
		return stringBuilder2.ToString();
	}

	protected override int mth_135(string[] p_0)
	{
		int num;
		if (2u != 0)
		{
			num = 0;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		int j = default;
		for (; i < 2; i++)
		{
			if (0 == 0)
			{
				j = 0;
			}
			for (; j < 14; j++)
			{
				num += mth_578(p_0[i][j]) * fld_59[i, j];
			}
		}
		return num % 89;
	}
}
