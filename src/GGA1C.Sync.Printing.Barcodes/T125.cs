using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T125 : T154
{
	protected static int[][] fld_945;

	protected static int[][] fld_946;

	protected static int[] fld_947;

	protected static int[] fld_948;

	private static int[][] fld_949;

	private T217 fld_950;

	public T125()
	{
		_ = 4;
		if (6 == 0)
		{
		}
	}

	static T125()
	{
		int[][] array = new int[17][];
		int[] array2 = new int[7];
		if (4u != 0)
		{
			__RvaInit.Load(array2, "4C0000009D030000190200005502000010030000B3020000B5010000");
		}
		array[0] = array2;
		int[] array3 = new int[8];
		if (6u != 0)
		{
			__RvaInit.Load(array3, "ED00000034010000B40100001C010000860200008D020000AC0100007B010000");
		}
		array[1] = array3;
		int[] array4 = new int[9];
		if (6u != 0)
		{
			__RvaInit.Load(array4, "370200000F0200006E02000001010000210100006A010000F5010000B9010000CD000000");
		}
		array[2] = array4;
		int[] array5 = new int[10];
		if (5u != 0)
		{
			__RvaInit.Load(array5, "79010000C901000040000000F40000003A0300004903000032030000B30200000A01000064020000");
		}
		array[3] = array5;
		int[] array6 = new int[11];
		if (3u != 0)
		{
			__RvaInit.Load(array6, "CE0100002D00000035020000C402000039030000D50000000F00000044000000470100005A02000088030000");
		}
		array[4] = array6;
		int[] array7 = new int[12];
		if (3u != 0)
		{
			__RvaInit.Load(array7, "5502000060030000F5020000C900000086020000AC0200005B0100007F00000084010000070000004500000053030000");
		}
		array[5] = array7;
		int[] array8 = new int[13];
		if (8u != 0)
		{
			__RvaInit.Load(array8, "FC020000C902000056010000800100005E020000470200004201000050020000A6020000CC000000B80000008A010000B4020000");
		}
		array[6] = array8;
		int[] array9 = new int[14];
		if (true)
		{
			__RvaInit.Load(array9, "9D020000A50200009A000000BB000000F10000001E0100001201000062010000DE01000093030000B30200004103000069000000D7000000");
		}
		array[7] = array9;
		int[] array10 = new int[15];
		if (6u != 0)
		{
			__RvaInit.Load(array10, "CC0100003D030000DC0100006D0000008803000098020000E600000005000000500000004A000000260200003F020000930000006403000082020000");
		}
		array[8] = array10;
		int[] array11 = new int[16];
		if (8u != 0)
		{
			__RvaInit.Load(array11, "1201000032020000E8000000F3020000570200000C02000021030000840000002701000074000000BA010000AC010000270100002A000000B000000041000000");
		}
		array[9] = array11;
		array[10] = new int[18]
		{
			279, 577, 315, 624, 37, 855, 275, 739, 120, 297,
			312, 202, 560, 321, 233, 756, 760, 573
		};
		array[11] = new int[21]
		{
			108, 519, 781, 534, 129, 425, 681, 553, 422, 716,
			763, 693, 624, 610, 310, 691, 347, 165, 193, 259,
			568
		};
		array[12] = new int[26]
		{
			443, 284, 887, 544, 788, 93, 477, 760, 331, 608,
			269, 121, 159, 830, 446, 893, 699, 245, 441, 454,
			325, 858, 131, 847, 764, 169
		};
		array[13] = new int[32]
		{
			361, 575, 922, 525, 176, 586, 640, 321, 536, 742,
			677, 742, 687, 284, 193, 517, 273, 494, 263, 147,
			593, 800, 571, 320, 803, 133, 231, 390, 685, 330,
			63, 410
		};
		array[14] = new int[38]
		{
			234, 228, 438, 848, 133, 703, 529, 721, 788, 322,
			280, 159, 738, 586, 388, 684, 445, 680, 245, 595,
			614, 233, 812, 32, 284, 658, 745, 229, 95, 689,
			920, 771, 554, 289, 231, 125, 117, 518
		};
		array[15] = new int[44]
		{
			476, 36, 659, 848, 678, 64, 764, 840, 157, 915,
			470, 876, 109, 25, 632, 405, 417, 436, 714, 60,
			376, 97, 413, 706, 446, 21, 3, 773, 569, 267,
			272, 213, 31, 560, 231, 758, 103, 271, 572, 436,
			339, 730, 82, 285
		};
		array[16] = new int[50]
		{
			923, 797, 576, 875, 156, 706, 63, 81, 257, 874,
			411, 416, 778, 50, 205, 303, 188, 535, 909, 155,
			637, 230, 534, 96, 575, 102, 264, 233, 919, 593,
			865, 26, 579, 623, 766, 146, 10, 739, 246, 127,
			71, 244, 211, 477, 920, 876, 427, 820, 718, 435
		};
		fld_945 = array;
		fld_946 = new int[34][]
		{
			new int[6] { 1, 11, 11, 7, 4, 0 },
			new int[6] { 1, 14, 14, 7, 7, 0 },
			new int[6] { 1, 17, 17, 7, 10, 0 },
			new int[6] { 1, 20, 20, 8, 12, 1 },
			new int[6] { 1, 24, 24, 8, 16, 1 },
			new int[6] { 1, 28, 28, 8, 20, 1 },
			new int[6] { 2, 8, 16, 8, 8, 1 },
			new int[6] { 2, 11, 22, 9, 13, 2 },
			new int[6] { 2, 14, 28, 9, 19, 2 },
			new int[6] { 2, 17, 34, 10, 24, 3 },
			new int[6] { 2, 20, 40, 11, 29, 4 },
			new int[6] { 2, 23, 46, 13, 33, 6 },
			new int[6] { 2, 26, 52, 15, 37, 8 },
			new int[6] { 3, 6, 18, 12, 6, 5 },
			new int[6] { 3, 8, 24, 14, 10, 7 },
			new int[6] { 3, 10, 30, 16, 14, 9 },
			new int[6] { 3, 12, 36, 18, 18, 10 },
			new int[6] { 3, 15, 45, 21, 24, 11 },
			new int[6] { 3, 20, 60, 26, 34, 12 },
			new int[6] { 3, 26, 78, 32, 46, 13 },
			new int[6] { 3, 32, 96, 38, 58, 14 },
			new int[6] { 3, 38, 114, 44, 70, 15 },
			new int[6] { 3, 44, 132, 50, 82, 16 },
			new int[6] { 4, 4, 16, 8, 8, 1 },
			new int[6] { 4, 6, 24, 12, 12, 5 },
			new int[6] { 4, 8, 32, 14, 18, 7 },
			new int[6] { 4, 10, 40, 16, 24, 9 },
			new int[6] { 4, 12, 48, 18, 30, 10 },
			new int[6] { 4, 15, 60, 21, 39, 11 },
			new int[6] { 4, 20, 80, 26, 54, 12 },
			new int[6] { 4, 26, 104, 32, 72, 13 },
			new int[6] { 4, 32, 128, 38, 90, 14 },
			new int[6] { 4, 38, 152, 44, 108, 15 },
			new int[6] { 4, 44, 176, 50, 126, 16 }
		};
		fld_947 = new int[53]
		{
			0, 221311, 311311, 312211, 222211, 213211, 214111, 223111, 313111, 322111,
			412111, 421111, 331111, 241111, 232111, 231211, 321211, 411211, 411121, 411112,
			321112, 312112, 311212, 311221, 311131, 311122, 311113, 221113, 221122, 221131,
			221221, 222121, 312121, 321121, 231121, 231112, 222112, 213112, 212212, 212221,
			212131, 212122, 212113, 211213, 211123, 211132, 211141, 211231, 211222, 211312,
			211321, 211411, 212311
		};
		fld_948 = new int[53]
		{
			0, 112231, 121231, 122131, 131131, 131221, 132121, 141121, 141211, 142111,
			133111, 132211, 131311, 122311, 123211, 124111, 115111, 114211, 114121, 123121,
			123112, 122212, 122221, 121321, 121411, 112411, 113311, 113221, 113212, 113122,
			122122, 131122, 131113, 122113, 113113, 112213, 112222, 112312, 112321, 111421,
			111331, 111322, 111232, 111223, 111133, 111124, 111214, 112114, 121114, 121123,
			121132, 112132, 112141
		};
		fld_949 = new int[3][]
		{
			new int[34]
			{
				1, 8, 36, 19, 9, 25, 1, 1, 8, 36,
				19, 9, 27, 1, 7, 15, 25, 37, 1, 1,
				21, 15, 1, 47, 1, 7, 15, 25, 37, 1,
				1, 21, 15, 1
			},
			new int[34]
			{
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 1, 7, 15, 25, 37, 17, 9,
				29, 31, 25, 19, 1, 7, 15, 25, 37, 17,
				9, 29, 31, 25
			},
			new int[34]
			{
				9, 8, 36, 19, 17, 33, 1, 9, 8, 36,
				19, 17, 35, 1, 7, 15, 25, 37, 33, 17,
				37, 47, 49, 43, 1, 7, 15, 25, 37, 33,
				17, 37, 47, 49
			}
		};
	}

	public T217 mth_522()
	{
		_ = 0;
		if (4 == 0)
		{
		}
		return fld_950;
	}

	public void mth_523(T217 p_0)
	{
		if (true)
		{
			fld_950 = p_0;
		}
	}

	private T217 mth_524(int p_0)
	{
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		while (num < 34)
		{
			if (fld_946[num][4] >= p_0)
			{
				return (T217)(num + 1);
			}
			int num2 = num + 1;
			if (3u != 0)
			{
				num = num2;
			}
		}
		return T217.fld_1942;
	}

	protected override bool mth_1044()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			ArrayList arrayList = new ArrayList();
			if (4u != 0)
			{
				fld_1232 = arrayList;
			}
			T218 t = fld_1227;
			T218 t2;
			if (5u != 0)
			{
				t2 = t;
			}
			switch (t2)
			{
			case T218.fld_1990:
				fld_1232.Add(900);
				fld_1232.AddRange(mth_1054(mth_1189(), 1));
				break;
			case T218.fld_1991:
				fld_1232.Add(902);
				fld_1232.AddRange(mth_1071(mth_1189(), p_1: false));
				break;
			case T218.fld_1989:
				fld_1232.AddRange(mth_1069(mth_1189()));
				break;
			default:
			{
				fld_1232.AddRange(mth_1074(mth_1189(), 2));
				ArrayList arrayList2 = new ArrayList();
				ArrayList arrayList3;
				if (8u != 0)
				{
					arrayList3 = arrayList2;
				}
				T218 t3;
				if (8u != 0)
				{
					t3 = T218.fld_1988;
				}
				arrayList3.AddRange(fld_1232);
				IEnumerator enumerator = Enum.GetValues(typeof(T218)).GetEnumerator();
				IEnumerator enumerator2;
				if (4u != 0)
				{
					enumerator2 = enumerator;
				}
				try
				{
					while (enumerator2.MoveNext())
					{
						T218 t4 = (T218)enumerator2.Current;
						T218 t5;
						if (8u != 0)
						{
							t5 = t4;
						}
						fld_1232.Clear();
						switch (t5)
						{
						case T218.fld_1990:
							if (!Regex.IsMatch(mth_1189(), T154.fld_1233))
							{
								continue;
							}
							fld_1232.Add(900);
							fld_1232.AddRange(mth_1054(mth_1189(), 1));
							break;
						case T218.fld_1991:
							if (!Regex.IsMatch(mth_1189(), T154.fld_1234))
							{
								continue;
							}
							fld_1232.Add(902);
							fld_1232.AddRange(mth_1071(mth_1189(), p_1: false));
							break;
						case T218.fld_1989:
							fld_1232.AddRange(mth_1069(mth_1189()));
							break;
						case T218.fld_1988:
							continue;
						}
						if (fld_1232.Count < arrayList3.Count)
						{
							arrayList3.Clear();
							arrayList3.AddRange(fld_1232);
							if (true)
							{
								t3 = t5;
							}
						}
					}
				}
				finally
				{
					IDisposable obj = enumerator2 as IDisposable;
					IDisposable disposable;
					if (4u != 0)
					{
						disposable = obj;
					}
					disposable?.Dispose();
				}
				fld_1232.Clear();
				fld_1232.AddRange(arrayList3);
				T218 t6 = t3;
				if (5u != 0)
				{
					fld_1227 = t6;
				}
				break;
			}
			}
			if (fld_1232.Count > 126)
			{
				throw new BarcodeException(15000);
			}
			int count = fld_1232.Count;
			int num;
			if (2u != 0)
			{
				num = count;
			}
			T217 t7 = mth_524(num);
			if (t7 == T217.fld_1942)
			{
				throw new BarcodeException(15000);
			}
			if (fld_950 == T217.fld_1942)
			{
				fld_950 = t7;
			}
			else if (fld_950 < t7)
			{
				throw new BarcodeException(15000);
			}
			mth_1225().Add("MicroPdf417Version", fld_950);
			if (fld_1237 > 0)
			{
				int num2 = 0;
				num2 = 3 + fld_1238.Length / 3;
				if (fld_1237 == fld_1236 + 1)
				{
					num2++;
				}
				num += num2;
			}
			int num3 = (int)(fld_950 - 1);
			fld_1226 = fld_946[num3][0];
			fld_1225 = fld_946[num3][1];
			mth_1225().Add("Pdf417Columns", fld_1226);
			mth_1225().Add("Pdf417Rows", fld_1225);
			int num4 = fld_946[num3][4] - num;
			if (num4 > 0)
			{
				for (int i = 0; i < num4; i++)
				{
					fld_1232.Add(900);
				}
			}
			if (fld_1237 > 0)
			{
				fld_1232.Add(928);
				fld_1232.AddRange(mth_1081());
				fld_1232.AddRange(mth_1080());
				if (fld_1237 == fld_1236 + 1)
				{
					fld_1232.Add(922);
				}
			}
			int p_ = fld_946[num3][3];
			int[] p_2 = (int[])fld_1232.ToArray(typeof(int));
			fld_1232.AddRange(mth_1079(p_2, fld_945, p_, fld_946[num3][5]));
			return true;
		}
		return false;
	}

	protected override void mth_1043()
	{
		if (uint.MaxValue != 0)
		{
			fld_1229 = 0.0;
		}
		double p_ = mth_1193() * mth_1195();
		if (3u != 0)
		{
			mth_1192(p_);
		}
		if (!mth_1044())
		{
			throw new BarcodeException(16000);
		}
		T217 num = fld_950 - 1;
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = (int)num;
		}
		int num3 = fld_949[0][num2];
		int num4;
		if (5u != 0)
		{
			num4 = num3;
		}
		int num5 = fld_949[1][num2];
		int num6;
		if (true)
		{
			num6 = num5;
		}
		int num7 = fld_949[2][num2];
		int num8;
		if (6u != 0)
		{
			num8 = num7;
		}
		int num9 = mth_527(num4);
		int num10 = 0;
		int num11 = 0;
		for (int i = 1; i <= fld_1225; i++)
		{
			mth_1214(0.0);
			num11 = fld_947[num4];
			mth_1230(num11.ToString(), "bwbwbw", mth_1191(), fld_1229);
			for (int j = 0; j < fld_1226; j++)
			{
				mth_1230(T154.fld_1224[num9][(int)fld_1232[num10]].ToString(), "bwbwbwbw", mth_1191(), fld_1229);
				num10++;
				if ((fld_1226 == 3 && j == 0) || (fld_1226 == 4 && j == 1))
				{
					mth_1230(fld_948[num6].ToString(), "bwbwbw", mth_1191(), fld_1229);
				}
			}
			num11 = fld_947[num8];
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

	private int mth_527(int p_0)
	{
		_ = 7;
		if (2 == 0)
		{
		}
		return (p_0 - 1) % 3;
	}
}
