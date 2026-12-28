using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T189 : T136
{
	private double fld_1374;

	private static readonly int[] fld_1375;

	private static readonly int[] fld_1376;

	private static readonly int[,] fld_1377;

	private static readonly int[][] fld_1378;

	private static readonly int[] fld_1379;

	private static readonly int[] fld_1380;

	private static readonly string[] fld_1381;

	private static readonly byte[] fld_1382;

	private static readonly byte[] fld_1383;

	private QRCodeVersion fld_1384;

	public T189()
	{
		_ = 6;
		if (6 == 0)
		{
		}
	}

	static T189()
	{
		int[] array = new int[41];
		if (3u != 0)
		{
			__RvaInit.Load(array, "000000001A0000002C000000460000006400000086000000AC000000C4000000F2000000240100005A01000094010000D201000014020000450200008F020000DD0200002F03000085030000DF0300003D04000084040000EA04000054050000C205000034060000AA0600002407000081070000030800008908000013090000A1090000330A0000C90A00003C0B0000DA0B00007C0C0000220D0000CC0D00007A0E0000");
		}
		if (true)
		{
			fld_1375 = array;
		}
		int[] array2 = new int[41];
		if (7u != 0)
		{
			__RvaInit.Load(array2, "0000000000000000070000000700000007000000070000000700000000000000000000000000000000000000000000000000000000000000030000000300000003000000030000000300000003000000030000000400000004000000040000000400000004000000040000000400000003000000030000000300000003000000030000000300000003000000000000000000000000000000000000000000000000000000");
		}
		if (4u != 0)
		{
			fld_1376 = array2;
		}
		int[,] array3 = new int[4, 41];
		if (2u != 0)
		{
			__RvaInit.Load(array3, "000000009800000010010000B8010000800200006003000040040000E0040000100600004007000090080000200A0000900B0000600D0000680E000058100000681200003814000088160000D8180000E81A0000201D0000701F000030220000B0240000E0270000D02A0000E02D0000D82F0000F83200003836000098390000183D0000B84000007844000010480000104C00003050000070540000E0570000605C00000000000080000000E00000006001000000020000B002000060030000E0030000D0040000B0050000C0060000F007000010090000700A0000680B0000F80C0000280E0000D80F00009811000098130000E81400005016000070180000E01A0000901C0000401F000030210000402300004825000098270000E82A0000782D000028300000F8320000E8350000A0380000D03B0000403E0000B041000040450000F04800000000000068000000B00000001001000080010000F001000060020000C00200007003000020040000D0040000A005000070060000A00700002808000038090000280A0000780B0000680C0000E80D0000280F000000100000C011000030130000C0140000701600009017000040190000381B0000781C0000C81E000048200000D8220000982400007826000030280000502A0000902C0000F02E00007031000010340000000000004800000080000000D00000002001000070010000E001000010020000B002000020030000D003000060040000F0040000A005000028060000F8060000E8070000D8080000C8090000A80A0000080C0000B00C0000D00D0000800E000010100000D0100000A0120000A0130000A8140000E815000048170000C8180000681A0000281C0000081E0000D01E0000F020000040220000B023000030260000E0270000");
		}
		if (2u != 0)
		{
			fld_1377 = array3;
		}
		int[][] array4 = new int[160][];
		int[] array5 = new int[3];
		if (7u != 0)
		{
			__RvaInit.Load(array5, "010000001300000007000000");
		}
		array4[0] = array5;
		int[] array6 = new int[3];
		if (4u != 0)
		{
			__RvaInit.Load(array6, "01000000100000000A000000");
		}
		array4[1] = array6;
		int[] array7 = new int[3];
		if (8u != 0)
		{
			__RvaInit.Load(array7, "010000000D0000000D000000");
		}
		array4[2] = array7;
		int[] array8 = new int[3];
		if (0 == 0)
		{
			__RvaInit.Load(array8, "010000000900000011000000");
		}
		array4[3] = array8;
		array4[4] = new int[3] { 1, 34, 10 };
		array4[5] = new int[3] { 1, 28, 16 };
		array4[6] = new int[3] { 1, 22, 22 };
		array4[7] = new int[3] { 1, 16, 28 };
		array4[8] = new int[3] { 1, 55, 15 };
		array4[9] = new int[3] { 1, 44, 26 };
		array4[10] = new int[3] { 2, 17, 18 };
		array4[11] = new int[3] { 2, 13, 22 };
		array4[12] = new int[3] { 1, 80, 20 };
		array4[13] = new int[3] { 2, 32, 18 };
		array4[14] = new int[3] { 2, 24, 26 };
		array4[15] = new int[3] { 4, 9, 16 };
		array4[16] = new int[3] { 1, 108, 26 };
		array4[17] = new int[3] { 2, 43, 24 };
		array4[18] = new int[6] { 2, 15, 18, 2, 16, 18 };
		array4[19] = new int[6] { 2, 11, 22, 2, 12, 22 };
		array4[20] = new int[3] { 2, 68, 18 };
		array4[21] = new int[3] { 4, 27, 16 };
		array4[22] = new int[3] { 4, 19, 24 };
		array4[23] = new int[3] { 4, 15, 28 };
		array4[24] = new int[3] { 2, 78, 20 };
		array4[25] = new int[3] { 4, 31, 18 };
		array4[26] = new int[6] { 2, 14, 18, 4, 15, 18 };
		array4[27] = new int[6] { 4, 13, 26, 1, 14, 26 };
		array4[28] = new int[3] { 2, 97, 24 };
		array4[29] = new int[6] { 2, 38, 22, 2, 39, 22 };
		array4[30] = new int[6] { 4, 18, 22, 2, 19, 22 };
		array4[31] = new int[6] { 4, 14, 26, 2, 15, 26 };
		array4[32] = new int[3] { 2, 116, 30 };
		array4[33] = new int[6] { 3, 36, 22, 2, 37, 22 };
		array4[34] = new int[6] { 4, 16, 20, 4, 17, 20 };
		array4[35] = new int[6] { 4, 12, 24, 4, 13, 24 };
		array4[36] = new int[6] { 2, 68, 18, 2, 69, 18 };
		array4[37] = new int[6] { 4, 43, 26, 1, 44, 26 };
		array4[38] = new int[6] { 6, 19, 24, 2, 20, 24 };
		array4[39] = new int[6] { 6, 15, 28, 2, 16, 28 };
		array4[40] = new int[3] { 4, 81, 20 };
		array4[41] = new int[6] { 1, 50, 30, 4, 51, 30 };
		array4[42] = new int[6] { 4, 22, 28, 4, 23, 28 };
		array4[43] = new int[6] { 3, 12, 24, 8, 13, 24 };
		array4[44] = new int[6] { 2, 92, 24, 2, 93, 24 };
		array4[45] = new int[6] { 6, 36, 22, 2, 37, 22 };
		array4[46] = new int[6] { 4, 20, 26, 6, 21, 26 };
		array4[47] = new int[6] { 7, 14, 28, 4, 15, 28 };
		array4[48] = new int[3] { 4, 107, 26 };
		array4[49] = new int[6] { 8, 37, 22, 1, 38, 22 };
		array4[50] = new int[6] { 8, 20, 24, 4, 21, 24 };
		array4[51] = new int[6] { 12, 11, 22, 4, 12, 22 };
		array4[52] = new int[6] { 3, 115, 30, 1, 116, 30 };
		array4[53] = new int[6] { 4, 40, 24, 5, 41, 24 };
		array4[54] = new int[6] { 11, 16, 20, 5, 17, 20 };
		array4[55] = new int[6] { 11, 12, 24, 5, 13, 24 };
		array4[56] = new int[6] { 5, 87, 22, 1, 88, 22 };
		array4[57] = new int[6] { 5, 41, 24, 5, 42, 24 };
		array4[58] = new int[6] { 5, 24, 30, 7, 25, 30 };
		array4[59] = new int[6] { 11, 12, 24, 7, 13, 24 };
		array4[60] = new int[6] { 5, 98, 24, 1, 99, 24 };
		array4[61] = new int[6] { 7, 45, 28, 3, 46, 28 };
		array4[62] = new int[6] { 15, 19, 24, 2, 20, 24 };
		array4[63] = new int[6] { 3, 15, 30, 13, 16, 30 };
		array4[64] = new int[6] { 1, 107, 28, 5, 108, 28 };
		array4[65] = new int[6] { 10, 46, 28, 1, 47, 28 };
		array4[66] = new int[6] { 1, 22, 28, 15, 23, 28 };
		array4[67] = new int[6] { 2, 14, 28, 17, 15, 28 };
		array4[68] = new int[6] { 5, 120, 30, 1, 121, 30 };
		array4[69] = new int[6] { 9, 43, 26, 4, 44, 26 };
		array4[70] = new int[6] { 17, 22, 28, 1, 23, 28 };
		array4[71] = new int[6] { 2, 14, 28, 19, 15, 28 };
		array4[72] = new int[6] { 3, 113, 28, 4, 114, 28 };
		array4[73] = new int[6] { 3, 44, 26, 11, 45, 26 };
		array4[74] = new int[6] { 17, 21, 26, 4, 22, 26 };
		array4[75] = new int[6] { 9, 13, 26, 16, 14, 26 };
		array4[76] = new int[6] { 3, 107, 28, 5, 108, 28 };
		array4[77] = new int[6] { 3, 41, 26, 13, 42, 26 };
		array4[78] = new int[6] { 15, 24, 30, 5, 25, 30 };
		array4[79] = new int[6] { 15, 15, 28, 10, 16, 28 };
		array4[80] = new int[6] { 4, 116, 28, 4, 117, 28 };
		array4[81] = new int[3] { 17, 42, 26 };
		array4[82] = new int[6] { 17, 22, 28, 6, 23, 28 };
		array4[83] = new int[6] { 19, 16, 30, 6, 17, 30 };
		array4[84] = new int[6] { 2, 111, 28, 7, 112, 28 };
		array4[85] = new int[3] { 17, 46, 28 };
		array4[86] = new int[6] { 7, 24, 30, 16, 25, 30 };
		array4[87] = new int[3] { 34, 13, 24 };
		array4[88] = new int[6] { 4, 121, 30, 5, 122, 30 };
		array4[89] = new int[6] { 4, 47, 28, 14, 48, 28 };
		array4[90] = new int[6] { 11, 24, 30, 14, 25, 30 };
		array4[91] = new int[6] { 16, 15, 30, 14, 16, 30 };
		array4[92] = new int[6] { 6, 117, 30, 4, 118, 30 };
		array4[93] = new int[6] { 6, 45, 28, 14, 46, 28 };
		array4[94] = new int[6] { 11, 24, 30, 16, 25, 30 };
		array4[95] = new int[6] { 30, 16, 30, 2, 17, 30 };
		array4[96] = new int[6] { 8, 106, 26, 4, 107, 26 };
		array4[97] = new int[6] { 8, 47, 28, 13, 48, 28 };
		array4[98] = new int[6] { 7, 24, 30, 22, 25, 30 };
		array4[99] = new int[6] { 22, 15, 30, 13, 16, 30 };
		array4[100] = new int[6] { 10, 114, 28, 2, 115, 28 };
		array4[101] = new int[6] { 19, 46, 28, 4, 47, 28 };
		array4[102] = new int[6] { 28, 22, 28, 6, 23, 28 };
		array4[103] = new int[6] { 33, 16, 30, 4, 17, 30 };
		array4[104] = new int[6] { 8, 122, 30, 4, 123, 30 };
		array4[105] = new int[6] { 22, 45, 28, 3, 46, 28 };
		array4[106] = new int[6] { 8, 23, 30, 26, 24, 30 };
		array4[107] = new int[6] { 12, 15, 30, 28, 16, 30 };
		array4[108] = new int[6] { 3, 117, 30, 10, 118, 30 };
		array4[109] = new int[6] { 3, 45, 28, 23, 46, 28 };
		array4[110] = new int[6] { 4, 24, 30, 31, 25, 30 };
		array4[111] = new int[6] { 11, 15, 30, 31, 16, 30 };
		array4[112] = new int[6] { 7, 116, 30, 7, 117, 30 };
		array4[113] = new int[6] { 21, 45, 28, 7, 46, 28 };
		array4[114] = new int[6] { 1, 23, 30, 37, 24, 30 };
		array4[115] = new int[6] { 19, 15, 30, 26, 16, 30 };
		array4[116] = new int[6] { 5, 115, 30, 10, 116, 30 };
		array4[117] = new int[6] { 19, 47, 28, 10, 48, 28 };
		array4[118] = new int[6] { 15, 24, 30, 25, 25, 30 };
		array4[119] = new int[6] { 23, 15, 30, 25, 16, 30 };
		array4[120] = new int[6] { 13, 115, 30, 3, 116, 30 };
		array4[121] = new int[6] { 2, 46, 28, 29, 47, 28 };
		array4[122] = new int[6] { 42, 24, 30, 1, 25, 30 };
		array4[123] = new int[6] { 23, 15, 30, 28, 16, 30 };
		array4[124] = new int[3] { 17, 115, 30 };
		array4[125] = new int[6] { 10, 46, 28, 23, 47, 28 };
		array4[126] = new int[6] { 10, 24, 30, 35, 25, 30 };
		array4[127] = new int[6] { 19, 15, 30, 35, 16, 30 };
		array4[128] = new int[6] { 17, 115, 30, 1, 116, 30 };
		array4[129] = new int[6] { 14, 46, 28, 21, 47, 28 };
		array4[130] = new int[6] { 29, 24, 30, 19, 25, 30 };
		array4[131] = new int[6] { 11, 15, 30, 46, 16, 30 };
		array4[132] = new int[6] { 13, 115, 30, 6, 116, 30 };
		array4[133] = new int[6] { 14, 46, 28, 23, 47, 28 };
		array4[134] = new int[6] { 44, 24, 30, 7, 25, 30 };
		array4[135] = new int[6] { 59, 16, 30, 1, 17, 30 };
		array4[136] = new int[6] { 12, 121, 30, 7, 122, 30 };
		array4[137] = new int[6] { 12, 47, 28, 26, 48, 28 };
		array4[138] = new int[6] { 39, 24, 30, 14, 25, 30 };
		array4[139] = new int[6] { 22, 15, 30, 41, 16, 30 };
		array4[140] = new int[6] { 6, 121, 30, 14, 122, 30 };
		array4[141] = new int[6] { 6, 47, 28, 34, 48, 28 };
		array4[142] = new int[6] { 46, 24, 30, 10, 25, 30 };
		array4[143] = new int[6] { 2, 15, 30, 64, 16, 30 };
		array4[144] = new int[6] { 17, 122, 30, 4, 123, 30 };
		array4[145] = new int[6] { 29, 46, 28, 14, 47, 28 };
		array4[146] = new int[6] { 49, 24, 30, 10, 25, 30 };
		array4[147] = new int[6] { 24, 15, 30, 46, 16, 30 };
		array4[148] = new int[6] { 4, 122, 30, 18, 123, 30 };
		array4[149] = new int[6] { 13, 46, 28, 32, 47, 28 };
		array4[150] = new int[6] { 48, 24, 30, 14, 25, 30 };
		array4[151] = new int[6] { 42, 15, 30, 32, 16, 30 };
		array4[152] = new int[6] { 20, 117, 30, 4, 118, 30 };
		array4[153] = new int[6] { 40, 47, 28, 7, 48, 28 };
		array4[154] = new int[6] { 43, 24, 30, 22, 25, 30 };
		array4[155] = new int[6] { 10, 15, 30, 67, 16, 30 };
		array4[156] = new int[6] { 19, 118, 30, 6, 119, 30 };
		array4[157] = new int[6] { 18, 47, 28, 31, 48, 28 };
		array4[158] = new int[6] { 34, 24, 30, 34, 25, 30 };
		array4[159] = new int[6] { 20, 15, 30, 61, 16, 30 };
		fld_1378 = array4;
		fld_1379 = new int[273]
		{
			6, 18, 0, 0, 0, 0, 0, 6, 22, 0,
			0, 0, 0, 0, 6, 26, 0, 0, 0, 0,
			0, 6, 30, 0, 0, 0, 0, 0, 6, 34,
			0, 0, 0, 0, 0, 6, 22, 38, 0, 0,
			0, 0, 6, 24, 42, 0, 0, 0, 0, 6,
			26, 46, 0, 0, 0, 0, 6, 28, 50, 0,
			0, 0, 0, 6, 30, 54, 0, 0, 0, 0,
			6, 32, 58, 0, 0, 0, 0, 6, 34, 62,
			0, 0, 0, 0, 6, 26, 46, 66, 0, 0,
			0, 6, 26, 48, 70, 0, 0, 0, 6, 26,
			50, 74, 0, 0, 0, 6, 30, 54, 78, 0,
			0, 0, 6, 30, 56, 82, 0, 0, 0, 6,
			30, 58, 86, 0, 0, 0, 6, 34, 62, 90,
			0, 0, 0, 6, 28, 50, 72, 94, 0, 0,
			6, 26, 50, 74, 98, 0, 0, 6, 30, 54,
			78, 102, 0, 0, 6, 28, 54, 80, 106, 0,
			0, 6, 32, 58, 84, 110, 0, 0, 6, 30,
			58, 86, 114, 0, 0, 6, 34, 62, 90, 118,
			0, 0, 6, 26, 50, 74, 98, 122, 0, 6,
			30, 54, 78, 102, 126, 0, 6, 26, 52, 78,
			104, 130, 0, 6, 30, 56, 82, 108, 134, 0,
			6, 34, 60, 86, 112, 138, 0, 6, 30, 58,
			86, 114, 142, 0, 6, 34, 62, 90, 118, 146,
			0, 6, 30, 54, 78, 102, 126, 150, 6, 24,
			50, 76, 102, 128, 154, 6, 28, 54, 80, 106,
			132, 158, 6, 32, 58, 84, 110, 136, 162, 6,
			26, 54, 82, 110, 138, 166, 6, 30, 58, 86,
			114, 142, 170
		};
		fld_1380 = new int[40]
		{
			0, 2, 2, 2, 2, 2, 3, 3, 3, 3,
			3, 3, 3, 4, 4, 4, 4, 4, 4, 4,
			5, 5, 5, 5, 5, 5, 5, 6, 6, 6,
			6, 6, 6, 6, 7, 7, 7, 7, 7, 7
		};
		fld_1381 = new string[32]
		{
			"111011111000100", "111001011110011", "111110110101010", "111100010011101", "110011000101111", "110001100011000", "110110001000001", "110100101110110", "101010000010010", "101000100100101",
			"101111001111100", "101101101001011", "100010111111001", "100000011001110", "100111110010111", "100101010100000", "011010101011111", "011000001101000", "011111100110001", "011101000000110",
			"010010010110100", "010000110000011", "010111011011010", "010101111101101", "001011010001001", "001001110111110", "001110011100111", "001100111010000", "000011101100010", "000001001010101",
			"000110100001100", "000100000111011"
		};
		fld_1382 = new byte[15]
		{
			8, 8, 8, 8, 8, 8, 8, 8, 7, 5,
			4, 3, 2, 1, 0
		};
		fld_1383 = new byte[15]
		{
			0, 1, 2, 3, 4, 5, 7, 8, 8, 8,
			8, 8, 8, 8, 8
		};
	}

	public QRCodeVersion mth_1339()
	{
		_ = 1;
		if (8 == 0)
		{
		}
		return fld_1384;
	}

	public void mth_1340(QRCodeVersion p_0)
	{
		if (8u != 0)
		{
			fld_1384 = p_0;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (8u != 0)
		{
			base.mth_1226();
		}
		mth_1342();
	}

	protected virtual void mth_1342()
	{
		if (2u != 0)
		{
			mth_1344();
		}
		if (8u != 0)
		{
			fld_1374 = 0.0;
		}
		double num;
		if (6u != 0)
		{
			num = 0.0;
		}
		double num2 = fld_1374;
		double num3;
		if (2u != 0)
		{
			num3 = num2;
		}
		if (8u != 0)
		{
			int num4 = 0;
		}
		if (mth_1221() == 0.0)
		{
			int i;
			if (uint.MaxValue != 0)
			{
				i = 0;
			}
			for (; i < fld_1009; i++)
			{
				int num5;
				if (true)
				{
					num5 = 0;
				}
				while (num5 < fld_1008)
				{
					int num6 = fld_1010[i * fld_1008 + num5];
					int num4;
					if (2u != 0)
					{
						num4 = num6;
					}
					if (mth_617(num4))
					{
						double p_ = num + fld_1017 * (double)num5;
						double p_2 = num3 + fld_1017 * (double)i;
						double p_3 = fld_1017;
						if (8u != 0)
						{
							mth_1232(p_, p_2, p_3);
						}
					}
					int num7 = num5 + 1;
					if (0 == 0)
					{
						num5 = num7;
					}
				}
				fld_1374 += fld_1017;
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
			fld_1374 += fld_1017;
		}
	}

	private QRCodeVersion mth_1343(out List<int> p_0, out List<int> p_1, out int p_2)
	{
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
		if (7u != 0)
		{
			num = 0;
		}
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = 0;
		}
		int num3;
		if (5u != 0)
		{
			num3 = 0;
		}
		int num4 = fld_1011.Length;
		int num5;
		if (uint.MaxValue != 0)
		{
			num5 = num4;
		}
		if (4u != 0)
		{
			int num6 = 0;
		}
		if (7u != 0)
		{
			int num7 = 0;
		}
		if (8u != 0)
		{
			int num8 = 0;
		}
		if (fld_1011[num3] == 1002)
		{
			list2.Add(4);
			list4.Add(7);
			if (fld_1004[num3] <= 127)
			{
				list2.Add(1);
				list4.Add(0);
				list2.Add(7);
				list4.Add(fld_1004[num3]);
			}
			else if (fld_1004[num3] > 127 && fld_1004[num3] <= 16383)
			{
				list2.Add(2);
				list4.Add(2);
				list2.Add(14);
				list4.Add(fld_1004[num3]);
			}
			else
			{
				list2.Add(3);
				list4.Add(6);
				list2.Add(21);
				list4.Add(fld_1004[num3]);
			}
			int num9 = num3 + 1;
			if (4u != 0)
			{
				num3 = num9;
			}
		}
		if (fld_1011[num3] == 1001)
		{
			list2.Add(4);
			list4.Add(5);
			num3++;
		}
		if (fld_1018 == QRCodeEncoding.fld_2003)
		{
			fld_1003 = mth_1352(num3);
		}
		else
		{
			bool flag = false;
			if (fld_1018 == QRCodeEncoding.fld_2004)
			{
				if (!mth_604(fld_1011[num3]))
				{
					fld_1003 = mth_1352(num3);
					flag = true;
				}
			}
			else if (fld_1018 == QRCodeEncoding.fld_2005)
			{
				if (!mth_606(fld_1011[num3]))
				{
					fld_1003 = mth_1352(num3);
					flag = true;
				}
			}
			else if (fld_1018 == QRCodeEncoding.fld_2007)
			{
				if (mth_602(fld_1011[num3]))
				{
					fld_1003 = mth_1352(num3);
					flag = true;
				}
			}
			else if (fld_1018 == QRCodeEncoding.fld_2006 && !mth_602(fld_1011[num3]))
			{
				fld_1003 = mth_1352(num3);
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
			list2.Add(4);
			list4.Add(2);
		}
		else if (fld_1018 == QRCodeEncoding.fld_2007 || fld_1003 == 3)
		{
			fld_1003 = 3;
			list2.Add(4);
			list4.Add(4);
		}
		else if (fld_1018 == QRCodeEncoding.fld_2006 || fld_1003 == 4)
		{
			fld_1003 = 4;
			list2.Add(4);
			list4.Add(8);
		}
		else if (fld_1018 == QRCodeEncoding.fld_2004 || fld_1003 == 2)
		{
			fld_1003 = 2;
			list2.Add(4);
			list4.Add(1);
		}
		list2.Add(-fld_1003);
		list4.Add(-1);
		num2 = list4.Count - 1;
		while (num3 < num5)
		{
			if (fld_1011[num3] == 1002)
			{
				list2[num2] = -fld_1003;
				list4[num2] = num;
				num = 0;
				list2.Add(4);
				list4.Add(7);
				if (fld_1004[num3] <= 127)
				{
					list2.Add(1);
					list4.Add(0);
					list2.Add(7);
					list4.Add(fld_1004[num3]);
				}
				else if (fld_1004[num3] > 127 && fld_1004[num3] <= 16383)
				{
					list2.Add(2);
					list4.Add(2);
					list2.Add(14);
					list4.Add(fld_1004[num3]);
				}
				else
				{
					list2.Add(3);
					list4.Add(6);
					list2.Add(21);
					list4.Add(fld_1004[num3]);
				}
				num3++;
				fld_1003 = mth_1352(num3);
				if (fld_1003 == 1)
				{
					list2.Add(4);
					list4.Add(2);
				}
				else if (fld_1003 == 3)
				{
					list2.Add(4);
					list4.Add(4);
				}
				else if (fld_1003 == 4)
				{
					list2.Add(4);
					list4.Add(8);
				}
				else if (fld_1003 == 2)
				{
					list2.Add(4);
					list4.Add(1);
				}
				list2.Add(-fld_1003);
				list4.Add(-1);
				num2 = list4.Count - 1;
			}
			if (fld_1003 == 2)
			{
				if (mth_604(fld_1011[num3]))
				{
					if (num3 + 1 < num5 && mth_604(fld_1011[num3 + 1]))
					{
						if (num3 + 2 < num5 && mth_604(fld_1011[num3 + 2]))
						{
							list2.Add(10);
							list4.Add((fld_1011[num3] - 48) * 100 + (fld_1011[num3 + 1] - 48) * 10 + (fld_1011[num3 + 2] - 48));
							num += 3;
							num3 += 3;
						}
						else
						{
							list2.Add(7);
							list4.Add((fld_1011[num3] - 48) * 10 + (fld_1011[num3 + 1] - 48));
							num += 2;
							num3 += 2;
						}
					}
					else
					{
						list2.Add(4);
						list4.Add(fld_1011[num3] - 48);
						num++;
						num3++;
					}
				}
				else
				{
					list2[num2] = -2;
					list4[num2] = num;
					num = 0;
					fld_1003 = mth_1352(num3);
					if (fld_1003 == 1)
					{
						list2.Add(4);
						list4.Add(2);
					}
					else if (fld_1003 == 3)
					{
						list2.Add(4);
						list4.Add(4);
					}
					else if (fld_1003 == 4)
					{
						list2.Add(4);
						list4.Add(8);
					}
					else if (fld_1003 == 2)
					{
						list2.Add(4);
						list4.Add(1);
					}
					list2.Add(-fld_1003);
					list4.Add(-1);
					num2 = list4.Count - 1;
				}
			}
			if (fld_1003 == 1)
			{
				if (fld_1018 == QRCodeEncoding.fld_2005)
				{
					if (!mth_606(fld_1011[num3]))
					{
						fld_1003 = mth_1352(num3);
					}
				}
				else
				{
					fld_1003 = mth_1352(num3);
				}
				if (fld_1003 == 1)
				{
					if (num3 + 1 < num5 && mth_606(fld_1011[num3 + 1]))
					{
						list2.Add(11);
						list4.Add(mth_608(fld_1011[num3]) * 45 + mth_608(fld_1011[num3 + 1]));
						num += 2;
						num3 += 2;
					}
					else
					{
						list2.Add(6);
						list4.Add(mth_608(fld_1011[num3]));
						num++;
						num3++;
					}
				}
				else
				{
					list2[num2] = -1;
					list4[num2] = num;
					num = 0;
					fld_1003 = mth_1352(num3);
					if (fld_1003 == 1)
					{
						list2.Add(4);
						list4.Add(2);
					}
					else if (fld_1003 == 3)
					{
						list2.Add(4);
						list4.Add(4);
					}
					else if (fld_1003 == 4)
					{
						list2.Add(4);
						list4.Add(8);
					}
					else if (fld_1003 == 2)
					{
						list2.Add(4);
						list4.Add(1);
					}
					list2.Add(-fld_1003);
					list4.Add(-1);
					num2 = list4.Count - 1;
				}
			}
			if (fld_1003 == 3)
			{
				if (fld_1018 == QRCodeEncoding.fld_2007)
				{
					if (mth_602(fld_1011[num3]))
					{
						fld_1003 = mth_1352(num3);
					}
				}
				else
				{
					fld_1003 = mth_1352(num3);
				}
				if (fld_1003 == 3)
				{
					list2.Add(8);
					list4.Add((fld_1011[num3] == 1001) ? 29 : fld_1011[num3]);
					num++;
					num3++;
				}
				else
				{
					list2[num2] = -3;
					list4[num2] = num;
					num = 0;
					fld_1003 = mth_1352(num3);
					if (fld_1003 == 1)
					{
						list2.Add(4);
						list4.Add(2);
					}
					else if (fld_1003 == 3)
					{
						list2.Add(4);
						list4.Add(4);
					}
					else if (fld_1003 == 4)
					{
						list2.Add(4);
						list4.Add(8);
					}
					else if (fld_1003 == 2)
					{
						list2.Add(4);
						list4.Add(1);
					}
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
				if (!mth_602(fld_1011[num3]))
				{
					fld_1003 = mth_1352(num3);
				}
			}
			else
			{
				fld_1003 = mth_1352(num3);
			}
			if (fld_1003 == 4)
			{
				int num6 = fld_1011[num3];
				num6 = ((num6 < 33088 || num6 > 40956) ? (num6 - 49472) : (num6 - 33088));
				int num7 = num6 & 0xFF;
				int num8 = num6 >> 8;
				list2.Add(13);
				list4.Add(num8 * 192 + num7);
				num++;
				num3++;
				continue;
			}
			list2[num2] = -4;
			list4[num2] = num;
			num = 0;
			fld_1003 = mth_1352(num3);
			if (fld_1003 == 1)
			{
				list2.Add(4);
				list4.Add(2);
			}
			else if (fld_1003 == 3)
			{
				list2.Add(4);
				list4.Add(4);
			}
			else if (fld_1003 == 4)
			{
				list2.Add(4);
				list4.Add(8);
			}
			else if (fld_1003 == 2)
			{
				list2.Add(4);
				list4.Add(1);
			}
			list2.Add(-fld_1003);
			list4.Add(-1);
			num2 = list4.Count - 1;
		}
		list4[num2] = num;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i] < 0)
			{
				if (list2[i] == -2)
				{
					num10 += 10;
					num11++;
				}
				else if (list2[i] == -1)
				{
					num10 += 9;
					num12++;
				}
				else if (list2[i] == -3)
				{
					num10 += 8;
					num13++;
				}
				else if (list2[i] == -4)
				{
					num10 += 8;
					num14++;
				}
			}
			else
			{
				num10 += list2[i];
			}
		}
		QRCodeVersion qRCodeVersion = QRCodeVersion.fld_2014;
		int num15 = (int)fld_1019;
		int num16 = 0;
		int num17 = 0;
		for (int j = 1; j <= 40; j++)
		{
			if (j >= 10 && j <= 26)
			{
				num16 = num11 * 2 + num12 * 2 + num13 * 8 + num14 * 2;
			}
			else if (j >= 27)
			{
				num16 = num11 * 4 + num12 * 4 + num13 * 8 + num14 * 4;
			}
			if (fld_1377[num15, j] >= num10 + num16)
			{
				num17 = fld_1377[num15, j];
				qRCodeVersion = (QRCodeVersion)j;
				break;
			}
		}
		if (qRCodeVersion == QRCodeVersion.fld_2014)
		{
			throw new BarcodeException(15000);
		}
		if (fld_1384 != QRCodeVersion.fld_2014 && fld_1384 < qRCodeVersion)
		{
			throw new BarcodeException(15000);
		}
		if (qRCodeVersion <= fld_1384)
		{
			qRCodeVersion = fld_1384;
		}
		fld_1384 = qRCodeVersion;
		num17 = fld_1377[num15, (int)fld_1384];
		p_0 = list2;
		p_1 = list4;
		p_2 = num17;
		return fld_1384;
	}

	private void mth_1344()
	{
		QRCodeVersion qRCodeVersion = fld_1384;
		if (true)
		{
			fld_1005 = (int)qRCodeVersion;
		}
		string p_ = mth_1189();
		if (2u != 0)
		{
			mth_598(p_);
		}
		if (fld_1011 == null)
		{
			throw new BarcodeException(10000);
		}
		List<int> list = new List<int>();
		List<int> p_2;
		if (3u != 0)
		{
			p_2 = list;
		}
		List<int> list2 = new List<int>();
		List<int> p_3 = default;
		if (0 == 0)
		{
			p_3 = list2;
		}
		int num;
		if (true)
		{
			num = 0;
		}
		int p_4;
		if (3u != 0)
		{
			p_4 = 0;
		}
		QRCodeErrorCorrectionLevel qRCodeErrorCorrectionLevel = fld_1019;
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = (int)qRCodeErrorCorrectionLevel;
		}
		if (fld_1018 == QRCodeEncoding.fld_2003)
		{
			if (6u != 0)
			{
				QRCodeVersion qRCodeVersion2 = QRCodeVersion.fld_2014;
			}
			int num3;
			if (2u != 0)
			{
				num3 = 41;
			}
			int num4;
			if (7u != 0)
			{
				num4 = 0;
			}
			if (fld_1011[num4] == 1002 || fld_1011[num4] == 1001)
			{
				num4++;
			}
			int num5 = mth_1352(num4);
			foreach (QRCodeEncoding value in Enum.GetValues(typeof(QRCodeEncoding)))
			{
				List<int> p_5 = new List<int>();
				List<int> p_6 = new List<int>();
				switch (value)
				{
				case QRCodeEncoding.fld_2003:
					fld_1018 = QRCodeEncoding.fld_2003;
					break;
				case QRCodeEncoding.fld_2005:
					if (num5 == 1 || !mth_606(fld_1011[num4]))
					{
						continue;
					}
					fld_1018 = QRCodeEncoding.fld_2005;
					break;
				case QRCodeEncoding.fld_2007:
					if (num5 == 3 || mth_602(fld_1011[num4]))
					{
						continue;
					}
					fld_1018 = QRCodeEncoding.fld_2007;
					break;
				case QRCodeEncoding.fld_2006:
					if (num5 == 4 || !mth_602(fld_1011[num4]))
					{
						continue;
					}
					fld_1018 = QRCodeEncoding.fld_2006;
					break;
				case QRCodeEncoding.fld_2004:
					if (num5 == 2 || !mth_604(fld_1011[num4]))
					{
						continue;
					}
					fld_1018 = QRCodeEncoding.fld_2004;
					break;
				}
				QRCodeVersion qRCodeVersion2;
				try
				{
					qRCodeVersion2 = mth_1343(out p_5, out p_6, out p_4);
				}
				catch
				{
					qRCodeVersion2 = QRCodeVersion.fld_2014;
				}
				if (qRCodeVersion2 != QRCodeVersion.fld_2014 && (int)qRCodeVersion2 < num3)
				{
					num3 = (int)qRCodeVersion2;
					p_2 = p_5;
					p_3 = p_6;
				}
			}
			fld_1018 = QRCodeEncoding.fld_2003;
			if (num3 == 41)
			{
				throw new BarcodeException(15000);
			}
			fld_1384 = (QRCodeVersion)num3;
		}
		else
		{
			fld_1384 = mth_1343(out p_2, out p_3, out p_4);
		}
		mth_1225().Add("QRCodeVersion", fld_1384);
		int num6 = (int)fld_1384;
		for (int i = 0; i < p_2.Count; i++)
		{
			if (p_2[i] < 0)
			{
				if (p_2[i] == -2)
				{
					p_2[i] = mth_1351(num6, 2);
				}
				else if (p_2[i] == -1)
				{
					p_2[i] = mth_1351(num6, 1);
				}
				else if (p_2[i] == -3)
				{
					p_2[i] = mth_1351(num6, 3);
				}
				else if (p_2[i] == -4)
				{
					p_2[i] = mth_1351(num6, 4);
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = 0; j < p_2.Count; j++)
		{
			stringBuilder.Append(mth_613(p_3[j], p_2[j]));
		}
		if (p_4 > stringBuilder.Length)
		{
			if (p_4 - stringBuilder.Length >= 4)
			{
				stringBuilder.Append("0000");
			}
			else if (p_4 - stringBuilder.Length < 4)
			{
				stringBuilder.Append("0".PadLeft(p_4 - stringBuilder.Length, '0'));
			}
		}
		int num7 = stringBuilder.Length % 8;
		if (num7 > 0)
		{
			stringBuilder.Append("0".PadLeft(8 - num7, '0'));
		}
		string text = stringBuilder.ToString();
		for (int k = 0; k < text.Length; k += 8)
		{
			fld_1006.Add(Convert.ToInt32(text.Substring(k, 8), 2));
		}
		int num8 = p_4 / 8;
		if (fld_1006.Count < num8)
		{
			byte item = 236;
			byte item2 = 17;
			int num9 = num8 - fld_1006.Count;
			bool flag = true;
			for (int l = 0; l < num9; l++)
			{
				if (flag)
				{
					fld_1006.Add(item);
				}
				else
				{
					fld_1006.Add(item2);
				}
				flag = !flag;
			}
		}
		int num10 = fld_1375[num6];
		T207 t = new T207();
		t.mth_1416(285);
		int[] array = fld_1378[(num6 - 1) * 4 + num2];
		int num11 = array.Length / 3;
		int num12 = 0;
		int num13 = 0;
		int[] array2 = null;
		int num14 = 0;
		num = 0;
		int[] sourceArray = fld_1006.ToArray();
		int num15 = ((num11 > 1) ? (array[0] + array[3]) : array[0]);
		int[,] array3 = new int[num15, (num11 > 1) ? array[4] : array[1]];
		int[,] array4 = new int[num15, array[2]];
		for (int m = 0; m < num15; m++)
		{
			for (int n = 0; n < array3.GetLength(1); n++)
			{
				array3[m, n] = -1;
			}
			for (int num16 = 0; num16 < array4.GetLength(1); num16++)
			{
				array4[m, num16] = -1;
			}
		}
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		for (int num20 = 0; num20 < num11; num20++)
		{
			num14 = array[num20 * 3];
			for (int num21 = 0; num21 < num14; num21++)
			{
				num12 = array[num20 + 1 + num20 * 2];
				num13 = array[num20 + 2 + num20 * 2];
				array2 = new int[num12 + num13];
				Array.Copy(sourceArray, num, array2, 0, num12);
				num += num12;
				t.mth_1417(num13, 0);
				t.mth_1418(ref array2, num12);
				for (num17 = 0; num17 < num12; num17++)
				{
					array3[num19, num17] = array2[num17];
				}
				for (num17 = 0; num17 < num13; num17++)
				{
					array4[num19, num17] = array2[num12 + num17];
				}
				num19++;
			}
		}
		fld_1007 = new int[num10];
		num = 0;
		for (int num22 = 0; num22 < array3.GetLength(1); num22++)
		{
			for (int num23 = 0; num23 < num15; num23++)
			{
				if (array3[num23, num22] > -1)
				{
					fld_1007[num] = array3[num23, num22];
					num++;
				}
			}
		}
		for (int num24 = 0; num24 < array4.GetLength(1); num24++)
		{
			for (int num25 = 0; num25 < num15; num25++)
			{
				if (array4[num25, num24] > -1)
				{
					fld_1007[num] = array4[num25, num24];
					num++;
				}
			}
		}
		int num26 = mth_618(num6);
		fld_1008 = (fld_1009 = num26);
		fld_1010 = new int[num26 * num26];
		bool flag2 = true;
		for (int num27 = 0; num27 < num26; num27++)
		{
			fld_1010[6 * num26 + num27] = (flag2 ? 17 : 16);
			fld_1010[num27 * num26 + 6] = (flag2 ? 17 : 16);
			flag2 = !flag2;
		}
		mth_619(ref fld_1010, num26, 0, 0);
		mth_619(ref fld_1010, num26, 0, num26 - 7);
		mth_619(ref fld_1010, num26, num26 - 7, 0);
		if (num6 > 1)
		{
			int num28 = fld_1380[num6 - 1];
			for (num17 = 0; num17 < num28; num17++)
			{
				for (num18 = 0; num18 < num28; num18++)
				{
					int num29 = fld_1379[(num6 - 2) * 7 + num17];
					int num30 = fld_1379[(num6 - 2) * 7 + num18];
					if ((num29 != 6 || num30 != 6) && (num29 != 6 || num30 != num26 - 7) && (num29 != num26 - 7 || num30 != 6))
					{
						mth_1345(ref fld_1010, num26, num29, num30);
					}
				}
			}
		}
		for (int num31 = 0; num31 < 7; num31++)
		{
			fld_1010[7 * num26 + num31] = 8;
			fld_1010[num31 * num26 + 7] = 8;
			fld_1010[7 * num26 + (num26 - 1 - num31)] = 8;
			fld_1010[num31 * num26 + (num26 - 8)] = 8;
			fld_1010[(num26 - 8) * num26 + num31] = 8;
			fld_1010[(num26 - 1 - num31) * num26 + 7] = 8;
		}
		fld_1010[7 * num26 + 7] = 8;
		fld_1010[7 * num26 + (num26 - 8)] = 8;
		fld_1010[(num26 - 8) * num26 + 7] = 8;
		for (int num32 = 0; num32 < 8; num32++)
		{
			if (num32 != 6)
			{
				fld_1010[8 * num26 + num32] = 64;
				fld_1010[num32 * num26 + 8] = 64;
			}
			fld_1010[8 * num26 + (num26 - 1 - num32)] = 64;
			fld_1010[(num26 - 1 - num32) * num26 + 8] = 64;
		}
		fld_1010[8 * num26 + 8] = 64;
		fld_1010[(num26 - 1 - 7) * num26 + 8] = 129;
		if (num6 >= 7)
		{
			string text2 = mth_1357(num6);
			num = 17;
			for (int num33 = 0; num33 < 6; num33++)
			{
				fld_1010[(num26 - 11) * num26 + num33] = mth_1350(text2[num]);
				fld_1010[(num26 - 10) * num26 + num33] = mth_1350(text2[num - 1]);
				fld_1010[(num26 - 9) * num26 + num33] = mth_1350(text2[num - 2]);
				fld_1010[num33 * num26 + (num26 - 11)] = mth_1350(text2[num]);
				fld_1010[num33 * num26 + (num26 - 10)] = mth_1350(text2[num - 1]);
				fld_1010[num33 * num26 + (num26 - 9)] = mth_1350(text2[num - 2]);
				num -= 3;
			}
		}
		string text3 = mth_1349();
		num = 0;
		bool flag3 = true;
		int num34 = 0;
		num18 = num26 - 1;
		bool flag4 = true;
		for (num17 = num26 - 1; num17 >= 0; num17 -= 2)
		{
			if (num17 == 6)
			{
				num17--;
			}
			while (flag4)
			{
				if (num18 >= 0)
				{
					if (fld_1010[num17 + num18 * num26] == 0)
					{
						if (num < text3.Length)
						{
							fld_1010[num17 + num18 * num26] = mth_616(text3[num]);
						}
						num++;
						num34++;
					}
					if (num34 >= 8)
					{
						num34 = 0;
					}
					if (num17 - 1 >= 0 && fld_1010[num17 - 1 + num18 * num26] == 0)
					{
						if (num < text3.Length)
						{
							fld_1010[num17 - 1 + num18 * num26] = mth_616(text3[num]);
						}
						num++;
						num34++;
					}
					if (num34 >= 8)
					{
						num34 = 0;
					}
				}
				num18 = ((!flag3) ? (num18 + 1) : (num18 - 1));
				if (num18 < 0)
				{
					flag3 = false;
					flag4 = false;
				}
				if (num18 >= num26)
				{
					flag3 = true;
					flag4 = false;
				}
			}
			num18 = (flag3 ? (num26 - 1) : 0);
			if (!flag4)
			{
				flag4 = true;
			}
		}
		int num35 = mth_1346(ref fld_1010, num26);
		int num36 = num2 * 8 + num35;
		string p_7 = fld_1381[num36];
		mth_1348(ref fld_1010, num26, p_7);
	}

	private void mth_1345(ref int[] p_0, int p_1, int p_2, int p_3)
	{
		int[] array = new int[25];
		if (5u != 0)
		{
			__RvaInit.Load(array, "01000000010000000100000001000000010000000100000000000000000000000000000001000000010000000000000001000000000000000100000001000000000000000000000000000000010000000100000001000000010000000100000001000000");
		}
		int[] array2;
		if (4u != 0)
		{
			array2 = array;
		}
		int num = p_2 - 2;
		if (uint.MaxValue != 0)
		{
			p_2 = num;
		}
		p_3 -= 2;
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				if (array2[i + 5 * j] == 1)
				{
					p_0[(j + p_3) * p_1 + (i + p_2)] = 5;
				}
				else
				{
					p_0[(j + p_3) * p_1 + (i + p_2)] = 4;
				}
			}
		}
	}

	private int mth_1346(ref int[] p_0, int p_1)
	{
		int[] array = new int[8];
		int[] array2;
		if (6u != 0)
		{
			array2 = array;
		}
		int[] array3 = new int[p_1 * p_1];
		int[] array4;
		if (true)
		{
			array4 = array3;
		}
		int[] array5 = new int[p_1 * p_1];
		int[] p_2;
		if (3u != 0)
		{
			p_2 = array5;
		}
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		while (num < p_1)
		{
			int num2;
			if (uint.MaxValue != 0)
			{
				num2 = 0;
			}
			while (num2 < p_1)
			{
				if (p_0[num2 * p_1 + num] <= 1)
				{
					if ((num2 + num) % 2 == 0)
					{
						array4[num2 * p_1 + num]++;
					}
					if (num2 % 2 == 0)
					{
						array4[num2 * p_1 + num] += 2;
					}
					if (num % 3 == 0)
					{
						array4[num2 * p_1 + num] += 4;
					}
					if ((num2 + num) % 3 == 0)
					{
						array4[num2 * p_1 + num] += 8;
					}
					if ((num2 / 2 + num / 3) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 16;
					}
					if (num2 * num % 2 + num2 * num % 3 == 0)
					{
						array4[num2 * p_1 + num] += 32;
					}
					if ((num2 * num % 2 + num2 * num % 3) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 64;
					}
					if (((num2 + num) % 2 + num2 * num % 3) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 128;
					}
				}
				int num3 = num2 + 1;
				if (5u != 0)
				{
					num2 = num3;
				}
			}
			int num4 = num + 1;
			if (5u != 0)
			{
				num = num4;
			}
		}
		if (uint.MaxValue != 0)
		{
			num = 0;
		}
		for (; num < p_1; num++)
		{
			int num2;
			if (8u != 0)
			{
				num2 = 0;
			}
			for (; num2 < p_1; num2++)
			{
				int num5;
				if (p_0[num2 * p_1 + num] == 1)
				{
					if (5u != 0)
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
		for (int i = 0; i < 8; i++)
		{
			array2[i] = mth_1347(ref p_2, p_1, i);
		}
		int num6 = 0;
		int num7 = array2[0];
		for (int i = 1; i < 8; i++)
		{
			if (array2[i] < num7)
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
				case 4:
					if ((array4[num2 * p_1 + num] & 0x10) != 0)
					{
						flag = true;
					}
					break;
				case 5:
					if ((array4[num2 * p_1 + num] & 0x20) != 0)
					{
						flag = true;
					}
					break;
				case 6:
					if ((array4[num2 * p_1 + num] & 0x40) != 0)
					{
						flag = true;
					}
					break;
				case 7:
					if ((array4[num2 * p_1 + num] & 0x80) != 0)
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

	private int mth_1347(ref int[] p_0, int p_1, int p_2)
	{
		int num;
		if (5u != 0)
		{
			num = 0;
		}
		byte[] array = new byte[p_1 * p_1];
		byte[] array2;
		if (4u != 0)
		{
			array2 = array;
		}
		int num2;
		if (5u != 0)
		{
			num2 = 0;
		}
		while (num2 < p_1)
		{
			int num3;
			if (6u != 0)
			{
				num3 = 0;
			}
			while (num3 < p_1)
			{
				int num4 = num3 * p_1 + num2;
				int num5;
				if (true)
				{
					num5 = num4;
				}
				switch (p_2)
				{
				case 0:
					if ((p_0[num5] & 1) != 0)
					{
						array2[num5] = 1;
					}
					break;
				case 1:
					if ((p_0[num5] & 2) != 0)
					{
						array2[num5] = 1;
					}
					break;
				case 2:
					if ((p_0[num5] & 4) != 0)
					{
						array2[num5] = 1;
					}
					break;
				case 3:
					if ((p_0[num5] & 8) != 0)
					{
						array2[num5] = 1;
					}
					break;
				case 4:
					if ((p_0[num5] & 0x10) != 0)
					{
						array2[num5] = 1;
					}
					break;
				case 5:
					if ((p_0[num5] & 0x20) != 0)
					{
						array2[num5] = 1;
					}
					break;
				case 6:
					if ((p_0[num5] & 0x40) != 0)
					{
						array2[num5] = 1;
					}
					break;
				case 7:
					if ((p_0[num5] & 0x80) != 0)
					{
						array2[num5] = 1;
					}
					break;
				}
				int num6 = num3 + 1;
				if (0 == 0)
				{
					num3 = num6;
				}
			}
			int num7 = num2 + 1;
			if (3u != 0)
			{
				num2 = num7;
			}
		}
		if (uint.MaxValue != 0)
		{
			num2 = 0;
		}
		byte b2 = default;
		for (; num2 < p_1; num2++)
		{
			byte b = array2[num2];
			if (0 == 0)
			{
				b2 = b;
			}
			int num8;
			if (2u != 0)
			{
				num8 = 0;
			}
			for (int num3 = 0; num3 < p_1; num3++)
			{
				if (array2[num3 * p_1 + num2] == b2)
				{
					num8++;
					continue;
				}
				if (num8 > 5)
				{
					num += 3 + num8;
				}
				num8 = 0;
				b2 = array2[num3 * p_1 + num2];
			}
			if (num8 > 5)
			{
				num += 3 + num8;
			}
		}
		for (int num3 = 0; num3 < p_1; num3++)
		{
			b2 = array2[num3 * p_1];
			int num8 = 0;
			for (num2 = 0; num2 < p_1; num2++)
			{
				if (array2[num3 * p_1 + num2] == b2)
				{
					num8++;
					continue;
				}
				if (num8 > 5)
				{
					num += 3 + num8;
				}
				num8 = 0;
				b2 = array2[num3 * p_1 + num2];
			}
			if (num8 > 5)
			{
				num += 3 + num8;
			}
		}
		for (num2 = 0; num2 < p_1; num2++)
		{
			for (int num3 = 0; num3 < p_1 - 7; num3++)
			{
				int num9 = 0;
				if (array2[num3 * p_1 + num2] == 1)
				{
					num9 += 64;
				}
				if (array2[(num3 + 1) * p_1 + num2] == 1)
				{
					num9 += 32;
				}
				if (array2[(num3 + 2) * p_1 + num2] == 1)
				{
					num9 += 16;
				}
				if (array2[(num3 + 3) * p_1 + num2] == 1)
				{
					num9 += 8;
				}
				if (array2[(num3 + 4) * p_1 + num2] == 1)
				{
					num9 += 4;
				}
				if (array2[(num3 + 5) * p_1 + num2] == 1)
				{
					num9 += 2;
				}
				if (array2[(num3 + 6) * p_1 + num2] == 1)
				{
					num9++;
				}
				if (num9 == 93)
				{
					num += 40;
				}
			}
		}
		for (int num3 = 0; num3 < p_1; num3++)
		{
			for (num2 = 0; num2 < p_1 - 7; num2++)
			{
				int num9 = 0;
				if (array2[num3 * p_1 + num2] == 1)
				{
					num9 += 64;
				}
				if (array2[num3 * p_1 + num2 + 1] == 1)
				{
					num9 += 32;
				}
				if (array2[num3 * p_1 + num2 + 2] == 1)
				{
					num9 += 16;
				}
				if (array2[num3 * p_1 + num2 + 3] == 1)
				{
					num9 += 8;
				}
				if (array2[num3 * p_1 + num2 + 4] == 1)
				{
					num9 += 4;
				}
				if (array2[num3 * p_1 + num2 + 5] == 1)
				{
					num9 += 2;
				}
				if (array2[num3 * p_1 + num2 + 6] == 1)
				{
					num9++;
				}
				if (num9 == 93)
				{
					num += 40;
				}
			}
		}
		int num10 = 0;
		for (num2 = 0; num2 < p_1; num2++)
		{
			for (int num3 = 0; num3 < p_1; num3++)
			{
				if (array2[num3 * p_1 + num2] == 1)
				{
					num10++;
				}
			}
		}
		int num11 = 100 * (num10 / (p_1 * p_1));
		int num12 = ((num11 > 50) ? ((num11 - 50) / 5) : ((100 - num11 - 50) / 5));
		return num + 10 * num12;
	}

	private void mth_1348(ref int[] p_0, int p_1, string p_2)
	{
		int i;
		if (7u != 0)
		{
			i = 0;
		}
		for (; i < 15; i++)
		{
			int num = fld_1382[i] + fld_1383[i] * p_1;
			int num2;
			if (2u != 0)
			{
				num2 = num;
			}
			int num4;
			if (i <= 7)
			{
				int num3 = p_1 - 1 - i + 8 * p_1;
				if (2u != 0)
				{
					num4 = num3;
				}
			}
			else
			{
				num4 = p_1 * (p_1 - (15 - i)) + 8;
			}
			if (p_2[14 - i] == '1')
			{
				p_0[num2] = (p_0[num4] = 65);
			}
			else
			{
				p_0[num2] = (p_0[num4] = 64);
			}
		}
	}

	private string mth_1349()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (3u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num = fld_1007.Length;
		int num2;
		if (3u != 0)
		{
			num2 = num;
		}
		int i;
		if (3u != 0)
		{
			i = 0;
		}
		for (; i < num2; i++)
		{
			stringBuilder2.Append(mth_613(fld_1007[i], 8));
		}
		return stringBuilder2.ToString();
	}

	private int mth_1350(char p_0)
	{
		char c = p_0;
		_ = 6;
		if (2 == 0)
		{
		}
		if (c != '1')
		{
			return 32;
		}
		return 33;
	}

	private int mth_1351(int p_0, int p_1)
	{
		_ = 0;
		if (6 == 0)
		{
		}
		if (p_0 >= 1)
		{
			_ = 8;
			if (7 == 0)
			{
			}
			if (p_0 <= 9)
			{
				_ = 7;
				if (false)
				{
				}
				if (p_1 == 2)
				{
					return 10;
				}
				if (p_1 == 1)
				{
					return 9;
				}
				return 8;
			}
		}
		if (p_0 >= 10 && p_0 <= 26)
		{
			return p_1 switch
			{
				2 => 12,
				1 => 11,
				3 => 16,
				_ => 10,
			};
		}
		if (p_0 >= 27 && p_0 <= 40)
		{
			return p_1 switch
			{
				2 => 14,
				1 => 13,
				3 => 16,
				_ => 12,
			};
		}
		return -1;
	}

	private int mth_1352(int p_0)
	{
		int num = fld_1011[p_0];
		int num2;
		if (4u != 0)
		{
			num2 = num;
		}
		if (fld_1003 == -1)
		{
			if (mth_611(num2))
			{
				return 3;
			}
			if (mth_602(num2))
			{
				return 4;
			}
			if (mth_610(num2))
			{
				return 1;
			}
			return 2;
		}
		if (fld_1003 == 3)
		{
			if (mth_602(num2))
			{
				return 4;
			}
			if (mth_1353(p_0))
			{
				return 1;
			}
			if (mth_1354(p_0))
			{
				return 2;
			}
			return 3;
		}
		if (fld_1003 == 1)
		{
			if (mth_602(num2))
			{
				return 4;
			}
			if (mth_611(num2))
			{
				return 3;
			}
			if (mth_1355(p_0))
			{
				return 2;
			}
			return 1;
		}
		if (fld_1003 == 4)
		{
			if (mth_611(num2))
			{
				return 3;
			}
			if (mth_610(num2) || num2 == 1001)
			{
				return 1;
			}
			if (mth_604(num2))
			{
				return 2;
			}
			return 3;
		}
		if (mth_602(num2))
		{
			return 4;
		}
		if (mth_611(num2))
		{
			return 3;
		}
		if (mth_610(num2) || num2 == 1001)
		{
			return 1;
		}
		return 2;
	}

	private bool mth_1353(int p_0)
	{
		int num;
		if (6u != 0)
		{
			num = 0;
		}
		int num2 = fld_1011.Length;
		int num3 = default;
		if (0 == 0)
		{
			num3 = num2;
		}
		int i;
		if (8u != 0)
		{
			i = p_0;
		}
		for (; i < num3; i++)
		{
			if (num >= 11)
			{
				break;
			}
			if (!mth_610(fld_1011[i]))
			{
				break;
			}
			num++;
		}
		return num >= 11;
	}

	private bool mth_1354(int p_0)
	{
		_ = 0;
		if (7 == 0)
		{
		}
		_ = 5;
		if (4 == 0)
		{
		}
		return mth_1356(p_0, 6);
	}

	private bool mth_1355(int p_0)
	{
		_ = 2;
		if (3 == 0)
		{
		}
		_ = 7;
		if (-1 == 0)
		{
		}
		return mth_1356(p_0, 13);
	}

	private bool mth_1356(int p_0, int p_1)
	{
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		int num2 = fld_1011.Length;
		int num3;
		if (6u != 0)
		{
			num3 = num2;
		}
		int i;
		if (5u != 0)
		{
			i = p_0;
		}
		for (; i < num3; i++)
		{
			if (num >= p_1)
			{
				break;
			}
			if (!mth_604(fld_1011[i]))
			{
				break;
			}
			num++;
		}
		return num >= p_1;
	}

	private string mth_1357(int p_0)
	{
		int[] array = new int[34];
		if (7u != 0)
		{
			__RvaInit.Load(array, "947C0000BC850000999A0000D3A40000F6BB000062C7000047D800000DE6000028F90000780B01005D140100172A010032350100A649010083560100C9680100EC770100C48E0100E1910100ABAF01008EB001001ACC01003FD3010075ED010050F20100D5090200F0160200BA2802009F3702000B4B02002E540200646A020041750200698C0200");
		}
		int[] array2;
		if (3u != 0)
		{
			array2 = array;
		}
		return mth_613(array2[p_0 - 7], 18);
	}
}
