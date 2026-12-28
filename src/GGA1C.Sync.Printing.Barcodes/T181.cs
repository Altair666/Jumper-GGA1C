using System;
using System.Text;

internal class T181
{
	internal struct T182
	{
		internal int fld_1324;

		internal short fld_1325;

		internal short fld_1326;

		internal short fld_1327;
	}

	internal struct T183
	{
		internal string fld_1328;

		internal int fld_1329;

		internal int fld_1330;

		internal int fld_1331;
	}

	private static string fld_1322;

	private static StringBuilder fld_1323;

	public T181()
	{
		_ = -1;
		if (4 == 0)
		{
		}
	}

	static T181()
	{
		if (3u != 0)
		{
			fld_1322 = null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (8u != 0)
		{
			fld_1323 = stringBuilder;
		}
	}

	internal static T183 mth_1282(string p_0, short p_1, short p_2)
	{
		short num = p_2;
		short num2;
		if (6u != 0)
		{
			num2 = num;
		}
		short num3;
		if (3u != 0)
		{
			num3 = 0;
		}
		short num4;
		if (true)
		{
			num4 = 0;
		}
		if (7u != 0)
		{
			fld_1322 = p_0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (6u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num5;
		if (8u != 0)
		{
			num5 = 0;
		}
		if (5u != 0)
		{
			int num6 = -1;
		}
		short num7;
		if (6u != 0)
		{
			num7 = 1;
		}
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4;
		if (6u != 0)
		{
			stringBuilder4 = stringBuilder3;
		}
		int num8;
		if (2u != 0)
		{
			num8 = 1;
		}
		int num9 = 0;
		bool flag = false;
		bool flag2 = false;
		if ((fld_1322.StartsWith("11") || fld_1322.StartsWith("17")) && fld_1322.Length >= 8)
		{
			num8 = 2;
		}
		else if (fld_1322.StartsWith("90"))
		{
			num8 = 3;
		}
		switch (num8)
		{
		case 1:
			stringBuilder2.Append('0');
			stringBuilder4.Append(fld_1322);
			break;
		case 2:
			stringBuilder2.Append("10");
			if (fld_1322.StartsWith("11") || fld_1322.StartsWith("17"))
			{
				string text5 = fld_1322.Substring(2, 6);
				int p_3 = int.Parse(text5.Substring(0, 2)) * 384 + (int.Parse(text5.Substring(2, 2)) - 1) * 32 + int.Parse(text5.Substring(4, 2));
				stringBuilder2.Append(mth_1285(p_3, 16));
				stringBuilder2.Append((fld_1322[1] == '1') ? "0" : "1");
				num5 = 8;
				if (fld_1322.Length - num5 >= 2 && fld_1322.Substring(num5, 2) == "10")
				{
					num5 += 2;
				}
				else
				{
					stringBuilder4.Append('È');
				}
			}
			else
			{
				stringBuilder2.Append("11");
				num5 = 2;
			}
			T0.mth_0(stringBuilder4, fld_1322, num5);
			break;
		case 3:
		{
			int num6 = fld_1322.IndexOf('È', 2);
			string text = ((num6 == -1) ? fld_1322.Substring(2) : fld_1322.Substring(2, num6 - 2));
			int length = text.Length;
			if (length > 0)
			{
				string text2 = ((length >= 4) ? text.Substring(0, 4) : text);
				bool flag3 = false;
				int num10 = 0;
				int num11 = 0;
				for (num11 = 0; num11 < text2.Length; num11++)
				{
					if (mth_1288(text2[num11]))
					{
						flag3 = true;
						num10++;
						break;
					}
					if ((num11 == 0 && mth_1289(text2[num11])) || (num11 > 0 && mth_1290(text2[num11])))
					{
						num10++;
						continue;
					}
					flag3 = false;
					break;
				}
				if (flag3)
				{
					stringBuilder2.Append("11");
					num5 += 2;
					string text3 = text.Substring(num10);
					int num12 = 0;
					int num13 = 0;
					int num14 = 0;
					for (num11 = 0; num11 < length - num10; num11++)
					{
						if (mth_1288(text3[num11]))
						{
							num12++;
							continue;
						}
						if (mth_1290(text3[num11]))
						{
							num14++;
							continue;
						}
						if (mth_1291(text3[num11]))
						{
							num13++;
							continue;
						}
						throw new ArgumentOutOfRangeException("Invalid char!");
					}
					if (num13 > 0)
					{
						stringBuilder2.Append('0');
						num9 = 1;
					}
					else if (num12 > num14)
					{
						stringBuilder2.Append("11");
						num9 = 2;
					}
					else
					{
						stringBuilder2.Append("10");
						num9 = 3;
					}
					if (num6 > -1 && (fld_1322.Substring(num6 + 1).StartsWith("21") || fld_1322.Substring(num6 + 1).StartsWith("8004")))
					{
						if (fld_1322.Substring(num6 + 1).StartsWith("21"))
						{
							stringBuilder2.Append("10");
							flag = true;
						}
						else
						{
							stringBuilder2.Append("11");
							flag2 = true;
						}
					}
					else
					{
						stringBuilder2.Append('0');
					}
					num5 += num10;
					int num15 = ((num10 != 0) ? int.Parse(text.Substring(0, num10 - 1)) : 0);
					string text4 = "BDHIJKLNPQRSTVWZ";
					if (num15 < 31 && text4.IndexOf(text[num10 - 1]) > -1)
					{
						stringBuilder2.Append(mth_1285(num15, 5));
						stringBuilder2.Append(mth_1285(text4.IndexOf(text[num10 - 1]), 4));
					}
					else
					{
						stringBuilder2.Append("11111");
						stringBuilder2.Append(mth_1285(num15, 10));
						stringBuilder2.Append(mth_1285((byte)text[num10 - 1] - 65, 5));
					}
					switch (num9)
					{
					case 2:
						for (num11 = 0; num11 < text3.Length; num11++)
						{
							if (mth_1288(text3[num11]))
							{
								stringBuilder2.Append(mth_1285((byte)text3[num11] - 65, 5));
							}
							else
							{
								stringBuilder2.Append(mth_1285((byte)text3[num11] + 4, 6));
							}
							num5++;
						}
						if (num6 > -1)
						{
							stringBuilder2.Append("11111");
							num5++;
						}
						T0.mth_0(stringBuilder4, fld_1322, num5);
						break;
					case 1:
						for (num11 = 0; num11 < text3.Length; num11++)
						{
							stringBuilder2.Append(mth_1292(text3[num11]));
							num5++;
						}
						if (num6 > -1)
						{
							stringBuilder2.Append(mth_1292('È'));
							num5++;
						}
						T0.mth_0(stringBuilder4, fld_1322, num5);
						break;
					default:
						stringBuilder4.Append(text3);
						if (num6 > -1)
						{
							stringBuilder4.Append('È');
						}
						if (flag)
						{
							T0.mth_0(stringBuilder4, fld_1322, 2 + text3.Length + 1 + 2);
						}
						if (flag2)
						{
							T0.mth_0(stringBuilder4, fld_1322, 2 + text3.Length + 1 + 4);
						}
						break;
					}
				}
				else
				{
					stringBuilder4.Append(fld_1322);
				}
			}
			else
			{
				stringBuilder4.Append(fld_1322);
			}
			break;
		}
		}
		string text6 = stringBuilder4.ToString();
		int length2 = text6.Length;
		if (length2 > 0)
		{
			int num16 = 0;
			while (num16 < length2)
			{
				if (num7 == 1)
				{
					if (length2 - num16 >= 2 && !mth_1293(text6.Substring(num16, 2)))
					{
						stringBuilder2.Append("0000");
						num7 = 2;
					}
					else if (length2 - num16 == 1)
					{
						if (mth_1290(text6[num16]))
						{
							T182 t = mth_1283(p_1, num2, stringBuilder2.Length, num3, num4);
							if (p_1 == 3)
							{
								num2 = t.fld_1325;
								num3 = t.fld_1326;
								num4 = t.fld_1327;
							}
							int fld_ = t.fld_1324;
							if (fld_ == -1)
							{
								throw new ArgumentOutOfRangeException();
							}
							int num17 = fld_ - stringBuilder2.Length;
							if (num17 >= 4 && num17 <= 6)
							{
								string text7 = mth_1285(text6[num16] + 1, 4);
								stringBuilder2.Append(text7.PadRight(num17, '0'));
								num16++;
							}
							else
							{
								stringBuilder2.Append(mth_1294(text6[num16], 'È'));
								num16++;
							}
						}
						else
						{
							stringBuilder2.Append("0000");
							num7 = 2;
						}
					}
					else
					{
						stringBuilder2.Append(mth_1294(text6[num16], text6[num16 + 1]));
						num16 += 2;
					}
				}
				if (num7 == 2)
				{
					if (text6[num16] == 'È')
					{
						stringBuilder2.Append(mth_1292(text6[num16]));
						num16++;
						num7 = 1;
					}
					else if (mth_1295(text6[num16]))
					{
						stringBuilder2.Append("00100");
						num7 = 3;
					}
					else if (length2 - num16 >= 6 && mth_1293(text6.Substring(num16, 2)) && mth_1293(text6.Substring(num16 + 2, 2)) && mth_1293(text6.Substring(num16 + 4, 2)))
					{
						stringBuilder2.Append("000");
						num7 = 1;
					}
					else if (length2 - num16 >= 4 && mth_1297(text6.Substring(num16)))
					{
						stringBuilder2.Append("000");
						num7 = 1;
					}
					else
					{
						stringBuilder2.Append(mth_1292(text6[num16]));
						num16++;
					}
				}
				if (num7 != 3)
				{
					continue;
				}
				if (text6[num16] == 'È')
				{
					stringBuilder2.Append(mth_1296(text6[num16]));
					num16++;
					continue;
				}
				bool flag4 = true;
				int num18 = length2 - num16;
				num18 = ((num18 < 10) ? length2 : (num16 + 10));
				for (int i = num16; i < num18; i++)
				{
					if (mth_1295(text6[i]))
					{
						flag4 = false;
						break;
					}
				}
				if (flag4)
				{
					if (num16 + 4 <= length2 && mth_1293(text6.Substring(num16, 4)))
					{
						if (num16 <= 0 || text6[num16 - 1] != 'È')
						{
							stringBuilder2.Append("000");
						}
						num7 = 1;
					}
					else if (num16 + 5 <= length2)
					{
						stringBuilder2.Append("00100");
						num7 = 2;
					}
					else
					{
						stringBuilder2.Append(mth_1296(text6[num16]));
						num16++;
					}
				}
				else
				{
					stringBuilder2.Append(mth_1296(text6[num16]));
					num16++;
				}
			}
		}
		T182 t2 = mth_1283(p_1, num2, stringBuilder2.Length, num3, num4);
		if (p_1 == 3)
		{
			num2 = t2.fld_1325;
			num3 = t2.fld_1326;
			num4 = t2.fld_1327;
		}
		int num19 = t2.fld_1324 - stringBuilder2.Length;
		int num20 = 0;
		while (num20 < num19)
		{
			if (num7 == 1)
			{
				if (num19 <= 4)
				{
					stringBuilder2.Append("0".PadRight(num19, '0'));
					break;
				}
				stringBuilder2.Append("0000");
				num20 += 4;
				num7 = 2;
			}
			else
			{
				if (num19 - num20 < 5)
				{
					stringBuilder2.Append("00100", 0, num19 - num20);
					break;
				}
				stringBuilder2.Append("00100");
				num20 += 5;
			}
		}
		T183 result = default;
		if (p_1 == 3)
		{
			result.fld_1329 = num2;
			result.fld_1330 = num3;
			result.fld_1331 = num4;
		}
		result.fld_1328 = stringBuilder2.ToString();
		return result;
	}

	private static T182 mth_1283(short p_0, short p_1, int p_2, short p_3, short p_4)
	{
		T182 result = default;
		int fld_;
		if (4u != 0)
		{
			fld_ = -1;
		}
		switch (p_0)
		{
		case 1:
			switch (p_1)
			{
			case 2:
				if (p_2 > 167)
				{
					if (2u != 0)
					{
						fld_ = -1;
					}
				}
				if (p_2 <= 167)
				{
					if (7u != 0)
					{
						fld_ = 167;
					}
				}
				if (p_2 <= 138)
				{
					if (2u != 0)
					{
						fld_ = 138;
					}
				}
				if (p_2 <= 118)
				{
					if (7u != 0)
					{
						fld_ = 118;
					}
				}
				if (p_2 <= 108)
				{
					if (2u != 0)
					{
						fld_ = 108;
					}
				}
				if (p_2 <= 88)
				{
					if (3u != 0)
					{
						fld_ = 88;
					}
				}
				if (p_2 <= 78)
				{
					if (uint.MaxValue != 0)
					{
						fld_ = 78;
					}
				}
				if (p_2 <= 59)
				{
					if (2u != 0)
					{
						fld_ = 59;
					}
				}
				break;
			case 3:
				if (p_2 > 167)
				{
					if (5u != 0)
					{
						fld_ = -1;
					}
				}
				if (p_2 <= 167)
				{
					fld_ = 167;
				}
				if (p_2 <= 138)
				{
					fld_ = 138;
				}
				if (p_2 <= 118)
				{
					fld_ = 118;
				}
				if (p_2 <= 98)
				{
					fld_ = 98;
				}
				if (p_2 <= 78)
				{
					fld_ = 78;
				}
				break;
			default:
				if (p_2 > 197)
				{
					fld_ = -1;
				}
				if (p_2 <= 197)
				{
					fld_ = 197;
				}
				if (p_2 <= 167)
				{
					fld_ = 167;
				}
				if (p_2 <= 138)
				{
					fld_ = 138;
				}
				if (p_2 <= 108)
				{
					fld_ = 108;
				}
				if (p_2 <= 78)
				{
					fld_ = 78;
				}
				break;
			}
			break;
		case 2:
			switch (p_1)
			{
			case 2:
				if (p_2 > 336)
				{
					fld_ = -1;
				}
				if (p_2 <= 336)
				{
					fld_ = 336;
				}
				if (p_2 <= 296)
				{
					fld_ = 296;
				}
				if (p_2 <= 256)
				{
					fld_ = 256;
				}
				if (p_2 <= 208)
				{
					fld_ = 208;
				}
				if (p_2 <= 160)
				{
					fld_ = 160;
				}
				if (p_2 <= 104)
				{
					fld_ = 104;
				}
				if (p_2 <= 56)
				{
					fld_ = 56;
				}
				break;
			case 3:
				if (p_2 > 768)
				{
					fld_ = -1;
				}
				if (p_2 <= 768)
				{
					fld_ = 768;
				}
				if (p_2 <= 648)
				{
					fld_ = 648;
				}
				if (p_2 <= 536)
				{
					fld_ = 536;
				}
				if (p_2 <= 416)
				{
					fld_ = 416;
				}
				if (p_2 <= 304)
				{
					fld_ = 304;
				}
				if (p_2 <= 208)
				{
					fld_ = 208;
				}
				if (p_2 <= 152)
				{
					fld_ = 152;
				}
				if (p_2 <= 112)
				{
					fld_ = 112;
				}
				if (p_2 <= 72)
				{
					fld_ = 72;
				}
				if (p_2 <= 32)
				{
					fld_ = 32;
				}
				break;
			case 4:
				if (p_2 > 1184)
				{
					fld_ = -1;
				}
				if (p_2 <= 1184)
				{
					fld_ = 1184;
				}
				if (p_2 <= 1016)
				{
					fld_ = 1016;
				}
				if (p_2 <= 840)
				{
					fld_ = 840;
				}
				if (p_2 <= 672)
				{
					fld_ = 672;
				}
				if (p_2 <= 496)
				{
					fld_ = 496;
				}
				if (p_2 <= 352)
				{
					fld_ = 352;
				}
				if (p_2 <= 264)
				{
					fld_ = 264;
				}
				if (p_2 <= 208)
				{
					fld_ = 208;
				}
				if (p_2 <= 152)
				{
					fld_ = 152;
				}
				if (p_2 <= 96)
				{
					fld_ = 96;
				}
				if (p_2 <= 56)
				{
					fld_ = 56;
				}
				break;
			}
			break;
		case 3:
		{
			int[] array = new int[5] { 48, 176, 352, 927, 0 };
			int num = (p_2 + 7) / 8;
			int num2 = num / 6;
			int num3 = num / 6 * 5 + num % 6;
			num2 = 0;
			p_4 = 8;
			while (p_4 <= 64 && num3 + p_4 > array[num2])
			{
				num2++;
				p_4 *= 2;
			}
			if (p_4 > 64)
			{
				throw new ArgumentOutOfRangeException();
			}
			p_1++;
			do
			{
				p_1--;
				p_3 = (short)Math.Max(3, (3 + num3 + p_4 + p_1 - 1) / p_1);
				if (p_3 > 90)
				{
					throw new ArgumentOutOfRangeException();
				}
			}
			while (p_1 + 4 > p_3 * 4);
			if (p_3 == 3)
			{
				p_1 = (short)Math.Max(4, (3 + num3 + p_4 + 2) / 3);
			}
			num3 = p_1 * p_3 - 1 - 2 - p_4;
			num = num3 / 5 * 6 + num3 % 5;
			fld_ = num * 8;
			result.fld_1325 = p_1;
			result.fld_1326 = p_3;
			result.fld_1327 = p_4;
			break;
		}
		}
		result.fld_1324 = fld_;
		return result;
	}

	private static string mth_1284(int p_0)
	{
		_ = 1;
		if (5 == 0)
		{
		}
		return mth_1285(p_0, 0);
	}

	private static string mth_1285(int p_0, int p_1)
	{
		_ = 0;
		if (false)
		{
		}
		string text = Convert.ToString(p_0, 2);
		_ = 3;
		if (6 == 0)
		{
		}
		return text.PadLeft(p_1, '0');
	}

	private static int mth_1286(string p_0)
	{
		_ = 1;
		if (false)
		{
		}
		return Convert.ToInt32(p_0, 2);
	}

	private static byte mth_1287(string p_0)
	{
		_ = 5;
		if (5 == 0)
		{
		}
		return Convert.ToByte(p_0, 2);
	}

	private static bool mth_1288(char p_0)
	{
		char c = p_0;
		_ = 3;
		if (3 == 0)
		{
		}
		if (c >= 'A')
		{
			char c2 = p_0;
			_ = -1;
			if (5 == 0)
			{
			}
			return c2 <= 'Z';
		}
		return false;
	}

	private static bool mth_1289(char p_0)
	{
		char c = p_0;
		_ = 7;
		if (6 == 0)
		{
		}
		if (c >= '1')
		{
			char c2 = p_0;
			_ = 6;
			if (5 == 0)
			{
			}
			return c2 <= '9';
		}
		return false;
	}

	private static bool mth_1290(char p_0)
	{
		char c = p_0;
		_ = 1;
		if (6 == 0)
		{
		}
		if (c >= '0')
		{
			char c2 = p_0;
			_ = 8;
			if (8 == 0)
			{
			}
			return c2 <= '9';
		}
		return false;
	}

	private static bool mth_1291(char p_0)
	{
		char c = p_0;
		_ = 5;
		if (2 == 0)
		{
		}
		if (c != '*')
		{
			char c2 = p_0;
			_ = 1;
			if (false)
			{
			}
			if (c2 != ',')
			{
				char c3 = p_0;
				_ = 4;
				if (5 == 0)
				{
				}
				if (c3 != '-' && p_0 != '.')
				{
					return p_0 == '/';
				}
			}
		}
		return true;
	}

	private static string mth_1292(char p_0)
	{
		char p_1 = p_0;
		_ = 1;
		if (7 == 0)
		{
		}
		if (mth_1290(p_1))
		{
			char c = p_0;
			_ = 1;
			if (1 == 0)
			{
			}
			return mth_1285((byte)c - 43, 5);
		}
		char p_2 = p_0;
		_ = 4;
		if (5 == 0)
		{
		}
		if (mth_1288(p_2))
		{
			return mth_1285((byte)p_0 - 33, 6);
		}
		return p_0 switch
		{
			'È' => "01111",
			'*' => "111010",
			',' => "111011",
			'-' => "111100",
			'.' => "111101",
			'/' => "111110",
			_ => string.Empty,
		};
	}

	private static bool mth_1293(string p_0)
	{
		_ = 6;
		if (6 == 0)
		{
		}
		if (mth_1290(p_0[0]))
		{
			_ = 4;
			if (false)
			{
			}
			if (mth_1290(p_0[1]))
			{
				goto IL_0073;
			}
		}
		_ = 3;
		if (6 == 0)
		{
		}
		if (!mth_1290(p_0[0]) || p_0[1] != 'È')
		{
			if (p_0[0] == 'È')
			{
				return mth_1290(p_0[1]);
			}
			return false;
		}
		goto IL_0073;
		IL_0073:
		return true;
	}

	private static string mth_1294(char p_0, char p_1)
	{
		int num = ((p_0 == 'È') ? 10 : (p_0 - 48));
		int num2;
		if (true)
		{
			num2 = num;
		}
		int num3 = ((p_1 == 'È') ? 10 : (p_1 - 48));
		int num4;
		if (4u != 0)
		{
			num4 = num3;
		}
		return mth_1285(11 * num2 + num4 + 8, 7);
	}

	private static bool mth_1295(char p_0)
	{
		char c = p_0;
		_ = 3;
		if (1 == 0)
		{
		}
		if (c >= 'a')
		{
			char c2 = p_0;
			_ = 8;
			if (7 == 0)
			{
			}
			if (c2 <= 'z')
			{
				goto IL_007f;
			}
		}
		char c3 = p_0;
		_ = 3;
		if (7 == 0)
		{
		}
		if (c3 != '!' && p_0 != '"' && p_0 != '%' && p_0 != '&' && p_0 != '\'' && p_0 != '(' && p_0 != ')' && p_0 != '+' && p_0 != ':' && p_0 != ';' && p_0 != '<' && p_0 != '=' && p_0 != '>' && p_0 != '?' && p_0 != '_')
		{
			return p_0 == ' ';
		}
		goto IL_007f;
		IL_007f:
		return true;
	}

	private static string mth_1296(char p_0)
	{
		char p_1 = p_0;
		_ = 4;
		if (2 == 0)
		{
		}
		if (mth_1290(p_1))
		{
			char c = p_0;
			_ = 7;
			if (3 == 0)
			{
			}
			return mth_1285((byte)c - 43, 5);
		}
		char p_2 = p_0;
		_ = 5;
		if (4 == 0)
		{
		}
		if (mth_1288(p_2))
		{
			char c2 = p_0;
			_ = -1;
			if (6 == 0)
			{
			}
			return mth_1285((byte)c2 - 1, 7);
		}
		char c3 = p_0;
		_ = 4;
		if (1 == 0)
		{
		}
		if (c3 == 'È')
		{
			return "01111";
		}
		if (p_0 >= 'a' && p_0 <= 'z')
		{
			return mth_1285((byte)p_0 - 7, 7);
		}
		return p_0 switch
		{
			'!' => mth_1285(232, 8),
			'"' => mth_1285(233, 8),
			'%' => mth_1285(234, 8),
			'&' => mth_1285(235, 8),
			'\'' => mth_1285(236, 8),
			'(' => mth_1285(237, 8),
			')' => mth_1285(238, 8),
			'*' => mth_1285(239, 8),
			'+' => mth_1285(240, 8),
			',' => mth_1285(241, 8),
			'-' => mth_1285(242, 8),
			'.' => mth_1285(243, 8),
			'/' => mth_1285(244, 8),
			':' => mth_1285(245, 8),
			';' => mth_1285(246, 8),
			'<' => mth_1285(247, 8),
			'=' => mth_1285(248, 8),
			'>' => mth_1285(249, 8),
			'?' => mth_1285(250, 8),
			'_' => mth_1285(251, 8),
			' ' => mth_1285(252, 8),
			_ => string.Empty,
		};
	}

	private static bool mth_1297(string p_0)
	{
		bool result;
		if (3u != 0)
		{
			result = true;
		}
		if (p_0.Length % 2 != 0)
		{
			return false;
		}
		int i;
		if (2u != 0)
		{
			i = 0;
		}
		for (; i < p_0.Length; i += 2)
		{
			if (!mth_1293(p_0.Substring(i, 2)))
			{
				if (uint.MaxValue != 0)
				{
					result = false;
				}
				break;
			}
		}
		return result;
	}
}
