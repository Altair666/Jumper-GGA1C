using System.Runtime.CompilerServices;
using System.Text;

internal class T14
{
	private static int[] fld_61;

	private static int[] fld_62;

	private static int[] fld_63;

	private static int[] fld_64;

	private static bool fld_65;

	private static bool fld_66;

	private static int[] fld_67;

	private static int[] fld_68;

	public T14()
	{
		_ = 5;
		if (-1 == 0)
		{
		}
	}

	static T14()
	{
		int[] array = new int[65];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array, "0400000000000000020000000600000003000000050000000100000009000000080000000700000001000000020000000000000006000000040000000800000002000000090000000500000003000000000000000100000003000000070000000400000006000000080000000900000002000000000000000500000001000000090000000400000003000000080000000600000007000000010000000200000004000000030000000900000005000000070000000800000003000000000000000200000001000000040000000000000009000000010000000700000000000000020000000400000006000000030000000700000001000000090000000500000008000000");
		}
		if (uint.MaxValue != 0)
		{
			fld_61 = array;
		}
		int[] array2 = new int[65];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array2, "0700000001000000090000000500000008000000000000000200000004000000060000000300000005000000080000000900000007000000030000000000000006000000010000000700000004000000060000000800000009000000020000000500000001000000070000000500000004000000030000000800000007000000060000000000000002000000050000000400000009000000030000000000000001000000060000000800000002000000000000000400000005000000090000000600000007000000050000000200000006000000030000000800000005000000010000000900000008000000070000000400000000000000020000000600000003000000");
		}
		fld_62 = array2;
		fld_63 = new int[65]
		{
			3, 0, 8, 11, 1, 12, 8, 11, 10, 6,
			4, 12, 2, 7, 9, 6, 7, 9, 2, 8,
			4, 0, 12, 7, 10, 9, 0, 7, 10, 5,
			7, 9, 6, 8, 2, 12, 1, 4, 2, 0,
			1, 5, 4, 6, 12, 1, 0, 9, 4, 7,
			5, 10, 2, 6, 9, 11, 2, 12, 6, 7,
			5, 11, 0, 3, 2
		};
		fld_64 = new int[65]
		{
			2, 10, 12, 5, 9, 1, 5, 4, 3, 9,
			11, 5, 10, 1, 6, 3, 4, 1, 10, 0,
			2, 11, 8, 6, 1, 12, 3, 8, 6, 4,
			4, 11, 0, 6, 1, 9, 11, 5, 3, 7,
			3, 10, 7, 11, 8, 2, 10, 3, 5, 8,
			0, 3, 12, 11, 8, 4, 5, 1, 3, 0,
			7, 12, 9, 8, 10
		};
		fld_65 = false;
		fld_66 = false;
		fld_67 = new int[78];
		fld_68 = new int[1287];
	}

	private static bool mth_136(ref byte[] p_0, int p_1, ushort p_2)
	{
		if (p_0 == null)
		{
			return false;
		}
		if (p_1 < 1)
		{
			return false;
		}
		uint num;
		if (true)
		{
			num = 0u;
		}
		int num2 = p_1 - 1;
		int num3;
		if (7u != 0)
		{
			num3 = num2;
		}
		while (num3 > 0)
		{
			byte b = p_0[num3];
			uint num4;
			if (8u != 0)
			{
				num4 = b;
			}
			num4 |= (uint)(p_0[num3 - 1] << 8);
			num4 *= p_2;
			num4 += num;
			p_0[num3] = (byte)num4;
			p_0[num3 - 1] = (byte)(num4 >> 8);
			num = num4 >> 16;
			num3 -= 2;
		}
		if (num3 == 0)
		{
			uint num4 = p_0[0];
			num4 *= p_2;
			num4 += num;
			p_0[0] = (byte)(num4 & 0xFF);
		}
		return true;
	}

	private static bool mth_137(ref byte[] p_0, int p_1, ushort p_2, ref uint p_3)
	{
		p_3 = 0u;
		if (p_0 == null)
		{
			return false;
		}
		if (p_1 < 2)
		{
			return false;
		}
		if (p_2 == 0)
		{
			return false;
		}
		uint num3;
		int i;
		if (p_1 % 2 == 1)
		{
			byte b = p_0[0];
			uint num;
			if (2u != 0)
			{
				num = b;
			}
			uint num2 = num % p_2;
			if (uint.MaxValue != 0)
			{
				num3 = num2;
			}
			uint num4 = num / p_2;
			if (8u != 0)
			{
				num = num4;
			}
			p_0[0] = (byte)num;
			i = 1;
		}
		else
		{
			num3 = 0u;
			i = 0;
		}
		for (; i < p_1; i += 2)
		{
			uint num = num3 << 16;
			num |= (uint)(p_0[i] << 8);
			num |= p_0[i + 1];
			num3 = num % p_2;
			num /= p_2;
			p_0[i] = (byte)(num >> 8);
			p_0[i + 1] = (byte)num;
		}
		p_3 = num3;
		return true;
	}

	private static bool mth_138(ref byte[] p_0, int p_1, ushort p_2)
	{
		if (p_0 == null)
		{
			return false;
		}
		if (p_1 < 1)
		{
			return false;
		}
		byte b = p_0[p_1 - 1];
		uint num;
		if (true)
		{
			num = b;
		}
		int num2 = (int)num | (p_0[p_1 - 2] << 8);
		if (uint.MaxValue != 0)
		{
			num = (uint)num2;
		}
		uint num3 = num + p_2;
		if (true)
		{
			num = num3;
		}
		p_0[p_1 - 1] = (byte)num;
		p_0[p_1 - 2] = (byte)(num >> 8);
		uint num4 = ((num > 65535) ? 1u : 0u);
		int num5 = p_1 - 3;
		while (num4 == 1 && num5 > 0)
		{
			num = num4 + p_0[num5];
			p_0[num5] = (byte)num;
			num4 = ((num > 255) ? 1u : 0u);
			num5--;
		}
		return true;
	}

	private static bool mth_139(ref byte[] p_0, int p_1, ref T163[] p_2, int p_3)
	{
		uint p_4;
		if (3u != 0)
		{
			p_4 = 0u;
		}
		int num = p_3 - 1;
		int num2;
		if (3u != 0)
		{
			num2 = num;
		}
		while (num2 >= 0)
		{
			if (!mth_137(ref p_0, p_1, (ushort)p_2[num2].fld_1269, ref p_4))
			{
				return false;
			}
			ref T163 reference = ref p_2[num2];
			uint fld_ = p_4;
			if (8u != 0)
			{
				reference.fld_1270 = (int)fld_;
			}
			num2--;
		}
		return true;
	}

	private static bool mth_140(ref T163[] p_0, int p_1, ref byte[] p_2, int p_3)
	{
		int num;
		if (8u != 0)
		{
			num = 0;
		}
		while (num < p_3)
		{
			p_2[num] = 0;
			int num2 = num + 1;
			if (uint.MaxValue != 0)
			{
				num = num2;
			}
		}
		if (true)
		{
			num = 0;
		}
		for (; num < p_1; num++)
		{
			if (!mth_136(ref p_2, p_3, (ushort)p_0[num].fld_1269))
			{
				return false;
			}
			if (!mth_138(ref p_2, p_3, (ushort)p_0[num].fld_1270))
			{
				return false;
			}
		}
		return true;
	}

	private static ushort mth_141(ushort p_0)
	{
		ushort num;
		if (2u != 0)
		{
			num = 0;
		}
		int i = default;
		if (0 == 0)
		{
			i = 0;
		}
		for (; i < 16; i++)
		{
			ushort num2 = (ushort)(num << 1);
			if (true)
			{
				num = num2;
			}
			num |= (ushort)(p_0 & 1);
			p_0 >>= 1;
		}
		return num;
	}

	private static bool mth_142(ref int[] p_0, int p_1, int p_2)
	{
		int num;
		if (true)
		{
			num = 0;
		}
		int num2 = p_2 - 1;
		int num3;
		if (uint.MaxValue != 0)
		{
			num3 = num2;
		}
		int i;
		if (8u != 0)
		{
			i = 0;
		}
		for (; i < 8192; i++)
		{
			int num4 = 0;
			for (int j = 0; j < 13; j++)
			{
				num4 += (((i & (1 << j)) != 0) ? 1 : 0);
			}
			if (num4 != p_1)
			{
				continue;
			}
			int num5 = mth_141((ushort)i) >> 3;
			bool flag = i == num5;
			if (num5 >= i)
			{
				if (flag)
				{
					p_0[num3] = i;
					num3--;
					continue;
				}
				p_0[num] = i;
				num++;
				p_0[num] = num5;
				num++;
			}
		}
		if (num != num3 + 1)
		{
			return false;
		}
		return true;
	}

	private static bool mth_143(int p_0, ref int[] p_1, ref int p_2)
	{
		p_2 = 0;
		switch (p_0)
		{
		case 2:
			if (!fld_65 && !mth_142(ref fld_67, 2, 78))
			{
				return false;
			}
			p_1 = fld_67;
			p_2 = 78;
			if (uint.MaxValue != 0)
			{
				fld_65 = true;
			}
			return true;
		case 5:
			if (!fld_66 && !mth_142(ref fld_68, 5, 1287))
			{
				return false;
			}
			p_1 = fld_68;
			p_2 = 1287;
			if (0 == 0)
			{
				fld_66 = true;
			}
			return true;
		default:
			return false;
		}
	}

	private static ushort mth_144(ref byte[] p_0)
	{
		ushort num;
		if (8u != 0)
		{
			num = 3893;
		}
		ushort num2;
		if (true)
		{
			num2 = 2047;
		}
		ushort num3 = (ushort)(p_0[0] << 5);
		ushort num4;
		if (6u != 0)
		{
			num4 = num3;
		}
		for (int i = 2; i < 8; i++)
		{
			num2 = ((((num2 ^ num4) & 0x400) == 0) ? ((ushort)(num2 << 1)) : ((ushort)((num2 << 1) ^ num)));
			num2 &= 0x7FF;
			num4 <<= 1;
		}
		for (int j = 1; j < 13; j++)
		{
			num4 = (ushort)(p_0[j] << 3);
			for (int i = 0; i < 8; i++)
			{
				num2 = ((((num2 ^ num4) & 0x400) == 0) ? ((ushort)(num2 << 1)) : ((ushort)((num2 << 1) ^ num)));
				num2 &= 0x7FF;
				num4 <<= 1;
			}
		}
		return num2;
	}

	public static string mth_145(string p_0, string p_1)
	{
		if (p_0 == null)
		{
			string empty = string.Empty;
			if (3u != 0)
			{
				p_0 = empty;
			}
		}
		if (p_1 == null)
		{
			string empty2 = string.Empty;
			if (6u != 0)
			{
				p_1 = empty2;
			}
		}
		int num;
		if (2u != 0)
		{
			num = 0;
		}
		byte[] array = new byte[13];
		byte[] p_2;
		if (true)
		{
			p_2 = array;
		}
		T163[] array2 = new T163[12];
		T163[] p_3;
		if (true)
		{
			p_3 = array2;
		}
		T163[] array3 = new T163[12];
		T163[] array4;
		if (8u != 0)
		{
			array4 = array3;
		}
		if (uint.MaxValue != 0)
		{
			num = 0;
		}
		for (; num < 12; num++)
		{
			ref T163 reference = ref p_3[num];
			if (uint.MaxValue != 0)
			{
				reference.fld_1269 = 10;
			}
			ref T163 reference2 = ref p_3[num];
			if (5u != 0)
			{
				reference2.fld_1270 = 0;
			}
			ref T163 reference3 = ref array4[num];
			if (true)
			{
				reference3.fld_1269 = 10;
			}
			array4[num].fld_1270 = 0;
		}
		switch (p_1.Length)
		{
		case 5:
			for (num = 0; num < 5; num++)
			{
				p_3[num + 7].fld_1270 = int.Parse(p_1[num].ToString());
			}
			array4[11].fld_1270 = 1;
			break;
		case 9:
			for (num = 0; num < 9; num++)
			{
				p_3[num + 3].fld_1270 = int.Parse(p_1[num].ToString());
			}
			array4[11].fld_1270 = 1;
			array4[6].fld_1270 = 1;
			break;
		case 11:
			for (num = 0; num < 11; num++)
			{
				p_3[num + 1].fld_1270 = int.Parse(p_1[num].ToString());
			}
			array4[11].fld_1270 = 1;
			array4[6].fld_1270 = 1;
			array4[2].fld_1270 = 1;
			break;
		default:
			return null;
		case 0:
			break;
		}
		num = 11;
		while (true)
		{
			p_3[num].fld_1270 += array4[num].fld_1270;
			if (num <= 0)
			{
				break;
			}
			if (p_3[num].fld_1270 >= 10)
			{
				p_3[num].fld_1270 -= 10;
				p_3[num - 1].fld_1270++;
			}
			num--;
		}
		if (!mth_140(ref p_3, 12, ref p_2, 13))
		{
			return null;
		}
		mth_136(ref p_2, 13, 10);
		mth_138(ref p_2, 13, ushort.Parse(p_0[0].ToString()));
		mth_136(ref p_2, 13, 5);
		mth_138(ref p_2, 13, ushort.Parse(p_0[1].ToString()));
		for (num = 2; num < 20; num++)
		{
			mth_136(ref p_2, 13, 10);
			mth_138(ref p_2, 13, ushort.Parse(p_0[num].ToString()));
		}
		ushort num2 = mth_144(ref p_2);
		int[] p_4 = null;
		int p_5 = 0;
		if (!mth_143(5, ref p_4, ref p_5))
		{
			return null;
		}
		int[] p_6 = null;
		int p_7 = 0;
		if (!mth_143(2, ref p_6, ref p_7))
		{
			return null;
		}
		T163[] p_8 = new T163[10];
		for (int i = 0; i < 10; i++)
		{
			p_8[i].fld_1269 = p_5 + p_7;
			p_8[i].fld_1270 = 0;
		}
		p_8[0].fld_1269 = 659;
		p_8[9].fld_1269 = 636;
		if (!mth_139(ref p_2, 13, ref p_8, 10))
		{
			return null;
		}
		if (p_8[0].fld_1270 >= 659)
		{
			return null;
		}
		if (p_8[9].fld_1270 >= 636)
		{
			return null;
		}
		p_8[9].fld_1270 = p_8[9].fld_1270 * 2;
		if (num2 >> 10 != 0)
		{
			p_8[0].fld_1270 += 659;
		}
		T163[] array5 = new T163[10];
		for (int j = 0; j < 10; j++)
		{
			if (p_8[j].fld_1270 >= p_5 + p_7)
			{
				return null;
			}
			if (p_8[j].fld_1270 >= p_5)
			{
				array5[j].fld_1269 = 8192;
				array5[j].fld_1270 = p_6[p_8[j].fld_1270 - p_5];
			}
			else
			{
				array5[j].fld_1269 = 8192;
				array5[j].fld_1270 = p_4[p_8[j].fld_1270];
			}
		}
		for (int j = 0; j < 10; j++)
		{
			if ((num2 & (1 << j)) != 0)
			{
				array5[j].fld_1270 = ~array5[j].fld_1270 & 0x1FFF;
			}
		}
		int[] array6 = new int[65];
		int[] array7 = new int[65];
		for (int k = 0; k < 65; k++)
		{
			array6[k] = (array5[fld_61[k]].fld_1270 >> fld_63[k]) & 1;
			array7[k] = (array5[fld_62[k]].fld_1270 >> fld_64[k]) & 1;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int k = 0; k < 65; k++)
		{
			if (array6[k] == 0)
			{
				if (array7[k] == 0)
				{
					stringBuilder.Append('T');
				}
				else
				{
					stringBuilder.Append('D');
				}
			}
			else if (array7[k] == 0)
			{
				stringBuilder.Append('A');
			}
			else
			{
				stringBuilder.Append('F');
			}
		}
		return stringBuilder.ToString();
	}
}
