using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T97 : T136
{
	private int[] fld_812;

	private int[] fld_813;

	private int[] fld_814;

	private int[] fld_815;

	private int[] fld_816;

	private static readonly int[][] fld_817;

	private MicroQRCodeVersion fld_818;

	private double fld_819;

	public T97()
	{
		int[] array = new int[121];
		if (4u != 0)
		{
			__RvaInit.Load(array, "0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000130000001200000000000000000000000000000000000000000000000000000000000000000000000000000011000000100000000000000000000000000000000000000000000000000000000000000000000000000000000F0000000E0000000000000000000000000000000000000000000000000000000000000000000000000000000D0000000C0000000000000000000000000000000000000000000000000000000000000000000000000000000B0000000A0000000000000000000000000000000000000000000000000000000000000000000000000000000900000008000000000000000000000000000000000000000000000000000000000000000000000000000000070000000600000000000000000000000000000000000000000000000000000000000000000000000000000005000000040000000000000023000000220000001D0000001C0000001B0000001A000000150000001400000003000000020000000000000021000000200000001F0000001E000000190000001800000017000000160000000100000000000000");
		}
		if (8u != 0)
		{
			fld_812 = array;
		}
		int[] array2 = new int[169];
		if (5u != 0)
		{
			__RvaInit.Load(array2, "00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000190000001800000017000000160000000000000000000000000000000000000000000000000000000000000000000000000000001B0000001A00000015000000140000000000000000000000000000000000000000000000000000000000000000000000000000001D0000001C00000013000000120000000000000000000000000000000000000000000000000000000000000000000000000000001F0000001E000000110000001000000000000000000000000000000000000000000000000000000000000000000000000000000021000000200000000F0000000E00000000000000000000000000000000000000000000000000000000000000000000000000000023000000220000000D0000000C00000000000000000000000000000000000000000000000000000000000000000000000000000025000000240000000B0000000A0000000000000000000000000000000000000000000000000000000000000000000000000000002700000026000000090000000800000000000000490000004800000047000000460000003900000038000000370000003600000029000000280000000700000006000000000000004B0000004A00000045000000440000003B0000003A00000035000000340000002B0000002A0000000500000004000000000000004D0000004C00000043000000420000003D0000003C00000033000000320000002D0000002C0000000300000002000000000000004F0000004E00000041000000400000003F0000003E00000031000000300000002F0000002E0000000100000000000000");
		}
		fld_813 = array2;
		fld_814 = new int[225]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 83, 82, 29, 28, 27, 26,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 81,
			80, 31, 30, 25, 24, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 79, 78, 33, 32, 23, 22,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 77,
			76, 35, 34, 21, 20, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 75, 74, 37, 36, 19, 18,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 73,
			72, 39, 38, 17, 16, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 71, 70, 41, 40, 15, 14,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 69,
			68, 43, 42, 13, 12, 0, 131, 130, 109, 108,
			107, 106, 85, 84, 67, 66, 45, 44, 11, 10,
			0, 129, 128, 111, 110, 105, 104, 87, 86, 65,
			64, 47, 46, 9, 8, 0, 127, 126, 113, 112,
			103, 102, 89, 88, 63, 62, 49, 48, 7, 6,
			0, 125, 124, 115, 114, 101, 100, 91, 90, 61,
			60, 51, 50, 5, 4, 0, 123, 122, 117, 116,
			99, 98, 93, 92, 59, 58, 53, 52, 3, 2,
			0, 121, 120, 119, 118, 97, 96, 95, 94, 57,
			56, 55, 54, 1, 0
		};
		fld_815 = new int[289]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 97, 96, 95, 94,
			33, 32, 31, 30, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 99, 98, 93, 92, 35, 34, 29,
			28, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			101, 100, 91, 90, 37, 36, 27, 26, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 103, 102, 89,
			88, 39, 38, 25, 24, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 105, 104, 87, 86, 41, 40,
			23, 22, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 107, 106, 85, 84, 43, 42, 21, 20, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 109, 108,
			83, 82, 45, 44, 19, 18, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 111, 110, 81, 80, 47,
			46, 17, 16, 0, 177, 176, 175, 174, 145, 144,
			143, 142, 113, 112, 79, 78, 49, 48, 15, 14,
			0, 179, 178, 173, 172, 147, 146, 141, 140, 115,
			114, 77, 76, 51, 50, 13, 12, 0, 181, 180,
			171, 170, 149, 148, 139, 138, 117, 116, 75, 74,
			53, 52, 11, 10, 0, 183, 182, 169, 168, 151,
			150, 137, 136, 119, 118, 73, 72, 55, 54, 9,
			8, 0, 185, 184, 167, 166, 153, 152, 135, 134,
			121, 120, 71, 70, 57, 56, 7, 6, 0, 187,
			186, 165, 164, 155, 154, 133, 132, 123, 122, 69,
			68, 59, 58, 5, 4, 0, 189, 188, 163, 162,
			157, 156, 131, 130, 125, 124, 67, 66, 61, 60,
			3, 2, 0, 191, 190, 161, 160, 159, 158, 129,
			128, 127, 126, 65, 64, 63, 62, 1, 0
		};
		fld_816 = new int[32]
		{
			17477, 16754, 20011, 19228, 21934, 20633, 24512, 23287, 26515, 25252,
			28157, 26826, 30328, 29519, 31766, 31009, 1758, 1001, 3248, 2439,
			5941, 4610, 7515, 6252, 9480, 8255, 12134, 10833, 13539, 12756,
			16013, 15290
		};
	}

	static T97()
	{
		int[][] array = new int[16][]
		{
			new int[3] { 1, 0, 0 },
			new int[3] { 1, 0, 0 },
			new int[3] { 1, 0, 0 },
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		int[] array2 = new int[3];
		if (4u != 0)
		{
			__RvaInit.Load(array2, "010000000300000002000000");
		}
		array[3] = array2;
		int[] array3 = new int[3];
		if (2u != 0)
		{
			__RvaInit.Load(array3, "010000000500000005000000");
		}
		array[4] = array3;
		int[] array4 = new int[3];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array4, "010000000400000006000000");
		}
		array[5] = array4;
		array[6] = new int[3] { 1, 0, 0 };
		array[7] = new int[3] { 1, 0, 0 };
		int[] array5 = new int[3];
		if (3u != 0)
		{
			__RvaInit.Load(array5, "010000000B00000006000000");
		}
		array[8] = array5;
		array[9] = new int[3] { 1, 9, 8 };
		array[10] = new int[3] { 1, 0, 0 };
		array[11] = new int[3] { 1, 0, 0 };
		array[12] = new int[3] { 1, 16, 8 };
		array[13] = new int[3] { 1, 14, 10 };
		array[14] = new int[3] { 1, 10, 14 };
		array[15] = new int[3] { 1, 0, 0 };
		fld_817 = array;
	}

	public MicroQRCodeVersion mth_282()
	{
		_ = 3;
		if (-1 == 0)
		{
		}
		return fld_818;
	}

	public void mth_283(MicroQRCodeVersion p_0)
	{
		if (2u != 0)
		{
			fld_818 = p_0;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (3u != 0)
		{
			base.mth_1226();
		}
		mth_285();
	}

	protected virtual void mth_285()
	{
		if (7u != 0)
		{
			mth_286();
		}
		if (8u != 0)
		{
			fld_819 = 0.0;
		}
		double num = default;
		if (0 == 0)
		{
			num = 0.0;
		}
		double num2 = fld_819;
		double num3;
		if (2u != 0)
		{
			num3 = num2;
		}
		if (0 == 0)
		{
			int num4 = 0;
		}
		if (mth_1221() == 0.0)
		{
			int i;
			if (true)
			{
				i = 0;
			}
			for (; i < fld_1009; i++)
			{
				int num5;
				if (8u != 0)
				{
					num5 = 0;
				}
				while (num5 < fld_1008)
				{
					int num6 = fld_1010[i * fld_1008 + num5];
					int num4;
					if (uint.MaxValue != 0)
					{
						num4 = num6;
					}
					if (mth_617(num4))
					{
						double p_ = num + fld_1017 * (double)num5;
						double p_2 = num3 + fld_1017 * (double)i;
						double p_3 = fld_1017;
						if (3u != 0)
						{
							mth_1232(p_, p_2, p_3);
						}
					}
					int num7 = num5 + 1;
					if (2u != 0)
					{
						num5 = num7;
					}
				}
				fld_819 += fld_1017;
			}
			return;
		}
		num3 += mth_1221();
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		for (int j = 0; j < fld_1009; j++)
		{
			for (int k = 0; k < fld_1008; k++)
			{
				int num4 = fld_1010[j * fld_1008 + k];
				if (mth_617(num4))
				{
					num8 = ((j > 0) ? fld_1010[(j - 1) * fld_1008 + k] : 0);
					num9 = ((k < fld_1008 - 1) ? fld_1010[j * fld_1008 + k + 1] : 0);
					num10 = ((j > 0 && k < fld_1008 - 1) ? fld_1010[(j - 1) * fld_1008 + k + 1] : 0);
					if (!mth_617(num8) && !mth_617(num9))
					{
						fld_1299.mth_485().Add(new T152(num + fld_1017 * (double)k, num3 + fld_1017 * (double)j - mth_1221(), fld_1017 + mth_1221(), fld_1017 + mth_1221()));
					}
					else if (!mth_617(num8) && mth_617(num9))
					{
						fld_1299.mth_485().Add(new T152(num + fld_1017 * (double)k, num3 + fld_1017 * (double)j - mth_1221(), fld_1017, fld_1017 + mth_1221()));
					}
					else if (mth_617(num8) && !mth_617(num9))
					{
						fld_1299.mth_485().Add(new T152(num + fld_1017 * (double)k, num3 + fld_1017 * (double)j, fld_1017 + mth_1221(), fld_1017));
					}
					else if (!mth_617(num10))
					{
						fld_1299.mth_485().Add(new T152(num + fld_1017 * (double)k, num3 + fld_1017 * (double)j, fld_1017 + mth_1221(), fld_1017));
						fld_1299.mth_485().Add(new T152(num + fld_1017 * (double)k + fld_1017 + mth_1221(), num3 + fld_1017 * (double)j - mth_1221(), Math.Abs(mth_1221()), fld_1017 + mth_1221()));
					}
					else
					{
						fld_1299.mth_485().Add(new T152(num + fld_1017 * (double)k, num3 + fld_1017 * (double)j, fld_1017, fld_1017));
					}
				}
			}
			fld_819 += fld_1017;
		}
	}

	private void mth_286()
	{
		if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2012)
		{
			throw new ArgumentOutOfRangeException("QRCodeErrorCorrectionLevel", "Error Correction Level 'H' is not supported by Micro QR Code.");
		}
		if (uint.MaxValue != 0)
		{
			fld_1013 = true;
		}
		MicroQRCodeVersion microQRCodeVersion = fld_818;
		if (4u != 0)
		{
			fld_1005 = (int)microQRCodeVersion;
		}
		string p_ = mth_1189();
		if (8u != 0)
		{
			mth_598(p_);
		}
		if (fld_1011 == null)
		{
			throw new BarcodeException(16000);
		}
		List<int> list = new List<int>();
		List<int> list2 = default;
		if (0 == 0)
		{
			list2 = list;
		}
		List<int> list3 = new List<int>();
		List<int> list4;
		if (8u != 0)
		{
			list4 = list3;
		}
		int num;
		if (true)
		{
			num = 0;
		}
		int num2;
		if (3u != 0)
		{
			num2 = 0;
		}
		int num3;
		if (true)
		{
			num3 = 0;
		}
		int num4;
		if (4u != 0)
		{
			num4 = 0;
		}
		int num5;
		if (5u != 0)
		{
			num5 = 0;
		}
		int num6 = 0;
		int num7 = fld_1012;
		int num8 = fld_1011.Length;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		if (fld_1018 == QRCodeEncoding.fld_2003)
		{
			fld_1003 = mth_287(num7);
		}
		else
		{
			bool flag = false;
			if (fld_1018 == QRCodeEncoding.fld_2004)
			{
				if (!mth_604(fld_1011[num7]))
				{
					fld_1003 = mth_287(num7);
					flag = true;
				}
			}
			else if (fld_1018 == QRCodeEncoding.fld_2005)
			{
				if (!mth_606(fld_1011[num7]))
				{
					fld_1003 = mth_287(num7);
					flag = true;
				}
			}
			else if (fld_1018 == QRCodeEncoding.fld_2007)
			{
				if (mth_602(fld_1011[num7]))
				{
					fld_1003 = mth_287(num7);
					flag = true;
				}
			}
			else if (fld_1018 == QRCodeEncoding.fld_2006 && !mth_602(fld_1011[num7]))
			{
				fld_1003 = mth_287(num7);
				flag = true;
			}
			if (flag)
			{
				if (fld_1003 == 1)
				{
					fld_1018 = QRCodeEncoding.fld_2005;
				}
				else if (fld_1003 == 3)
				{
					fld_1018 = QRCodeEncoding.fld_2007;
				}
				else if (fld_1003 == 4)
				{
					fld_1018 = QRCodeEncoding.fld_2006;
				}
				else if (fld_1003 == 2)
				{
					fld_1018 = QRCodeEncoding.fld_2004;
				}
			}
		}
		if (fld_1018 == QRCodeEncoding.fld_2005 || fld_1003 == 1)
		{
			fld_1003 = 1;
		}
		else if (fld_1018 == QRCodeEncoding.fld_2007 || fld_1003 == 3)
		{
			fld_1003 = 3;
		}
		else if (fld_1018 == QRCodeEncoding.fld_2006 || fld_1003 == 4)
		{
			fld_1003 = 4;
		}
		else if (fld_1018 == QRCodeEncoding.fld_2004 || fld_1003 == 2)
		{
			fld_1003 = 2;
		}
		list2.Add(-10 * fld_1003);
		list4.Add(-1);
		list2.Add(-fld_1003);
		list4.Add(-1);
		num2 = list4.Count - 1;
		while (num7 < num8)
		{
			if (fld_1003 == 2)
			{
				if (mth_604(fld_1011[num7]))
				{
					if (num7 + 1 < num8 && mth_604(fld_1011[num7 + 1]))
					{
						if (num7 + 2 < num8 && mth_604(fld_1011[num7 + 2]))
						{
							list2.Add(10);
							list4.Add((fld_1011[num7] - 48) * 100 + (fld_1011[num7 + 1] - 48) * 10 + (fld_1011[num7 + 2] - 48));
							num += 3;
							num7 += 3;
							num3 += 3;
						}
						else
						{
							list2.Add(7);
							list4.Add((fld_1011[num7] - 48) * 10 + (fld_1011[num7 + 1] - 48));
							num += 2;
							num7 += 2;
							num3 += 2;
						}
					}
					else
					{
						list2.Add(4);
						list4.Add(fld_1011[num7] - 48);
						num++;
						num7++;
						num3++;
					}
				}
				else
				{
					list2[num2] = -2;
					list4[num2] = num;
					num = 0;
					fld_1003 = mth_287(num7);
					list2.Add(-10 * fld_1003);
					list4.Add(-1);
					list2.Add(-fld_1003);
					list4.Add(-1);
					num2 = list4.Count - 1;
				}
			}
			if (fld_1003 == 1)
			{
				if (fld_1018 == QRCodeEncoding.fld_2005)
				{
					if (!mth_606(fld_1011[num7]))
					{
						fld_1003 = mth_287(num7);
					}
				}
				else
				{
					fld_1003 = mth_287(num7);
				}
				if (fld_1003 == 1)
				{
					if (num7 + 1 < num8 && mth_606(fld_1011[num7 + 1]))
					{
						list2.Add(11);
						list4.Add(mth_608(fld_1011[num7]) * 45 + mth_608(fld_1011[num7 + 1]));
						num += 2;
						num7 += 2;
						num4 += 2;
					}
					else
					{
						list2.Add(6);
						list4.Add(mth_608(fld_1011[num7]));
						num++;
						num7++;
						num4++;
					}
				}
				else
				{
					list2[num2] = -1;
					list4[num2] = num;
					num = 0;
					fld_1003 = mth_287(num7);
					list2.Add(-10 * fld_1003);
					list4.Add(-1);
					list2.Add(-fld_1003);
					list4.Add(-1);
					num2 = list4.Count - 1;
				}
			}
			if (fld_1003 == 3)
			{
				if (fld_1018 == QRCodeEncoding.fld_2007)
				{
					if (mth_602(fld_1011[num7]))
					{
						fld_1003 = mth_287(num7);
					}
				}
				else
				{
					fld_1003 = mth_287(num7);
				}
				if (fld_1003 == 3)
				{
					list2.Add(8);
					list4.Add((fld_1011[num7] == 1001) ? 29 : fld_1011[num7]);
					num++;
					num7++;
					num5++;
				}
				else
				{
					list2[num2] = -3;
					list4[num2] = num;
					num = 0;
					fld_1003 = mth_287(num7);
					list2.Add(-10 * fld_1003);
					list4.Add(-1);
					list2.Add(-fld_1003);
					list4.Add(-1);
					num2 = list4.Count - 1;
				}
			}
			if (fld_1003 != 4)
			{
				continue;
			}
			if (fld_1018 == QRCodeEncoding.fld_2006)
			{
				if (!mth_602(fld_1011[num7]))
				{
					fld_1003 = mth_287(num7);
				}
			}
			else
			{
				fld_1003 = mth_287(num7);
			}
			if (fld_1003 == 4)
			{
				num9 = fld_1011[num7];
				num9 = ((num9 < 33088 || num9 > 40956) ? (num9 - 49472) : (num9 - 33088));
				num10 = num9 & 0xFF;
				num11 = num9 >> 8;
				list2.Add(13);
				list4.Add(num11 * 192 + num10);
				num++;
				num7++;
				num6++;
			}
			else
			{
				list2[num2] = -4;
				list4[num2] = num;
				num = 0;
				fld_1003 = mth_287(num7);
				list2.Add(-10 * fld_1003);
				list4.Add(-1);
				list2.Add(-fld_1003);
				list4.Add(-1);
				num2 = list4.Count - 1;
			}
		}
		list4[num2] = num;
		MicroQRCodeVersion microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
		QRCodeErrorCorrectionLevel qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2012;
		List<int> list5 = new List<int>();
		int num12 = 0;
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i] > 0)
			{
				num12 += list2[i];
			}
			else
			{
				list5.Add(list2[i]);
			}
		}
		if (num3 <= 5 && num4 == 0 && num5 == 0 && num6 == 0)
		{
			microQRCodeVersion2 = MicroQRCodeVersion.fld_1979;
		}
		if (microQRCodeVersion2 == MicroQRCodeVersion.fld_1978 && num3 <= 10 && num4 <= 6 && num5 == 0 && num6 == 0)
		{
			microQRCodeVersion2 = MicroQRCodeVersion.fld_1980;
			int num13 = 0;
			for (int j = 0; j < list5.Count; j++)
			{
				if (list5[j] == -2)
				{
					num13 += 4;
				}
				else if (list5[j] == -1)
				{
					num13 += 3;
				}
				else if (list5[j] == -20)
				{
					num13++;
				}
				else if (list5[j] == -10)
				{
					num13++;
				}
			}
			if (num12 + num13 <= 32)
			{
				if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
				else if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2010)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2010;
				}
				else
				{
					microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
				}
			}
			else if (num12 + num13 <= 40)
			{
				if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
				else
				{
					microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
				}
			}
			else
			{
				microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
			}
		}
		if (microQRCodeVersion2 == MicroQRCodeVersion.fld_1978 && num3 <= 23 && num4 <= 14 && num5 <= 9 && num6 <= 6)
		{
			microQRCodeVersion2 = MicroQRCodeVersion.fld_1981;
			int num14 = 0;
			for (int k = 0; k < list5.Count; k++)
			{
				if (list5[k] == -2)
				{
					num14 += 5;
				}
				else if (list5[k] == -1)
				{
					num14 += 4;
				}
				else if (list5[k] == -3)
				{
					num14 += 4;
				}
				else if (list5[k] == -4)
				{
					num14 += 3;
				}
				else if (list5[k] == -20)
				{
					num14 += 2;
				}
				else if (list5[k] == -10)
				{
					num14 += 2;
				}
				else if (list5[k] == -30)
				{
					num14 += 2;
				}
				else if (list5[k] == -40)
				{
					num14 += 2;
				}
			}
			if (num12 + num14 <= 68)
			{
				if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
				else if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2010)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2010;
				}
				else
				{
					microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
				}
			}
			else if (num12 + num14 <= 84)
			{
				if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
				else
				{
					microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
				}
			}
			else
			{
				microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
			}
		}
		if (microQRCodeVersion2 == MicroQRCodeVersion.fld_1978 && num3 <= 35 && num4 <= 21 && num5 <= 15 && num6 <= 9)
		{
			microQRCodeVersion2 = MicroQRCodeVersion.fld_1982;
			int num15 = 0;
			for (int l = 0; l < list5.Count; l++)
			{
				if (list5[l] == -2)
				{
					num15 += 6;
				}
				else if (list5[l] == -1)
				{
					num15 += 5;
				}
				else if (list5[l] == -3)
				{
					num15 += 5;
				}
				else if (list5[l] == -4)
				{
					num15 += 4;
				}
				else if (list5[l] == -20)
				{
					num15 += 3;
				}
				else if (list5[l] == -10)
				{
					num15 += 3;
				}
				else if (list5[l] == -30)
				{
					num15 += 3;
				}
				else if (list5[l] == -40)
				{
					num15 += 3;
				}
			}
			if (num12 + num15 <= 80)
			{
				if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
				else if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2010)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2010;
				}
				else if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2011)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2011;
				}
				else
				{
					microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
				}
			}
			else if (num12 + num15 <= 112)
			{
				if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
				else if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2010)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2010;
				}
				else
				{
					microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
				}
			}
			else if (num12 + num15 <= 128)
			{
				if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
				{
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
				else
				{
					microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
				}
			}
			else
			{
				microQRCodeVersion2 = MicroQRCodeVersion.fld_1978;
			}
		}
		int num16 = 0;
		if (microQRCodeVersion2 == MicroQRCodeVersion.fld_1978)
		{
			throw new BarcodeException(15000);
		}
		if (fld_818 == MicroQRCodeVersion.fld_1978)
		{
			fld_818 = microQRCodeVersion2;
		}
		else
		{
			if (fld_818 == MicroQRCodeVersion.fld_1979)
			{
				if (num3 > 5 || num4 != 0 || num5 != 0 || num6 != 0)
				{
					throw new BarcodeException(15000);
				}
			}
			else if (fld_818 == MicroQRCodeVersion.fld_1980)
			{
				if (num3 > 10 || num4 > 6 || num5 != 0 || num6 != 0)
				{
					throw new BarcodeException(15000);
				}
				int num17 = 0;
				for (int m = 0; m < list5.Count; m++)
				{
					if (list5[m] == -2)
					{
						num17 += 4;
					}
					else if (list5[m] == -1)
					{
						num17 += 3;
					}
					else if (list5[m] == -20)
					{
						num17++;
					}
					else if (list5[m] == -10)
					{
						num17++;
					}
				}
				if (num12 + num17 <= 32)
				{
					if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
					{
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
					}
					else
					{
						if (fld_1019 != QRCodeErrorCorrectionLevel.fld_2010)
						{
							throw new BarcodeException(15000);
						}
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2010;
					}
				}
				else
				{
					if (num12 + num17 > 40)
					{
						throw new BarcodeException(15000);
					}
					if (fld_1019 != QRCodeErrorCorrectionLevel.fld_2009)
					{
						throw new BarcodeException(15000);
					}
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
			}
			else if (fld_818 == MicroQRCodeVersion.fld_1981)
			{
				if (num3 > 23 || num4 > 14 || num5 > 9 || num6 > 6)
				{
					throw new BarcodeException(15000);
				}
				int num18 = 0;
				for (int n = 0; n < list5.Count; n++)
				{
					if (list5[n] == -2)
					{
						num18 += 5;
					}
					else if (list5[n] == -1)
					{
						num18 += 4;
					}
					else if (list5[n] == -3)
					{
						num18 += 4;
					}
					else if (list5[n] == -4)
					{
						num18 += 3;
					}
					else if (list5[n] == -20)
					{
						num18 += 2;
					}
					else if (list5[n] == -10)
					{
						num18 += 2;
					}
					else if (list5[n] == -30)
					{
						num18 += 2;
					}
					else if (list5[n] == -40)
					{
						num18 += 2;
					}
				}
				if (num12 + num18 <= 68)
				{
					if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
					{
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
					}
					else
					{
						if (fld_1019 != QRCodeErrorCorrectionLevel.fld_2010)
						{
							throw new BarcodeException(15000);
						}
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2010;
					}
				}
				else
				{
					if (num12 + num18 > 84)
					{
						throw new BarcodeException(15000);
					}
					if (fld_1019 != QRCodeErrorCorrectionLevel.fld_2009)
					{
						throw new ArgumentOutOfRangeException();
					}
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
			}
			else if (fld_818 == MicroQRCodeVersion.fld_1982)
			{
				if (num3 > 35 || num4 > 21 || num5 > 15 || num6 > 9)
				{
					throw new BarcodeException(15000);
				}
				int num19 = 0;
				for (int num20 = 0; num20 < list5.Count; num20++)
				{
					if (list5[num20] == -2)
					{
						num19 += 6;
					}
					else if (list5[num20] == -1)
					{
						num19 += 5;
					}
					else if (list5[num20] == -3)
					{
						num19 += 5;
					}
					else if (list5[num20] == -4)
					{
						num19 += 4;
					}
					else if (list5[num20] == -20)
					{
						num19 += 3;
					}
					else if (list5[num20] == -10)
					{
						num19 += 3;
					}
					else if (list5[num20] == -30)
					{
						num19 += 3;
					}
					else if (list5[num20] == -40)
					{
						num19 += 3;
					}
				}
				if (num12 + num19 <= 80)
				{
					if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
					{
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
					}
					else if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2010)
					{
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2010;
					}
					else
					{
						if (fld_1019 != QRCodeErrorCorrectionLevel.fld_2011)
						{
							throw new BarcodeException(15000);
						}
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2011;
					}
				}
				else if (num12 + num19 <= 112)
				{
					if (fld_1019 == QRCodeErrorCorrectionLevel.fld_2009)
					{
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
					}
					else
					{
						if (fld_1019 != QRCodeErrorCorrectionLevel.fld_2010)
						{
							throw new BarcodeException(15000);
						}
						qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2010;
					}
				}
				else
				{
					if (num12 + num19 > 128)
					{
						throw new BarcodeException(15000);
					}
					if (fld_1019 != QRCodeErrorCorrectionLevel.fld_2009)
					{
						throw new BarcodeException(15000);
					}
					qRCodeErrorCorrectionLevel = QRCodeErrorCorrectionLevel.fld_2009;
				}
			}
			microQRCodeVersion2 = fld_818;
		}
		if (fld_818 == MicroQRCodeVersion.fld_1979)
		{
			num16 = 20;
		}
		else if (fld_818 == MicroQRCodeVersion.fld_1980)
		{
			num16 = ((qRCodeErrorCorrectionLevel == QRCodeErrorCorrectionLevel.fld_2009) ? 40 : 32);
		}
		else if (fld_818 == MicroQRCodeVersion.fld_1981)
		{
			num16 = ((qRCodeErrorCorrectionLevel == QRCodeErrorCorrectionLevel.fld_2009) ? 84 : 68);
		}
		else if (fld_818 == MicroQRCodeVersion.fld_1982)
		{
			num16 = qRCodeErrorCorrectionLevel switch
			{
				QRCodeErrorCorrectionLevel.fld_2009 => 128,
				QRCodeErrorCorrectionLevel.fld_2010 => 112,
				_ => 80,
			};
		}
		switch (microQRCodeVersion2)
		{
		case MicroQRCodeVersion.fld_1979:
			list2[1] = 3;
			list2.RemoveAt(0);
			list4.RemoveAt(0);
			break;
		case MicroQRCodeVersion.fld_1980:
		{
			for (int num22 = 0; num22 < list2.Count; num22++)
			{
				if (list2[num22] < 0)
				{
					if (list2[num22] == -2)
					{
						list2[num22] = 4;
					}
					else if (list2[num22] == -1)
					{
						list2[num22] = 3;
					}
					else if (list2[num22] == -20)
					{
						list2[num22] = 1;
						list4[num22] = 0;
					}
					else if (list2[num22] == -10)
					{
						list2[num22] = 1;
						list4[num22] = 1;
					}
				}
			}
			break;
		}
		case MicroQRCodeVersion.fld_1981:
		{
			for (int num23 = 0; num23 < list2.Count; num23++)
			{
				if (list2[num23] < 0)
				{
					if (list2[num23] == -2)
					{
						list2[num23] = 5;
					}
					else if (list2[num23] == -1)
					{
						list2[num23] = 4;
					}
					else if (list2[num23] == -3)
					{
						list2[num23] = 4;
					}
					else if (list2[num23] == -4)
					{
						list2[num23] = 3;
					}
					else if (list2[num23] == -20)
					{
						list2[num23] = 2;
						list4[num23] = 0;
					}
					else if (list2[num23] == -10)
					{
						list2[num23] = 2;
						list4[num23] = 1;
					}
					else if (list2[num23] == -30)
					{
						list2[num23] = 2;
						list4[num23] = 2;
					}
					else if (list2[num23] == -40)
					{
						list2[num23] = 2;
						list4[num23] = 3;
					}
				}
			}
			break;
		}
		case MicroQRCodeVersion.fld_1982:
		{
			for (int num21 = 0; num21 < list2.Count; num21++)
			{
				if (list2[num21] < 0)
				{
					if (list2[num21] == -2)
					{
						list2[num21] = 6;
					}
					else if (list2[num21] == -1)
					{
						list2[num21] = 5;
					}
					else if (list2[num21] == -3)
					{
						list2[num21] = 5;
					}
					else if (list2[num21] == -4)
					{
						list2[num21] = 4;
					}
					else if (list2[num21] == -20)
					{
						list2[num21] = 3;
						list4[num21] = 0;
					}
					else if (list2[num21] == -10)
					{
						list2[num21] = 3;
						list4[num21] = 1;
					}
					else if (list2[num21] == -30)
					{
						list2[num21] = 3;
						list4[num21] = 2;
					}
					else if (list2[num21] == -40)
					{
						list2[num21] = 3;
						list4[num21] = 3;
					}
				}
			}
			break;
		}
		}
		int num24 = 0;
		for (int num25 = 0; num25 < list2.Count; num25++)
		{
			if (list2[num25] > 0)
			{
				num24 += list2[num25];
			}
		}
		if (num24 > num16)
		{
			throw new BarcodeException(15000);
		}
		int num26 = (int)fld_818;
		mth_1225().Add("MicroQRCodeVersion", fld_818);
		mth_1225().Add("QRCodeErrorCorrectionLevel", qRCodeErrorCorrectionLevel);
		StringBuilder stringBuilder = new StringBuilder();
		for (int num27 = 0; num27 < list2.Count; num27++)
		{
			stringBuilder.Append(mth_613(list4[num27], list2[num27]));
		}
		if (num16 > stringBuilder.Length)
		{
			if (num16 - stringBuilder.Length >= 2 * num26 + 1)
			{
				stringBuilder.Append("0".PadLeft(2 * num26 + 1, '0'));
			}
			else if (num16 - stringBuilder.Length < 2 * num26 + 1)
			{
				stringBuilder.Append("0".PadLeft(num16 - stringBuilder.Length, '0'));
			}
		}
		int num28 = -1;
		if ((num26 == 1 || num26 == 3) && num16 == stringBuilder.Length)
		{
			string text = stringBuilder.ToString();
			for (int num29 = 0; num29 < text.Length - 4; num29 += 8)
			{
				fld_1006.Add(Convert.ToInt32(text.Substring(num29, 8), 2));
			}
			num28 = Convert.ToInt32(text.Substring(text.Length - 4, 4), 2);
			fld_1006.Add(Convert.ToInt32(text.Substring(text.Length - 4, 4).PadRight(8, '0'), 2));
		}
		else
		{
			int num30 = stringBuilder.Length % 8;
			if (num30 > 0)
			{
				stringBuilder.Append("0".PadLeft(8 - num30, '0'));
			}
			string text2 = stringBuilder.ToString();
			for (int num31 = 0; num31 < text2.Length; num31 += 8)
			{
				fld_1006.Add(Convert.ToInt32(text2.Substring(num31, 8), 2));
			}
		}
		int num32 = 3;
		switch (num26)
		{
		case 2:
			num32 = ((qRCodeErrorCorrectionLevel == QRCodeErrorCorrectionLevel.fld_2009) ? 5 : 4);
			break;
		case 3:
			num32 = ((qRCodeErrorCorrectionLevel == QRCodeErrorCorrectionLevel.fld_2009) ? 11 : 9);
			break;
		case 4:
			num32 = qRCodeErrorCorrectionLevel switch
			{
				QRCodeErrorCorrectionLevel.fld_2009 => 16,
				QRCodeErrorCorrectionLevel.fld_2010 => 14,
				_ => 10,
			};
			break;
		}
		if (fld_1006.Count < num32)
		{
			int num33 = num32 - fld_1006.Count;
			if (num26 == 1 || num26 == 3)
			{
				num33--;
			}
			byte item = 236;
			byte item2 = 17;
			bool flag2 = true;
			for (int num34 = 0; num34 < num33; num34++)
			{
				if (flag2)
				{
					fld_1006.Add(item);
				}
				else
				{
					fld_1006.Add(item2);
				}
				flag2 = !flag2;
			}
			if (num26 == 1 || num26 == 3)
			{
				fld_1006.Add(0);
			}
		}
		int num35 = 5;
		switch (num26)
		{
		case 2:
			num35 = 10;
			break;
		case 3:
			num35 = 17;
			break;
		case 4:
			num35 = 24;
			break;
		}
		int num36 = (int)qRCodeErrorCorrectionLevel;
		T207 t = new T207();
		t.mth_1416(285);
		int[] array = fld_817[(num26 - 1) * 4 + num36];
		int num37 = 1;
		int num38 = 0;
		int num39 = 0;
		int[] array2 = null;
		int num40 = 0;
		num7 = 0;
		int[] sourceArray = fld_1006.ToArray();
		int num41 = ((num37 > 1) ? (array[0] + array[3]) : array[0]);
		int[,] array3 = new int[num41, (num37 > 1) ? array[4] : array[1]];
		int[,] array4 = new int[num41, array[2]];
		for (int num42 = 0; num42 < num41; num42++)
		{
			for (int num43 = 0; num43 < array3.GetLength(1); num43++)
			{
				array3[num42, num43] = -1;
			}
			for (int num44 = 0; num44 < array4.GetLength(1); num44++)
			{
				array4[num42, num44] = -1;
			}
		}
		int num45 = 0;
		int num46 = 0;
		for (int num47 = 0; num47 < num37; num47++)
		{
			num40 = array[num47 * 3];
			for (int num48 = 0; num48 < num40; num48++)
			{
				num38 = array[num47 + 1 + num47 * 2];
				num39 = array[num47 + 2 + num47 * 2];
				array2 = new int[num38 + num39];
				Array.Copy(sourceArray, num7, array2, 0, num38);
				num7 += num38;
				t.mth_1417(num39, 0);
				t.mth_1418(ref array2, num38);
				for (num45 = 0; num45 < num38; num45++)
				{
					array3[num46, num45] = array2[num45];
				}
				for (num45 = 0; num45 < num39; num45++)
				{
					array4[num46, num45] = array2[num38 + num45];
				}
				num46++;
			}
		}
		fld_1007 = new int[num35];
		num7 = 0;
		for (int num49 = 0; num49 < array3.GetLength(1); num49++)
		{
			for (int num50 = 0; num50 < num41; num50++)
			{
				if (array3[num50, num49] > -1)
				{
					fld_1007[num7] = array3[num50, num49];
					num7++;
				}
			}
		}
		if (num28 > -1)
		{
			fld_1007[array3.GetLength(1) - 1] = num28;
		}
		for (int num51 = 0; num51 < array4.GetLength(1); num51++)
		{
			for (int num52 = 0; num52 < num41; num52++)
			{
				if (array4[num52, num51] > -1)
				{
					fld_1007[num7] = array4[num52, num51];
					num7++;
				}
			}
		}
		int num53 = mth_618(num26);
		fld_1008 = (fld_1009 = num53);
		fld_1010 = new int[num53 * num53];
		bool flag3 = true;
		for (int num54 = 0; num54 < num53; num54++)
		{
			fld_1010[num54] = (flag3 ? 17 : 16);
			fld_1010[num54 * num53] = (flag3 ? 17 : 16);
			flag3 = !flag3;
		}
		mth_619(ref fld_1010, num53, 0, 0);
		for (int num55 = 0; num55 < 7; num55++)
		{
			fld_1010[7 * num53 + num55] = 8;
			fld_1010[num55 * num53 + 7] = 8;
		}
		fld_1010[7 * num53 + 7] = 8;
		for (int num56 = 1; num56 < 8; num56++)
		{
			fld_1010[8 * num53 + num56] = 64;
			fld_1010[num56 * num53 + 8] = 64;
		}
		fld_1010[8 * num53 + 8] = 64;
		string text3 = mth_289(num26);
		int[] array5 = num26 switch
		{
			1 => fld_812,
			2 => fld_813,
			3 => fld_814,
			_ => fld_815,
		};
		for (int num57 = 0; num57 < array5.Length - 1; num57++)
		{
			if (array5[num57] > 0)
			{
				fld_1010[num57] = mth_616(text3[array5[num57]]);
			}
		}
		fld_1010[array5.Length - 1] = mth_616(text3[0]);
		int p_2 = mth_290(ref fld_1010, num53);
		int p_3 = 0;
		switch (num26)
		{
		case 1:
			p_3 = 0;
			break;
		case 2:
			switch (qRCodeErrorCorrectionLevel)
			{
			case QRCodeErrorCorrectionLevel.fld_2009:
				p_3 = 1;
				break;
			case QRCodeErrorCorrectionLevel.fld_2010:
				p_3 = 2;
				break;
			}
			break;
		case 3:
			switch (qRCodeErrorCorrectionLevel)
			{
			case QRCodeErrorCorrectionLevel.fld_2009:
				p_3 = 3;
				break;
			case QRCodeErrorCorrectionLevel.fld_2010:
				p_3 = 4;
				break;
			}
			break;
		case 4:
			switch (qRCodeErrorCorrectionLevel)
			{
			case QRCodeErrorCorrectionLevel.fld_2009:
				p_3 = 5;
				break;
			case QRCodeErrorCorrectionLevel.fld_2010:
				p_3 = 6;
				break;
			case QRCodeErrorCorrectionLevel.fld_2011:
				p_3 = 7;
				break;
			}
			break;
		}
		string p_4 = mth_613(fld_816[mth_614(mth_613(p_3, 3) + mth_613(p_2, 2))], 15);
		mth_292(ref fld_1010, num53, p_4);
	}

	private int mth_287(int p_0)
	{
		int num = fld_1011[p_0];
		int p_1;
		if (uint.MaxValue != 0)
		{
			p_1 = num;
		}
		if (fld_1003 == -1)
		{
			if (mth_602(p_1))
			{
				return 4;
			}
			if (mth_611(p_1))
			{
				return 3;
			}
			if (mth_610(p_1))
			{
				return 1;
			}
			return 2;
		}
		if (fld_1003 == 3)
		{
			if (mth_602(p_1))
			{
				return 4;
			}
			if (mth_609(p_1) && mth_288(p_0) >= 3)
			{
				return 2;
			}
			return 3;
		}
		if (fld_1003 == 1)
		{
			if (mth_610(p_1))
			{
				return 1;
			}
			if (mth_602(p_1))
			{
				return 4;
			}
			if (mth_611(p_1))
			{
				return 3;
			}
			if (mth_609(p_1) && mth_288(p_0) >= 6)
			{
				return 2;
			}
			return 1;
		}
		if (fld_1003 == 4)
		{
			if (mth_602(p_1))
			{
				return 4;
			}
			if (mth_611(p_1))
			{
				return 3;
			}
			if (mth_610(p_1))
			{
				return 1;
			}
			if (mth_609(p_1) && mth_288(p_0) >= 3)
			{
				return 2;
			}
			return 3;
		}
		if (mth_602(p_1))
		{
			return 4;
		}
		if (mth_611(p_1))
		{
			return 3;
		}
		if (mth_610(p_1))
		{
			return 1;
		}
		return 2;
	}

	private int mth_288(int p_0)
	{
		int num;
		if (6u != 0)
		{
			num = 0;
		}
		int num2 = fld_1011.Length;
		int num3;
		if (4u != 0)
		{
			num3 = num2;
		}
		int i;
		if (3u != 0)
		{
			i = p_0;
		}
		for (; i < num3 && mth_604(fld_1011[i]); i++)
		{
			num++;
		}
		return num;
	}

	private string mth_289(int p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (5u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num = fld_1007.Length;
		int num2;
		if (6u != 0)
		{
			num2 = num;
		}
		if (true)
		{
			int num3 = 8;
		}
		for (int i = 0; i < num2; i++)
		{
			stringBuilder2.Append(mth_613(p_1: (p_0 == 1 && i == 2) ? 4 : ((p_0 == 3 && fld_1019 == QRCodeErrorCorrectionLevel.fld_2009 && i == 10) ? 4 : ((p_0 != 3 || fld_1019 != QRCodeErrorCorrectionLevel.fld_2010 || i != 8) ? 8 : 4)), p_0: fld_1007[i]));
		}
		return stringBuilder2.ToString();
	}

	private int mth_290(ref int[] p_0, int p_1)
	{
		int[] array = new int[8];
		int[] array2;
		if (7u != 0)
		{
			array2 = array;
		}
		int[] array3 = new int[p_1 * p_1];
		int[] array4;
		if (7u != 0)
		{
			array4 = array3;
		}
		int[] array5 = new int[p_1 * p_1];
		int[] p_2;
		if (4u != 0)
		{
			p_2 = array5;
		}
		int num;
		if (8u != 0)
		{
			num = 0;
		}
		while (num < p_1)
		{
			int num2;
			if (2u != 0)
			{
				num2 = 0;
			}
			while (num2 < p_1)
			{
				if (p_0[num2 * p_1 + num] <= 1)
				{
					if (num2 % 2 == 0)
					{
						array4[num2 * p_1 + num]++;
					}
					if ((num2 / 2 + num / 3) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 2;
					}
					if ((num2 * num % 2 + num2 * num % 3) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 4;
					}
					if (((num2 + num) % 2 + num2 * num % 3) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 8;
					}
				}
				int num3 = num2 + 1;
				if (6u != 0)
				{
					num2 = num3;
				}
			}
			int num4 = num + 1;
			if (true)
			{
				num = num4;
			}
		}
		if (2u != 0)
		{
			num = 0;
		}
		for (; num < p_1; num++)
		{
			int num2;
			if (5u != 0)
			{
				num2 = 0;
			}
			for (; num2 < p_1; num2++)
			{
				int num5;
				if (p_0[num2 * p_1 + num] == 1)
				{
					if (3u != 0)
					{
						num5 = 255;
					}
				}
				else
				{
					num5 = 0;
				}
				p_2[num2 * p_1 + num] = array4[num2 * p_1 + num] ^ num5;
			}
		}
		for (int i = 0; i < 4; i++)
		{
			array2[i] = mth_291(ref p_2, p_1, i);
		}
		int num6 = 0;
		int num7 = array2[0];
		for (int i = 1; i < 4; i++)
		{
			if (array2[i] > num7)
			{
				num6 = i;
				num7 = array2[i];
			}
		}
		for (num = 0; num < p_1; num++)
		{
			for (int num2 = 0; num2 < p_1; num2++)
			{
				bool flag = false;
				switch (num6)
				{
				case 0:
					if ((array4[num2 * p_1 + num] & 1) != 0)
					{
						flag = true;
					}
					break;
				case 1:
					if ((array4[num2 * p_1 + num] & 2) != 0)
					{
						flag = true;
					}
					break;
				case 2:
					if ((array4[num2 * p_1 + num] & 4) != 0)
					{
						flag = true;
					}
					break;
				case 3:
					if ((array4[num2 * p_1 + num] & 8) != 0)
					{
						flag = true;
					}
					break;
				}
				if (flag && p_0[num2 * p_1 + num] <= 1)
				{
					if (p_0[num2 * p_1 + num] == 1)
					{
						p_0[num2 * p_1 + num] = 0;
					}
					else
					{
						p_0[num2 * p_1 + num] = 1;
					}
				}
			}
		}
		return num6;
	}

	private int mth_291(ref int[] p_0, int p_1, int p_2)
	{
		if (8u != 0)
		{
			int num = 0;
		}
		byte[] array = new byte[p_1 * p_1];
		byte[] array2;
		if (uint.MaxValue != 0)
		{
			array2 = array;
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		int j = default;
		for (; i < p_1; i++)
		{
			if (0 == 0)
			{
				j = 0;
			}
			for (; j < p_1; j++)
			{
				int num2 = j * p_1 + i;
				switch (p_2)
				{
				case 0:
					if ((p_0[num2] & 1) != 0)
					{
						array2[num2] = 1;
					}
					break;
				case 1:
					if ((p_0[num2] & 2) != 0)
					{
						array2[num2] = 1;
					}
					break;
				case 2:
					if ((p_0[num2] & 4) != 0)
					{
						array2[num2] = 1;
					}
					break;
				case 3:
					if ((p_0[num2] & 8) != 0)
					{
						array2[num2] = 1;
					}
					break;
				}
			}
		}
		int num3 = 0;
		int num4 = 0;
		for (i = 1; i < p_1; i++)
		{
			if (array2[i * p_1 + (p_1 - 1)] == 1)
			{
				num3++;
			}
			if (array2[p_1 * (p_1 - 1) + i] == 1)
			{
				num4++;
			}
		}
		if (num3 <= num4)
		{
			return num3 * 16 + num4;
		}
		return num4 * 16 + num3;
	}

	private void mth_292(ref int[] p_0, int p_1, string p_2)
	{
		int num;
		if (3u != 0)
		{
			num = 0;
		}
		while (num < 15)
		{
			if (num <= 7)
			{
				p_0[p_1 * (num + 1) + 8] = ((p_2[14 - num] == '1') ? 65 : 64);
			}
			else
			{
				p_0[p_1 * 8 + (7 - (num - 8))] = ((p_2[14 - num] == '1') ? 65 : 64);
			}
			int num2 = num + 1;
			if (true)
			{
				num = num2;
			}
		}
	}
}
