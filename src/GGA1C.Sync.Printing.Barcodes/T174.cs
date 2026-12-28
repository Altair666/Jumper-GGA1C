using System;
using System.Collections;
using System.Runtime.CompilerServices;

internal class T174 : T125
{
	private int[][] fld_1307;

	private int[][] fld_1308;

	private int[][] fld_1309;

	private static int[][] fld_1310;

	internal short fld_1311;

	private int fld_1312;

	static T174()
	{
		int[][] array = new int[69][];
		if (uint.MaxValue != 0)
		{
			fld_1310 = array;
		}
		int num;
		if (5u != 0)
		{
			num = 0;
		}
		while (num < fld_1310.Length)
		{
			fld_1310[num] = new int[7];
			int num2 = num + 1;
			if (uint.MaxValue != 0)
			{
				num = num2;
			}
		}
		int[] array2 = new int[7] { 0, 0, 0, 0, 0, 0, 1 };
		for (num = 0; num < 7; num++)
		{
			fld_1310[0][num] = array2[num];
		}
		for (int i = 1; i < 69; i++)
		{
			int num3 = 0;
			for (num = 6; num >= 1; num--)
			{
				num3 = 2 * array2[num] + num3 / 928;
				fld_1310[i][num] = (array2[num] = num3 % 928);
			}
			fld_1310[i][0] = (array2[0] = 2 * array2[0] + num3 / 928);
		}
	}

	public T174()
	{
		int[][] array = new int[5][];
		int[] array2 = new int[4];
		if (8u != 0)
		{
			__RvaInit.Load(array2, "0A02000038020000D302000029030000");
		}
		array[0] = array2;
		int[] array3 = new int[5];
		if (4u != 0)
		{
			__RvaInit.Load(array3, "AB01000097030000CC0100009B00000036020000");
		}
		array[1] = array3;
		int[] array4 = new int[6];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array4, "5D0300001D010000130000002303000011000000FE020000");
		}
		array[2] = array4;
		int[] array5 = new int[7];
		if (5u != 0)
		{
			__RvaInit.Load(array5, "4C0000009D030000190200005502000010030000B3020000B5010000");
		}
		array[3] = array5;
		int[] array6 = new int[8];
		if (5u != 0)
		{
			__RvaInit.Load(array6, "ED00000034010000B40100001C010000860200008D020000AC0100007B010000");
		}
		array[4] = array6;
		if (6u != 0)
		{
			fld_1307 = array;
		}
		int[][] array7 = new int[17][];
		int[] array8 = new int[6];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array8, "02000000050000000A000000040000000600000000000000");
		}
		array7[0] = array8;
		array7[1] = new int[6] { 2, 6, 12, 4, 8, 0 };
		array7[2] = new int[6] { 2, 7, 14, 5, 9, 1 };
		array7[3] = new int[6] { 2, 8, 16, 5, 11, 1 };
		array7[4] = new int[6] { 2, 9, 18, 6, 12, 2 };
		array7[5] = new int[6] { 2, 10, 20, 6, 14, 2 };
		array7[6] = new int[6] { 2, 12, 24, 7, 17, 3 };
		array7[7] = new int[6] { 3, 4, 12, 4, 8, 0 };
		array7[8] = new int[6] { 3, 5, 15, 5, 10, 1 };
		array7[9] = new int[6] { 3, 6, 18, 6, 12, 2 };
		array7[10] = new int[6] { 3, 7, 21, 7, 14, 3 };
		array7[11] = new int[6] { 3, 8, 24, 7, 17, 3 };
		array7[12] = new int[6] { 4, 3, 12, 4, 8, 0 };
		array7[13] = new int[6] { 4, 4, 16, 5, 11, 1 };
		array7[14] = new int[6] { 4, 5, 20, 6, 14, 2 };
		array7[15] = new int[6] { 4, 6, 24, 7, 17, 3 };
		array7[16] = new int[6] { 4, 7, 28, 8, 20, 4 };
		fld_1308 = array7;
		fld_1309 = new int[4][]
		{
			new int[17]
			{
				39, 1, 32, 8, 14, 43, 20, 11, 1, 5,
				15, 21, 40, 43, 46, 34, 29
			},
			new int[17]
			{
				0, 0, 0, 0, 0, 0, 0, 43, 33, 37,
				47, 1, 20, 23, 2, 14, 9
			},
			new int[17]
			{
				19, 33, 12, 40, 4, 23, 52, 23, 13, 17,
				27, 33, 52, 3, 6, 46, 41
			},
			new int[17]
			{
				6, 0, 3, 3, 3, 0, 3, 3, 0, 3,
				6, 6, 0, 0, 0, 0, 3
			}
		};
		fld_1311 = 2;
		fld_1312 = -1;
	}

	private static int[] mth_1255(int[] p_0, int p_1)
	{
		int[] array = new int[20];
		int[] array2;
		if (6u != 0)
		{
			array2 = array;
		}
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		int num2;
		if (4u != 0)
		{
			num2 = 0;
		}
		int num3;
		if (2u != 0)
		{
			num3 = 0;
		}
		while (num < p_1)
		{
			int num4 = ((p_1 - num < 69) ? (p_1 - num) : 69);
			int num5;
			num2 += (num5 = num4 / 10 + 1);
			for (int i = 0; i < num4; i++)
			{
				if (mth_1256(p_0, num + num4 - i - 1) == 1)
				{
					for (int j = 0; j < num5; j++)
					{
						array2[num3 + j] += fld_1310[i][j + 7 - num5];
					}
				}
			}
			for (int i = num5 - 1; i > 0; i--)
			{
				array2[num3 + i - 1] += array2[num3 + i] / 928;
				array2[num3 + i] %= 928;
			}
			num += 69;
			num3 += 7;
		}
		return array2;
	}

	private static int mth_1256(int[] p_0, int p_1)
	{
		_ = 1;
		if (1 == 0)
		{
		}
		_ = -1;
		if (4 == 0)
		{
		}
		int num = p_0[p_1 / 16];
		_ = 8;
		if (2 == 0)
		{
		}
		if ((num & (32768 >> p_1 % 16)) != 0)
		{
			return 1;
		}
		return 0;
	}

	private static int[] mth_1257(string p_0)
	{
		int length = p_0.Length;
		int num;
		if (uint.MaxValue != 0)
		{
			num = length;
		}
		string text = p_0.PadRight(208, '0');
		string text2;
		if (6u != 0)
		{
			text2 = text;
		}
		int[] array = new int[13];
		int[] array2;
		if (2u != 0)
		{
			array2 = array;
		}
		for (int i = 0; i < 13; i++)
		{
			array2[i] = Convert.ToInt32(text2.Substring(i * 16, 16), 2);
		}
		int[] sourceArray = mth_1255(array2, num);
		int num2 = 0;
		switch (num)
		{
		case 59:
			num2 = 6;
			break;
		case 78:
			num2 = 8;
			break;
		case 88:
			num2 = 9;
			break;
		case 98:
			num2 = 10;
			break;
		case 108:
			num2 = 11;
			break;
		case 118:
			num2 = 12;
			break;
		case 138:
			num2 = 14;
			break;
		case 167:
			num2 = 17;
			break;
		case 197:
			num2 = 20;
			break;
		}
		int[] array3 = new int[num2];
		Array.Copy(sourceArray, array3, num2);
		return array3;
	}

	protected override bool mth_1044()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			ArrayList arrayList = new ArrayList();
			if (2u != 0)
			{
				fld_1232 = arrayList;
			}
			string fld_ = T181.mth_1282(T11.mth_75(mth_1189()), 1, fld_1311).fld_1328;
			string p_;
			if (2u != 0)
			{
				p_ = fld_;
			}
			fld_1232.AddRange(mth_1257(p_));
			int count = fld_1232.Count;
			int num;
			if (3u != 0)
			{
				num = count;
			}
			int num2;
			if (7u != 0)
			{
				num2 = -1;
			}
			for (int i = 0; i < 17; i++)
			{
				if (fld_1308[i][0] == fld_1311 && fld_1308[i][4] >= num)
				{
					num2 = i;
					break;
				}
			}
			if (num2 == -1)
			{
				throw new Exception();
			}
			fld_1226 = fld_1308[num2][0];
			fld_1225 = fld_1308[num2][1];
			mth_1225().Add("Pdf417Columns", fld_1226);
			mth_1225().Add("Pdf417Rows", fld_1225);
			int p_2 = fld_1308[num2][3];
			int[] p_3 = (int[])fld_1232.ToArray(typeof(int));
			fld_1232.AddRange(mth_1079(p_3, fld_1307, p_2, fld_1308[num2][5]));
			fld_1312 = num2;
			return true;
		}
		return false;
	}

	protected override void mth_1043()
	{
		if (true)
		{
			fld_1229 = 0.0;
		}
		double p_ = mth_1193() * mth_1195();
		if (2u != 0)
		{
			mth_1192(p_);
		}
		if (!mth_1044())
		{
			return;
		}
		int num = fld_1312;
		int num2;
		if (8u != 0)
		{
			num2 = num;
		}
		int num3 = fld_1309[0][num2];
		int num4;
		if (2u != 0)
		{
			num4 = num3;
		}
		int num5 = fld_1309[1][num2];
		int num6;
		if (5u != 0)
		{
			num6 = num5;
		}
		int num7 = fld_1309[2][num2];
		int num8;
		if (uint.MaxValue != 0)
		{
			num8 = num7;
		}
		int num9 = fld_1309[3][num2] / 3;
		int num10 = 0;
		int num11 = 0;
		for (int i = 1; i <= fld_1225; i++)
		{
			mth_1214(0.0);
			num11 = T125.fld_947[num4];
			if (fld_1226 != 3)
			{
				mth_1230(num11.ToString(), "bwbwbw", mth_1191(), fld_1229);
			}
			for (int j = 0; j < fld_1226; j++)
			{
				mth_1230(T154.fld_1224[num9][(int)fld_1232[num10]].ToString(), "bwbwbwbw", mth_1191(), fld_1229);
				num10++;
				if ((fld_1226 == 3 && j == 0) || (fld_1226 == 4 && j == 1))
				{
					mth_1230(T125.fld_948[num6].ToString(), "bwbwbw", mth_1191(), fld_1229);
				}
			}
			num11 = T125.fld_947[num8];
			mth_1230(num11.ToString(), "bwbwbw", mth_1191(), fld_1229);
			mth_1230("1", "b", mth_1191(), fld_1229);
			fld_1229 += mth_1191();
			num4++;
			num6++;
			num8++;
			num9++;
			if (num4 == 53)
			{
				num4 = 1;
			}
			if (num6 == 53)
			{
				num6 = 1;
			}
			if (num8 == 53)
			{
				num8 = 1;
			}
			if (num9 == 3)
			{
				num9 = 0;
			}
		}
	}
}
