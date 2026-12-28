using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T185 : T133
{
	private StringBuilder fld_1339;

	protected string fld_1340;

	private int fld_1341;

	private string[] fld_1342;

	protected int[] fld_1343;

	protected int[] fld_1344;

	protected int[] fld_1345;

	protected int[] fld_1346;

	protected int[] fld_1347;

	protected int[] fld_1348;

	protected int[,] fld_1349;

	protected string[] fld_1350;

	protected int[][] fld_1351;

	protected int[][] fld_1352;

	protected int fld_1353;

	protected int[] fld_1354;

	protected int fld_1355;

	protected int[] fld_1356;

	public T185()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (0 == 0)
		{
			fld_1339 = stringBuilder;
		}
		string empty = string.Empty;
		if (3u != 0)
		{
			fld_1340 = empty;
		}
		if (uint.MaxValue != 0)
		{
			fld_1341 = 2;
		}
		string[] array = new string[14]
		{
			"1", "00", "0100", "0101", "01100", "01101", "0111000", "0111001", "0111010", "0111011",
			"0111100", "0111101", "0111110", "0111111"
		};
		if (0 == 0)
		{
			fld_1342 = array;
		}
		int[] array2 = new int[5];
		if (2u != 0)
		{
			__RvaInit.Load(array2, "000000005C0100006C050000840B0000940F0000");
		}
		if (5u != 0)
		{
			fld_1343 = array2;
		}
		int[] array3 = new int[5];
		if (8u != 0)
		{
			__RvaInit.Load(array3, "04000000140000003400000068000000CC000000");
		}
		if (true)
		{
			fld_1344 = array3;
		}
		int[] array4 = new int[5];
		if (2u != 0)
		{
			__RvaInit.Load(array4, "0C0000000A000000080000000600000004000000");
		}
		if (6u != 0)
		{
			fld_1345 = array4;
		}
		fld_1346 = new int[5] { 5, 7, 9, 11, 13 };
		fld_1347 = new int[5] { 7, 5, 4, 3, 1 };
		fld_1348 = new int[5] { 2, 4, 5, 6, 8 };
		fld_1349 = new int[23, 8]
		{
			{ 1, 3, 9, 27, 81, 32, 96, 77 },
			{ 20, 60, 180, 118, 143, 7, 21, 63 },
			{ 189, 145, 13, 39, 117, 140, 209, 205 },
			{ 193, 157, 49, 147, 19, 57, 171, 91 },
			{ 62, 186, 136, 197, 169, 85, 44, 132 },
			{ 185, 133, 188, 142, 4, 12, 36, 108 },
			{ 113, 128, 173, 97, 80, 29, 87, 50 },
			{ 150, 28, 84, 41, 123, 158, 52, 156 },
			{ 46, 138, 203, 187, 139, 206, 196, 166 },
			{ 76, 17, 51, 153, 37, 111, 122, 155 },
			{ 43, 129, 176, 106, 107, 110, 119, 146 },
			{ 16, 48, 144, 10, 30, 90, 59, 177 },
			{ 109, 116, 137, 200, 178, 112, 125, 164 },
			{ 70, 210, 208, 202, 184, 130, 179, 115 },
			{ 134, 191, 151, 31, 93, 68, 204, 190 },
			{ 148, 22, 66, 198, 172, 94, 71, 2 },
			{ 6, 18, 54, 162, 64, 192, 154, 40 },
			{ 120, 149, 25, 75, 14, 42, 126, 167 },
			{ 79, 26, 78, 23, 69, 207, 199, 175 },
			{ 103, 98, 83, 38, 114, 131, 182, 124 },
			{ 161, 61, 183, 127, 170, 88, 53, 159 },
			{ 55, 165, 73, 8, 24, 72, 5, 15 },
			{ 45, 135, 194, 160, 58, 174, 100, 89 }
		};
		fld_1350 = new string[12]
		{
			"18411", "11481", "36411", "11463", "34611", "11643", "32811", "11823", "26511", "11562",
			"22911", "11922"
		};
		fld_1351 = new int[10][]
		{
			new int[2] { 0, 1 },
			new int[3] { 0, 3, 2 },
			new int[4] { 0, 5, 2, 7 },
			new int[5] { 0, 9, 2, 7, 4 },
			new int[6] { 0, 9, 2, 7, 6, 11 },
			new int[7] { 0, 9, 2, 7, 8, 11, 10 },
			new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 },
			new int[9] { 0, 1, 2, 3, 4, 5, 6, 9, 8 },
			new int[10] { 0, 1, 2, 3, 4, 5, 6, 9, 10, 11 },
			new int[11]
			{
				0, 1, 2, 3, 4, 7, 6, 9, 8, 11,
				10
			}
		};
		fld_1352 = new int[10][]
		{
			new int[3] { 0, 1, 2 },
			new int[5] { 0, 5, 6, 3, 4 },
			new int[7] { 0, 9, 10, 3, 4, 13, 14 },
			new int[9] { 0, 17, 18, 3, 4, 13, 14, 7, 8 },
			new int[11]
			{
				0, 17, 18, 3, 4, 13, 14, 11, 12, 21,
				22
			},
			new int[13]
			{
				0, 17, 18, 3, 4, 13, 14, 15, 16, 21,
				22, 19, 20
			},
			new int[15]
			{
				0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
				10, 11, 12, 13, 14
			},
			new int[17]
			{
				0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
				10, 11, 12, 17, 18, 15, 16
			},
			new int[19]
			{
				0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
				10, 11, 12, 17, 18, 19, 20, 21, 22
			},
			new int[21]
			{
				0, 1, 2, 3, 4, 5, 6, 7, 8, 13,
				14, 11, 12, 17, 18, 15, 16, 21, 22, 19,
				20
			}
		};
		fld_1355 = -1;
	}

	protected override int mth_570()
	{
		return 4;
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		string[] array = mth_1189().Split('|');
		string[] array2;
		if (3u != 0)
		{
			array2 = array;
		}
		string p_ = array2[0];
		if (2u != 0)
		{
			base.mth_1190(p_);
		}
		string obj = ((array2.Length > 1) ? array2[1] : string.Empty);
		if (7u != 0)
		{
			fld_995 = obj;
		}
		if (mth_568())
		{
			T11.mth_115(mth_1189());
		}
		else if (!T11.mth_83(mth_1189()))
		{
			throw new BarcodeException(11000);
		}
		if (fld_995.Length > 0)
		{
			if (mth_568())
			{
				T11.mth_115(fld_995);
			}
			else if (!T11.mth_83(fld_995))
			{
				throw new BarcodeException(11001);
			}
		}
		else
		{
			fld_994 = 0;
		}
		mth_1223(new T119());
		mth_572();
	}

	protected override void mth_572()
	{
		string text = T11.mth_75(mth_1189());
		if (uint.MaxValue != 0)
		{
			fld_1340 = text;
		}
		string text2 = mth_1304();
		string text3;
		if (uint.MaxValue != 0)
		{
			text3 = text2;
		}
		bool flag;
		if (4u != 0)
		{
			flag = false;
		}
		int length = text3.Length;
		int num;
		if (8u != 0)
		{
			num = length;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (8u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		double p_ = 0.0 - mth_1193();
		if (4u != 0)
		{
			mth_1214(p_);
		}
		int i;
		if (2u != 0)
		{
			i = 0;
		}
		for (; i < num; i++)
		{
			if (mth_1221() == 0.0)
			{
				string p_2 = text3.Substring(i, 1);
				string p_3 = (flag ? "b" : "x");
				if (8u != 0)
				{
					mth_1229(p_2, p_3);
				}
			}
			else
			{
				if (flag)
				{
					fld_1299.mth_485().Add(new T152(mth_1213(), 0.0, (double)((byte)text3[i] - 48) * mth_1193() + mth_1221(), mth_1191()));
				}
				double p_4 = mth_1213() + (double)((byte)text3[i] - 48) * mth_1193();
				if (0 == 0)
				{
					mth_1214(p_4);
				}
			}
			stringBuilder2.Append(flag ? "1".PadRight((byte)text3[i] - 48, '1') : "0".PadRight((byte)text3[i] - 48, '0'));
			bool flag2 = !flag;
			if (6u != 0)
			{
				flag = flag2;
			}
		}
		if (mth_1201())
		{
			if (Regex.IsMatch(mth_1189(), "[Ê-Í]"))
			{
				mth_1186(T11.mth_81(mth_1189().Replace('È'.ToString(), string.Empty)));
			}
			else
			{
				mth_1186(T11.mth_80(mth_1189()));
			}
		}
		if (fld_994 <= 0)
		{
			return;
		}
		T172 t = null;
		if (fld_994 == 1)
		{
			try
			{
				t = new T174();
				((T174)t).fld_1311 = mth_130();
				t.mth_1190(fld_995);
				t.mth_1194(mth_1193());
				t.mth_1196(mth_1195());
				t.mth_1226();
				if (t.mth_1225().Count > 0)
				{
					foreach (object key in t.mth_1225().Keys)
					{
						mth_1225().Add(key, t.mth_1225()[key]);
					}
				}
			}
			catch
			{
				fld_994 = 2;
			}
		}
		if (fld_994 == 2)
		{
			t = new T198();
			((T198)t).fld_1400 = mth_130();
			t.mth_1190(fld_995);
			t.mth_1194(mth_1193());
			t.mth_1196(mth_1195());
			t.mth_1226();
			if (t.mth_1225().Count > 0)
			{
				foreach (object key2 in t.mth_1225().Keys)
				{
					mth_1225().Add(key2, t.mth_1225()[key2]);
				}
			}
		}
		if (t.mth_1224().mth_485().Count <= 0)
		{
			return;
		}
		T119 t2 = new T119();
		t2.mth_485().AddRange(mth_1224().mth_485());
		mth_1224().mth_485().Clear();
		T123 t3 = t.mth_1224().mth_486();
		t2.mth_486();
		double num2 = mth_1193();
		double num3 = t3.mth_514();
		for (int j = 0; j < t.mth_1224().mth_485().Count; j++)
		{
			T152 value = t.mth_1224().mth_485()[j];
			value.mth_1009(value.mth_1008() + num2);
			t.mth_1224().mth_485()[j] = value;
		}
		mth_1224().mth_485().AddRange(t.mth_1224().mth_485());
		for (int k = 0; k < t2.mth_485().Count; k++)
		{
			T152 value = t2.mth_485()[k];
			value.mth_1011(value.mth_1010() + (num3 + mth_1193()));
			t2.mth_485()[k] = value;
		}
		mth_1224().mth_485().AddRange(t2.mth_485());
		double num4 = 3.0 * mth_1193();
		int num5 = -1;
		int num6 = -1;
		for (int l = 4; l < stringBuilder2.Length - 4; l++)
		{
			if ((l - 19) % 49 == 0)
			{
				num5++;
				num6 = l;
			}
			if (l > 18 && l - num6 <= 15)
			{
				if (stringBuilder2[l] == '0' && stringBuilder2[l - 1] == '1')
				{
					flag = true;
				}
				if ((stringBuilder2[l] == '0') & flag)
				{
					mth_1224().mth_485().Add(new T152(num4, num3, mth_1193(), mth_1193(), _0006: true));
				}
				if (stringBuilder2[l] == '0')
				{
					flag = !flag;
				}
			}
			else if (stringBuilder2[l] == '0')
			{
				mth_1224().mth_485().Add(new T152(num4, num3, mth_1193(), mth_1193(), _0006: true));
			}
			num4 += mth_1193();
		}
	}

	protected string mth_1304()
	{
		bool flag = fld_994 > 0;
		if (6u != 0)
		{
			fld_973 = flag;
		}
		fld_1339.Append(fld_973 ? "1" : "0");
		fld_1339.Append(mth_1310());
		fld_1339.Append(mth_1311());
		if (fld_1341 == 1 || fld_1341 == 2 || fld_1341 == 5 || fld_1341 == 6)
		{
			int num = fld_1342[fld_1341 - 1].Length + 1;
			int index;
			if (4u != 0)
			{
				index = num;
			}
			int num2 = (fld_1339.Length + 2) / 12 + 1;
			int num3 = ((num2 % 2 == 0) ? 48 : 49);
			char value;
			if (8u != 0)
			{
				value = (char)num3;
			}
			int num4 = ((num2 <= 14) ? 48 : 49);
			char value2;
			if (7u != 0)
			{
				value2 = (char)num4;
			}
			fld_1339.Insert(index, value2);
			fld_1339.Insert(index, value);
		}
		string text = fld_1339.ToString();
		string text2;
		if (2u != 0)
		{
			text2 = text;
		}
		int num5 = text2.Length / 12;
		int num6;
		if (uint.MaxValue != 0)
		{
			num6 = num5;
		}
		if (num6 > 21)
		{
			throw new BarcodeException(15000);
		}
		if (2u != 0)
		{
			fld_1353 = num6;
		}
		int[] array = new int[num6];
		int[] array2;
		if (true)
		{
			array2 = array;
		}
		int[] array3 = new int[num6];
		int[] array4;
		if (3u != 0)
		{
			array4 = array3;
		}
		int[] array5 = new int[num6];
		int[] array6;
		if (4u != 0)
		{
			array6 = array5;
		}
		string[] array7 = new string[num6];
		int num7 = 0;
		for (int i = 0; i < num6; i++)
		{
			array2[i] = mth_1314(text2.Substring(i * 12, 12));
			num7 = mth_1306(array2[i]);
			if (num7 == -1)
			{
				throw new BarcodeException(11000);
			}
			array4[i] = (array2[i] - fld_1343[num7]) / fld_1344[num7];
			array6[i] = (array2[i] - fld_1343[num7]) % fld_1344[num7];
			array7[i] = mth_577(i, num7, array4[i], array6[i]);
		}
		int num8 = mth_1305(num6 + 1);
		if (num8 == -1)
		{
			throw new BarcodeException(11000);
		}
		fld_1356 = fld_1351[num8];
		int num9 = fld_1356.Length;
		string[] array8 = new string[num9];
		fld_1354 = new int[num9];
		for (int j = 0; j < num9; j++)
		{
			array8[j] = fld_1350[fld_1356[j]];
			fld_1354[j] = ((fld_1356[j] % 2 == 0) ? 1 : 2);
		}
		int num10 = mth_1308(array7, num8);
		int num11 = 211 * (num6 + 1 - 4) + num10;
		num7 = mth_1306(num11);
		int p_ = (num11 - fld_1343[num7]) / fld_1344[num7];
		int p_2 = (num11 - fld_1343[num7]) % fld_1344[num7];
		string value3 = mth_577(0, num7, p_, p_2);
		StringBuilder stringBuilder = new StringBuilder("11");
		stringBuilder.Append(value3);
		int num12 = 0;
		int num13 = 0;
		bool flag2 = true;
		num9 = array8.Length + array7.Length;
		for (int k = 0; k < num9; k++)
		{
			if (flag2)
			{
				stringBuilder.Append(array8[num12]);
				flag2 = false;
				num12++;
				continue;
			}
			if (num13 % 2 == 0)
			{
				stringBuilder.Append(T110.mth_450(array7[num13]));
			}
			else
			{
				stringBuilder.Append(array7[num13]);
			}
			if (num13 % 2 != 0)
			{
				flag2 = true;
			}
			num13++;
		}
		stringBuilder.Append("11");
		return stringBuilder.ToString();
	}

	protected int mth_1305(int p_0)
	{
		_ = 0;
		if (6 == 0)
		{
		}
		if (p_0 == 4)
		{
			return 0;
		}
		_ = 1;
		if (2 == 0)
		{
		}
		if (p_0 >= 5)
		{
			_ = 5;
			if (8 == 0)
			{
			}
			if (p_0 <= 6)
			{
				return 1;
			}
		}
		if (p_0 >= 7 && p_0 <= 8)
		{
			return 2;
		}
		if (p_0 >= 9 && p_0 <= 10)
		{
			return 3;
		}
		if (p_0 >= 11 && p_0 <= 12)
		{
			return 4;
		}
		if (p_0 >= 13 && p_0 <= 14)
		{
			return 5;
		}
		if (p_0 >= 15 && p_0 <= 16)
		{
			return 6;
		}
		if (p_0 >= 17 && p_0 <= 18)
		{
			return 7;
		}
		if (p_0 >= 19 && p_0 <= 20)
		{
			return 8;
		}
		if (p_0 >= 21 && p_0 <= 22)
		{
			return 9;
		}
		return -1;
	}

	protected int mth_1306(int p_0)
	{
		_ = 5;
		if (5 == 0)
		{
		}
		if (p_0 >= 0)
		{
			_ = 0;
			if (-1 == 0)
			{
			}
			if (p_0 <= 347)
			{
				return 0;
			}
		}
		_ = 8;
		if (4 == 0)
		{
		}
		if (p_0 >= 348 && p_0 <= 1387)
		{
			return 1;
		}
		if (p_0 >= 1388 && p_0 <= 2947)
		{
			return 2;
		}
		if (p_0 >= 2948 && p_0 <= 3987)
		{
			return 3;
		}
		if (p_0 >= 3988 && p_0 <= 4194)
		{
			return 4;
		}
		return -1;
	}

	protected override string mth_577(int p_0, int p_1, int p_2, int p_3)
	{
		int[] array = mth_576(p_2, fld_1345[p_1], fld_1347[p_1], 0);
		int[] array2;
		if (7u != 0)
		{
			array2 = array;
		}
		int[] array3 = mth_576(p_3, fld_1346[p_1], fld_1348[p_1], 1);
		int[] array4;
		if (2u != 0)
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

	protected int mth_1308(string[] p_0, int p_1)
	{
		int num;
		if (2u != 0)
		{
			num = 0;
		}
		if (2u != 0)
		{
			int num2 = 0;
		}
		int i;
		if (8u != 0)
		{
			i = 0;
		}
		for (; i < p_0.Length; i++)
		{
			int num2 = fld_1352[p_1][i];
			for (int j = 0; j < 8; j++)
			{
				num += mth_578(p_0[i][j]) * fld_1349[num2, j];
			}
		}
		return num % 211;
	}

	private string mth_1309(int p_0, string p_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (8u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num;
		if (6u != 0)
		{
			num = 1;
		}
		int num2;
		if (7u != 0)
		{
			num2 = 0;
		}
		int length = p_1.Length;
		int num3;
		if (6u != 0)
		{
			num3 = length;
		}
		if (num3 > 1)
		{
			while (num2 < num3)
			{
				switch (num)
				{
				case 1:
					if (num2 + 1 < num3 && mth_1316(p_1[num2]) && mth_1316(p_1[num2 + 1]))
					{
						stringBuilder2.Append(mth_1319(p_1[num2], p_1[num2 + 1]));
						int num4 = num2 + 2;
						if (true)
						{
							num2 = num4;
						}
					}
					else if (num3 - num2 >= 2)
					{
						stringBuilder2.Append("0000");
						if (8u != 0)
						{
							num = 2;
						}
					}
					else
					{
						if (num3 - num2 != 1)
						{
							break;
						}
						if (!T110.mth_451(p_1[num2]))
						{
							stringBuilder2.Append("0000");
							if (4u != 0)
							{
								num = 2;
							}
							break;
						}
						int num5 = 12 - (stringBuilder2.Length + p_0) % 12;
						int num6;
						if (7u != 0)
						{
							num6 = num5;
						}
						if (num6 == 12)
						{
							if (4u != 0)
							{
								num6 = 0;
							}
						}
						if (stringBuilder2.Length + p_0 < 36)
						{
							int num7 = 36 - (stringBuilder2.Length + p_0);
							if (3u != 0)
							{
								num6 = num7;
							}
						}
						if (num6 >= 4 && num6 <= 6)
						{
							stringBuilder2.Append(mth_1313(1 + mth_578(p_1[num2]), 4));
						}
						else
						{
							stringBuilder2.Append(mth_1319(p_1[num2], 'È'));
						}
						num2++;
					}
					break;
				case 2:
				{
					if (!mth_1317(p_1[num2]))
					{
						stringBuilder2.Append("00100");
						num = 3;
						break;
					}
					if (p_1[num2] == 'È')
					{
						stringBuilder2.Append(mth_1320(p_1[num2]));
						num2++;
						num = 1;
						break;
					}
					bool flag4 = true;
					if (num3 - num2 >= 4)
					{
						for (int k = num2; k < num3; k++)
						{
							if (!mth_1316(p_1[k]))
							{
								flag4 = false;
								break;
							}
						}
					}
					else
					{
						flag4 = false;
					}
					if (flag4)
					{
						stringBuilder2.Append("000");
						num = 1;
					}
					else if (num3 - num2 >= 6)
					{
						bool flag5 = (p_1[num2] == 'È' && p_1[num2 + 1] == 'È') || (p_1[num2 + 2] == 'È' && p_1[num2 + 3] == 'È') || (p_1[num2 + 4] == 'È' && p_1[num2 + 5] == 'È');
						if (mth_1316(p_1[num2]) && mth_1316(p_1[num2 + 1]) && mth_1316(p_1[num2 + 2]) && mth_1316(p_1[num2 + 3]) && mth_1316(p_1[num2 + 4]) && mth_1316(p_1[num2 + 5]) && !flag5)
						{
							stringBuilder2.Append("000");
							num = 1;
						}
						else
						{
							stringBuilder2.Append(mth_1320(p_1[num2]));
							num2++;
						}
					}
					else
					{
						stringBuilder2.Append(mth_1320(p_1[num2]));
						num2++;
					}
					break;
				}
				case 3:
					if (p_1[num2] == 'È')
					{
						stringBuilder2.Append(mth_1321(p_1[num2]));
						num2++;
						num = 1;
					}
					else if (num3 - num2 >= 5)
					{
						if (mth_1317(p_1[num2]) && mth_1317(p_1[num2 + 1]) && mth_1317(p_1[num2 + 2]) && mth_1317(p_1[num2 + 3]) && mth_1317(p_1[num2 + 4]) && num3 - (num2 + 4) >= 10)
						{
							bool flag = false;
							for (int i = num2 + 4; i <= num2 + 14; i++)
							{
								if (!mth_1317(p_1[i]) && mth_1318(p_1[i]))
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								stringBuilder2.Append("00100");
								num = 2;
							}
							else
							{
								stringBuilder2.Append(mth_1321(p_1[num2]));
								num2++;
							}
						}
						else
						{
							stringBuilder2.Append(mth_1321(p_1[num2]));
							num2++;
						}
					}
					else if (num3 - num2 >= 4)
					{
						bool flag2 = (p_1[num2] == 'È' && p_1[num2 + 1] == 'È') || (p_1[num2 + 2] == 'È' && p_1[num2 + 3] == 'È');
						if (mth_1316(p_1[num2]) && mth_1316(p_1[num2 + 1]) && mth_1316(p_1[num2 + 2]) && mth_1316(p_1[num2 + 3]) && !flag2 && num3 - (num2 + 4) >= 10)
						{
							bool flag3 = false;
							for (int j = num2 + 4; j <= num2 + 14; j++)
							{
								if (!mth_1317(p_1[j]) && mth_1318(p_1[j]))
								{
									flag3 = true;
									break;
								}
							}
							if (!flag3)
							{
								stringBuilder2.Append("000");
								num = 1;
							}
							else
							{
								stringBuilder2.Append(mth_1321(p_1[num2]));
								num2++;
							}
						}
						else
						{
							stringBuilder2.Append(mth_1321(p_1[num2]));
							num2++;
						}
					}
					else
					{
						stringBuilder2.Append(mth_1321(p_1[num2]));
						num2++;
					}
					break;
				}
			}
		}
		int num8 = stringBuilder2.Length + p_0;
		int num9 = 0;
		if (num8 < 36)
		{
			num9 = 36 - num8;
		}
		else if (num8 % 12 != 0)
		{
			int num10 = num8 / 12;
			num9 = 12 * (num10 + 1) - num8;
		}
		if (fld_1355 > -1)
		{
			int num11 = (num8 + num9) / 12 + 1;
			int num12 = num11 / fld_1355;
			if (num11 - fld_1355 * num12 == 1)
			{
				num9 += 12;
			}
		}
		if (num == 1 && num9 > 0)
		{
			if (num9 >= 4)
			{
				stringBuilder2.Append("0000");
				num9 -= 4;
			}
			else
			{
				stringBuilder2.Append("0".PadLeft(num9, '0'));
				num9 = 0;
			}
		}
		if (num9 > 0)
		{
			string text = "00100";
			int num13 = 0;
			for (int l = 0; l < num9; l++)
			{
				stringBuilder2.Append(text[num13]);
				num13++;
				if (num13 > 4)
				{
					num13 = 0;
				}
			}
		}
		return stringBuilder2.ToString();
	}

	private string mth_1310()
	{
		if (fld_1340.Length >= 16 && fld_1340[0] == '0' && fld_1340[1] == '1')
		{
			if (7u != 0)
			{
				fld_1341 = 1;
			}
		}
		else if (8u != 0)
		{
			fld_1341 = 2;
		}
		if (fld_1340.Length >= 20 && fld_1341 == 1 && fld_1340[2] == '9' && fld_1340[16] == '3')
		{
			if (fld_1340.Length >= 26 && fld_1340[17] == '1' && fld_1340[18] == '0' && fld_1340[20] == '0')
			{
				float num = float.Parse(fld_1340.Substring(20, 6));
				float num2;
				if (8u != 0)
				{
					num2 = num;
				}
				if (fld_1340[19] == '3' && fld_1340.Length == 26 && (double)(num2 / 1000f) <= 32.767)
				{
					if (8u != 0)
					{
						fld_1341 = 3;
					}
				}
				if (fld_1340.Length == 34)
				{
					if (fld_1340[26] == '1' && fld_1340[27] == '1')
					{
						if (0 == 0)
						{
							fld_1341 = 7;
						}
					}
					if (fld_1340[26] == '1' && fld_1340[27] == '3')
					{
						if (8u != 0)
						{
							fld_1341 = 9;
						}
					}
					if (fld_1340[26] == '1' && fld_1340[27] == '5')
					{
						if (0 == 0)
						{
							fld_1341 = 11;
						}
					}
					if (fld_1340[26] == '1' && fld_1340[27] == '7')
					{
						if (5u != 0)
						{
							fld_1341 = 13;
						}
					}
				}
			}
			if (fld_1340.Length >= 26 && fld_1340[17] == '2' && fld_1340[18] == '0' && fld_1340[20] == '0')
			{
				float num3 = float.Parse(fld_1340.Substring(20, 6));
				float num4 = default;
				if (0 == 0)
				{
					num4 = num3;
				}
				if ((fld_1340[19] == '2' || fld_1340[19] == '3') && fld_1340.Length == 26)
				{
					if (fld_1340[19] == '3')
					{
						if ((double)(num4 / 1000f) <= 22.767)
						{
							if (0 == 0)
							{
								fld_1341 = 4;
							}
						}
					}
					else if ((double)(num4 / 100f) <= 99.99)
					{
						fld_1341 = 4;
					}
				}
				if (fld_1340.Length == 34)
				{
					if (fld_1340[26] == '1' && fld_1340[27] == '1')
					{
						fld_1341 = 8;
					}
					if (fld_1340[26] == '1' && fld_1340[27] == '3')
					{
						fld_1341 = 10;
					}
					if (fld_1340[26] == '1' && fld_1340[27] == '5')
					{
						fld_1341 = 12;
					}
					if (fld_1340[26] == '1' && fld_1340[27] == '7')
					{
						fld_1341 = 14;
					}
				}
			}
			if (fld_1340[17] == '9')
			{
				if (fld_1340[18] == '2' && fld_1340[19] >= '0' && fld_1340[19] <= '3' && fld_1340.Length <= 35)
				{
					fld_1341 = 5;
				}
				if (fld_1340[18] == '3' && fld_1340[19] >= '0' && fld_1340[19] <= '3' && fld_1340.Length <= 35)
				{
					fld_1341 = 6;
				}
			}
		}
		return fld_1342[fld_1341 - 1];
	}

	private string mth_1311()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = default;
		if (0 == 0)
		{
			stringBuilder2 = stringBuilder;
		}
		if (fld_1341 == 1)
		{
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(2, 1)), 4));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(3, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(6, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(9, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(12, 3)), 10));
		}
		else if (fld_1341 == 3 || fld_1341 == 4 || fld_1341 == 5 || fld_1341 == 6)
		{
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(3, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(6, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(9, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(12, 3)), 10));
			if (fld_1341 == 4 && fld_1340[20] == '3')
			{
				stringBuilder2.Append(mth_1313(10000 + int.Parse(fld_1340.Substring(20, 6)), 15));
			}
			else if (fld_1341 == 3 || fld_1341 == 4)
			{
				stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(20, 6)), 15));
			}
			else if (fld_1341 == 5)
			{
				stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(19, 1)), 2));
			}
			else if (fld_1341 == 6)
			{
				stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(19, 1)), 2));
				stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(20, 3)), 10));
			}
		}
		else if (fld_1341 >= 7 && fld_1341 <= 14)
		{
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(3, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(6, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(9, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(12, 3)), 10));
			stringBuilder2.Append(mth_1313(int.Parse(fld_1340.Substring(19, 1) + fld_1340.Substring(21, 5)), 20));
			int p_ = default;
			if (fld_1340.Length == 34)
			{
				int num = int.Parse(fld_1340.Substring(28, 2)) * 384 + (int.Parse(fld_1340.Substring(30, 2)) - 1) * 32 + int.Parse(fld_1340.Substring(32, 2));
				if (0 == 0)
				{
					p_ = num;
				}
			}
			else if (8u != 0)
			{
				p_ = 38400;
			}
			stringBuilder2.Append(mth_1313(p_, 16));
		}
		int num2;
		if (7u != 0)
		{
			num2 = -1;
		}
		if (fld_1341 == 1)
		{
			if (3u != 0)
			{
				num2 = 16;
			}
		}
		else if (fld_1341 == 2)
		{
			if (3u != 0)
			{
				num2 = 0;
			}
		}
		else if (fld_1341 == 5)
		{
			if (7u != 0)
			{
				num2 = 20;
			}
		}
		else if (fld_1341 == 6)
		{
			if (5u != 0)
			{
				num2 = 23;
			}
		}
		if (num2 > -1)
		{
			stringBuilder2.Append(mth_1309(fld_1339.Length + stringBuilder2.Length + 2, fld_1340.Substring(num2)));
		}
		return stringBuilder2.ToString();
	}

	private string mth_1312(int p_0)
	{
		_ = 1;
		if (-1 == 0)
		{
		}
		_ = 5;
		if (-1 == 0)
		{
		}
		return mth_1313(p_0, 0);
	}

	private string mth_1313(int p_0, int p_1)
	{
		_ = 3;
		if (false)
		{
		}
		string text = Convert.ToString(p_0, 2);
		_ = 7;
		if (5 == 0)
		{
		}
		return text.PadLeft(p_1, '0');
	}

	private int mth_1314(string p_0)
	{
		_ = 4;
		if (false)
		{
		}
		return Convert.ToInt32(p_0, 2);
	}

	private byte mth_1315(string p_0)
	{
		_ = 5;
		if (-1 == 0)
		{
		}
		return Convert.ToByte(p_0, 2);
	}

	private bool mth_1316(char p_0)
	{
		char p_1 = p_0;
		_ = 6;
		if (1 == 0)
		{
		}
		if (!T110.mth_451(p_1))
		{
			char c = p_0;
			_ = 7;
			if (false)
			{
			}
			return c == 'È';
		}
		return true;
	}

	private bool mth_1317(char p_0)
	{
		char p_1 = p_0;
		_ = 6;
		if (2 == 0)
		{
		}
		if (!T110.mth_451(p_1))
		{
			char p_2 = p_0;
			_ = 5;
			if (1 == 0)
			{
			}
			if (!T110.mth_452(p_2))
			{
				char c = p_0;
				_ = 7;
				if (8 == 0)
				{
				}
				if (c != 'È' && p_0 != '*' && p_0 != ',' && p_0 != '-' && p_0 != '.')
				{
					return p_0 == '/';
				}
			}
		}
		return true;
	}

	private static bool mth_1318(char p_0)
	{
		char p_1 = p_0;
		_ = 4;
		if (2 == 0)
		{
		}
		if (!T110.mth_451(p_1))
		{
			char p_2 = p_0;
			_ = 1;
			if (5 == 0)
			{
			}
			if (!T110.mth_452(p_2))
			{
				char p_3 = p_0;
				_ = 7;
				if (-1 == 0)
				{
				}
				if (!T110.mth_453(p_3) && p_0 != 'È' && p_0 != '!' && p_0 != '"' && p_0 != '%' && p_0 != '&' && p_0 != '\'' && p_0 != '(' && p_0 != ')' && p_0 != '*' && p_0 != '+' && p_0 != ',' && p_0 != '-' && p_0 != '.' && p_0 != '/' && p_0 != ':' && p_0 != ';' && p_0 != '<' && p_0 != '=' && p_0 != '>' && p_0 != '?' && p_0 != '_')
				{
					return p_0 == ' ';
				}
			}
		}
		return true;
	}

	private string mth_1319(char p_0, char p_1)
	{
		int num = ((p_0 == 'È') ? 10 : mth_578(p_0));
		int num2;
		if (3u != 0)
		{
			num2 = num;
		}
		int num3 = ((p_1 == 'È') ? 10 : mth_578(p_1));
		int num4 = default;
		if (0 == 0)
		{
			num4 = num3;
		}
		if (num2 == 10 && num4 == 10)
		{
			throw new BarcodeException(11000);
		}
		return mth_1313(11 * num2 + num4 + 8, 7);
	}

	private string mth_1320(char p_0)
	{
		char p_1 = p_0;
		_ = 7;
		if (1 == 0)
		{
		}
		if (T110.mth_451(p_1))
		{
			_ = 1;
			if (4 == 0)
			{
			}
			char c = p_0;
			_ = 5;
			if (3 == 0)
			{
			}
			return mth_1313((byte)c - 43, 5);
		}
		if (T110.mth_452(p_0))
		{
			return mth_1313((byte)p_0 - 33, 6);
		}
		return p_0 switch
		{
			'È' => "01111",
			'*' => "111010",
			',' => "111011",
			'-' => "111100",
			'.' => "111101",
			_ => "111110",
		};
	}

	private string mth_1321(char p_0)
	{
		char p_1 = p_0;
		_ = 5;
		if (5 == 0)
		{
		}
		if (T110.mth_451(p_1))
		{
			_ = 6;
			if (2 == 0)
			{
			}
			char c = p_0;
			_ = 0;
			if (7 == 0)
			{
			}
			return mth_1313((byte)c - 43, 5);
		}
		char p_2 = p_0;
		_ = 6;
		if (7 == 0)
		{
		}
		if (T110.mth_452(p_2))
		{
			_ = 4;
			if (-1 == 0)
			{
			}
			return mth_1313((byte)p_0 - 1, 7);
		}
		if (T110.mth_453(p_0))
		{
			return mth_1313((byte)p_0 - 7, 7);
		}
		return p_0 switch
		{
			'È' => "01111",
			'!' => "11101000",
			'"' => "11101001",
			'%' => "11101010",
			'&' => "11101011",
			'\'' => "11101100",
			'(' => "11101101",
			')' => "11101110",
			'*' => "11101111",
			'+' => "11110000",
			',' => "11110001",
			'-' => "11110010",
			'.' => "11110011",
			'/' => "11110100",
			':' => "11110101",
			';' => "11110110",
			'<' => "11110111",
			'=' => "11111000",
			'>' => "11111001",
			'?' => "11111010",
			'_' => "11111011",
			_ => "11111100",
		};
	}
}
