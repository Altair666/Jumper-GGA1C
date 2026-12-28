using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T146 : T172
{
	private static readonly int[] fld_1024;

	private static readonly int[][] fld_1025;

	private static readonly int[] fld_1026;

	protected int fld_1027;

	protected int fld_1028;

	protected List<int> fld_1029;

	protected List<int> fld_1030;

	protected int fld_1031;

	protected int fld_1032;

	protected int[] fld_1033;

	protected int[] fld_1034;

	protected int fld_1035;

	private double fld_1036;

	protected Encoding fld_1037;

	protected string fld_1038;

	private int[] fld_1039;

	protected double fld_1040;

	private HanXinCodeEncoding fld_1041;

	private HanXinCodeVersion fld_1042;

	protected HanXinCodeErrorCorrectionLevel fld_1043;

	protected bool fld_1044;

	private List<int> fld_1045;

	private List<int> fld_1046;

	private List<int> fld_1047;

	private List<int> fld_1048;

	public T146()
	{
		if (8u != 0)
		{
			fld_1027 = -1;
		}
		if (uint.MaxValue != 0)
		{
			fld_1028 = -1;
		}
		List<int> list = new List<int>();
		if (0 == 0)
		{
			fld_1029 = list;
		}
		fld_1037 = Encoding.GetEncoding("ISO-8859-1");
		fld_1038 = "ISO-8859-1";
		fld_1040 = 0.02;
		fld_1043 = HanXinCodeErrorCorrectionLevel.fld_1791;
		fld_1045 = new List<int>();
		fld_1046 = new List<int>();
		fld_1047 = new List<int>();
		fld_1048 = new List<int>();
	}

	static T146()
	{
		int[] array = new int[85];
		if (5u != 0)
		{
			__RvaInit.Load(array, "000000001900000025000000320000003600000045000000540000006400000075000000880000009B000000A1000000B5000000CB000000E1000000F9000000110100002B01000045010000610100007D0100009B010000A6010000C5010000E501000006020000280200004B0200006F02000094020000BA020000E1020000F20200001A030000440300006E0300009A030000C6030000F303000022040000510400006604000097040000C8040000FB0400002F050000640500009A050000D1050000E9050000210600005C06000096060000D10600000D0700004B07000089070000C8070000E50700002608000067080000AA080000EE0800003309000079090000C0090000E0090000280A0000710A0000BD0A0000080B0000540B0000A10B0000F00B00003F0C0000630C0000B40C0000060D0000580D0000AC0D0000010E0000570E0000AE0E0000D60E00002E0F0000");
		}
		if (7u != 0)
		{
			fld_1024 = array;
		}
		int[][] array2 = new int[336][];
		int[] array3 = new int[3];
		if (true)
		{
			__RvaInit.Load(array3, "010000001500000004000000");
		}
		array2[0] = array3;
		int[] array4 = new int[3];
		if (5u != 0)
		{
			__RvaInit.Load(array4, "010000001100000008000000");
		}
		array2[1] = array4;
		int[] array5 = new int[3];
		if (3u != 0)
		{
			__RvaInit.Load(array5, "010000000D0000000C000000");
		}
		array2[2] = array5;
		int[] array6 = new int[3];
		if (8u != 0)
		{
			__RvaInit.Load(array6, "010000000900000010000000");
		}
		array2[3] = array6;
		int[] array7 = new int[3];
		if (2u != 0)
		{
			__RvaInit.Load(array7, "010000001F00000006000000");
		}
		array2[4] = array7;
		int[] array8 = new int[3];
		if (8u != 0)
		{
			__RvaInit.Load(array8, "01000000190000000C000000");
		}
		array2[5] = array8;
		int[] array9 = new int[3];
		if (8u != 0)
		{
			__RvaInit.Load(array9, "010000001300000012000000");
		}
		array2[6] = array9;
		int[] array10 = new int[3];
		if (0 == 0)
		{
			__RvaInit.Load(array10, "010000000F00000016000000");
		}
		array2[7] = array10;
		array2[8] = new int[3] { 1, 42, 8 };
		array2[9] = new int[3] { 1, 34, 16 };
		array2[10] = new int[3] { 1, 26, 24 };
		array2[11] = new int[3] { 1, 20, 30 };
		array2[12] = new int[3] { 1, 46, 8 };
		array2[13] = new int[3] { 1, 38, 16 };
		array2[14] = new int[3] { 1, 30, 24 };
		array2[15] = new int[3] { 1, 22, 32 };
		array2[16] = new int[3] { 1, 57, 12 };
		array2[17] = new int[3] { 1, 49, 20 };
		array2[18] = new int[3] { 1, 37, 32 };
		array2[19] = new int[6] { 1, 14, 20, 1, 13, 22 };
		array2[20] = new int[3] { 1, 70, 14 };
		array2[21] = new int[3] { 1, 58, 26 };
		array2[22] = new int[6] { 1, 24, 20, 1, 22, 18 };
		array2[23] = new int[6] { 1, 16, 24, 1, 18, 26 };
		array2[24] = new int[3] { 1, 84, 16 };
		array2[25] = new int[3] { 1, 70, 30 };
		array2[26] = new int[6] { 1, 26, 22, 1, 28, 24 };
		array2[27] = new int[6] { 2, 14, 20, 1, 12, 20 };
		array2[28] = new int[3] { 1, 99, 18 };
		array2[29] = new int[6] { 1, 40, 18, 1, 41, 18 };
		array2[30] = new int[6] { 1, 31, 26, 1, 32, 28 };
		array2[31] = new int[6] { 2, 16, 24, 1, 15, 22 };
		array2[32] = new int[3] { 1, 114, 22 };
		array2[33] = new int[3] { 2, 48, 20 };
		array2[34] = new int[6] { 2, 24, 20, 1, 26, 22 };
		array2[35] = new int[6] { 2, 18, 28, 1, 18, 26 };
		array2[36] = new int[3] { 1, 131, 24 };
		array2[37] = new int[6] { 1, 52, 22, 1, 57, 24 };
		array2[38] = new int[6] { 2, 27, 24, 1, 29, 24 };
		array2[39] = new int[6] { 2, 21, 32, 1, 19, 30 };
		array2[40] = new int[3] { 1, 135, 26 };
		array2[41] = new int[6] { 1, 56, 24, 1, 57, 24 };
		array2[42] = new int[6] { 2, 28, 24, 1, 31, 26 };
		array2[43] = new int[6] { 2, 22, 32, 1, 21, 32 };
		array2[44] = new int[3] { 1, 153, 28 };
		array2[45] = new int[6] { 1, 62, 26, 1, 65, 28 };
		array2[46] = new int[6] { 2, 32, 28, 1, 33, 28 };
		array2[47] = new int[6] { 3, 17, 26, 1, 22, 30 };
		array2[48] = new int[6] { 1, 86, 16, 1, 85, 16 };
		array2[49] = new int[6] { 1, 71, 30, 1, 72, 30 };
		array2[50] = new int[6] { 2, 37, 32, 1, 35, 30 };
		array2[51] = new int[6] { 3, 20, 30, 1, 21, 32 };
		array2[52] = new int[6] { 1, 94, 18, 1, 95, 18 };
		array2[53] = new int[6] { 2, 51, 22, 1, 55, 24 };
		array2[54] = new int[6] { 3, 30, 26, 1, 31, 26 };
		array2[55] = new int[6] { 4, 18, 28, 1, 17, 24 };
		array2[56] = new int[6] { 1, 104, 20, 1, 105, 20 };
		array2[57] = new int[6] { 2, 57, 24, 1, 61, 26 };
		array2[58] = new int[6] { 3, 33, 28, 1, 36, 30 };
		array2[59] = new int[6] { 4, 20, 30, 1, 19, 30 };
		array2[60] = new int[6] { 1, 115, 22, 1, 114, 22 };
		array2[61] = new int[6] { 2, 65, 28, 1, 61, 26 };
		array2[62] = new int[6] { 3, 38, 32, 1, 33, 30 };
		array2[63] = new int[6] { 5, 19, 28, 1, 14, 24 };
		array2[64] = new int[6] { 1, 126, 24, 1, 125, 24 };
		array2[65] = new int[6] { 2, 70, 30, 1, 69, 30 };
		array2[66] = new int[6] { 4, 33, 28, 1, 29, 26 };
		array2[67] = new int[6] { 5, 20, 30, 1, 19, 30 };
		array2[68] = new int[6] { 1, 136, 26, 1, 137, 26 };
		array2[69] = new int[6] { 3, 56, 24, 1, 59, 26 };
		array2[70] = new int[3] { 5, 35, 30 };
		array2[71] = new int[6] { 6, 18, 28, 1, 21, 28 };
		array2[72] = new int[6] { 1, 148, 28, 1, 149, 28 };
		array2[73] = new int[6] { 3, 61, 26, 1, 64, 28 };
		array2[74] = new int[6] { 7, 24, 20, 1, 23, 22 };
		array2[75] = new int[6] { 6, 20, 30, 1, 21, 32 };
		array2[76] = new int[3] { 3, 107, 20 };
		array2[77] = new int[6] { 3, 65, 28, 1, 72, 30 };
		array2[78] = new int[6] { 7, 26, 22, 1, 23, 22 };
		array2[79] = new int[6] { 7, 19, 28, 1, 20, 32 };
		array2[80] = new int[3] { 3, 115, 22 };
		array2[81] = new int[6] { 4, 56, 24, 1, 63, 28 };
		array2[82] = new int[6] { 7, 28, 24, 1, 25, 22 };
		array2[83] = new int[6] { 8, 18, 28, 1, 21, 22 };
		array2[84] = new int[6] { 2, 116, 22, 1, 122, 24 };
		array2[85] = new int[6] { 4, 56, 24, 1, 72, 30 };
		array2[86] = new int[6] { 7, 28, 24, 1, 32, 26 };
		array2[87] = new int[6] { 8, 18, 28, 1, 24, 30 };
		array2[88] = new int[3] { 3, 127, 24 };
		array2[89] = new int[6] { 5, 51, 22, 1, 62, 26 };
		array2[90] = new int[6] { 7, 30, 26, 1, 35, 26 };
		array2[91] = new int[6] { 8, 20, 30, 1, 21, 32 };
		array2[92] = new int[6] { 2, 135, 26, 1, 137, 26 };
		array2[93] = new int[6] { 5, 56, 24, 1, 59, 26 };
		array2[94] = new int[6] { 7, 33, 28, 1, 30, 28 };
		array2[95] = new int[6] { 11, 16, 24, 1, 19, 26 };
		array2[96] = new int[6] { 3, 105, 20, 1, 121, 22 };
		array2[97] = new int[6] { 5, 61, 26, 1, 57, 26 };
		array2[98] = new int[6] { 9, 28, 24, 1, 28, 22 };
		array2[99] = new int[6] { 10, 19, 28, 1, 18, 30 };
		array2[100] = new int[6] { 2, 157, 30, 1, 150, 28 };
		array2[101] = new int[6] { 5, 65, 28, 1, 61, 26 };
		array2[102] = new int[6] { 8, 33, 28, 1, 34, 30 };
		array2[103] = new int[6] { 10, 19, 28, 2, 15, 26 };
		array2[104] = new int[6] { 3, 126, 24, 1, 115, 22 };
		array2[105] = new int[6] { 7, 51, 22, 1, 54, 22 };
		array2[106] = new int[6] { 8, 35, 30, 1, 37, 30 };
		array2[107] = new int[6] { 15, 15, 22, 1, 10, 22 };
		array2[108] = new int[6] { 4, 105, 20, 1, 103, 20 };
		array2[109] = new int[6] { 7, 56, 24, 1, 45, 18 };
		array2[110] = new int[6] { 10, 31, 26, 1, 27, 26 };
		array2[111] = new int[9] { 10, 17, 26, 3, 20, 28, 1, 21, 28 };
		array2[112] = new int[6] { 3, 139, 26, 1, 137, 28 };
		array2[113] = new int[6] { 6, 66, 28, 1, 66, 30 };
		array2[114] = new int[6] { 9, 36, 30, 1, 34, 32 };
		array2[115] = new int[6] { 13, 19, 28, 1, 17, 32 };
		array2[116] = new int[6] { 6, 84, 16, 1, 82, 16 };
		array2[117] = new int[6] { 6, 70, 30, 1, 68, 30 };
		array2[118] = new int[9] { 7, 35, 30, 3, 33, 28, 1, 32, 28 };
		array2[119] = new int[6] { 13, 20, 30, 1, 20, 28 };
		array2[120] = new int[6] { 5, 105, 20, 1, 94, 18 };
		array2[121] = new int[6] { 6, 74, 32, 1, 71, 30 };
		array2[122] = new int[6] { 11, 33, 28, 1, 34, 32 };
		array2[123] = new int[6] { 13, 19, 28, 3, 16, 26 };
		array2[124] = new int[6] { 4, 127, 24, 1, 126, 24 };
		array2[125] = new int[6] { 7, 66, 28, 1, 66, 30 };
		array2[126] = new int[9] { 12, 30, 24, 1, 24, 28, 1, 24, 30 };
		array2[127] = new int[6] { 15, 19, 28, 1, 17, 32 };
		array2[128] = new int[6] { 7, 84, 16, 1, 78, 16 };
		array2[129] = new int[6] { 7, 70, 30, 1, 66, 28 };
		array2[130] = new int[6] { 12, 33, 28, 1, 32, 30 };
		array2[131] = new int[6] { 14, 21, 32, 1, 24, 28 };
		array2[132] = new int[6] { 5, 117, 22, 1, 117, 24 };
		array2[133] = new int[6] { 8, 66, 28, 1, 58, 26 };
		array2[134] = new int[6] { 11, 38, 32, 1, 34, 32 };
		array2[135] = new int[6] { 15, 20, 30, 2, 17, 26 };
		array2[136] = new int[6] { 4, 148, 28, 1, 146, 28 };
		array2[137] = new int[6] { 8, 68, 30, 1, 70, 24 };
		array2[138] = new int[6] { 10, 36, 32, 3, 38, 28 };
		array2[139] = new int[6] { 16, 19, 28, 3, 16, 26 };
		array2[140] = new int[6] { 4, 126, 24, 2, 135, 26 };
		array2[141] = new int[6] { 8, 70, 28, 2, 43, 26 };
		array2[142] = new int[6] { 13, 32, 28, 2, 41, 30 };
		array2[143] = new int[6] { 17, 19, 28, 3, 15, 26 };
		array2[144] = new int[6] { 5, 136, 26, 1, 132, 24 };
		array2[145] = new int[9] { 5, 67, 30, 4, 68, 28, 1, 69, 28 };
		array2[146] = new int[6] { 14, 35, 30, 1, 32, 24 };
		array2[147] = new int[9] { 18, 18, 26, 3, 16, 28, 1, 14, 28 };
		array2[148] = new int[6] { 3, 142, 26, 3, 141, 28 };
		array2[149] = new int[9] { 8, 70, 30, 1, 73, 32, 1, 74, 32 };
		array2[150] = new int[9] { 12, 34, 30, 3, 34, 26, 1, 35, 28 };
		array2[151] = new int[6] { 18, 21, 32, 1, 27, 30 };
		array2[152] = new int[9] { 5, 116, 22, 2, 103, 20, 1, 102, 20 };
		array2[153] = new int[6] { 9, 74, 32, 1, 74, 30 };
		array2[154] = new int[9] { 14, 34, 28, 2, 32, 32, 1, 32, 30 };
		array2[155] = new int[6] { 19, 21, 32, 1, 25, 26 };
		array2[156] = new int[6] { 7, 116, 22, 1, 117, 22 };
		array2[157] = new int[6] { 11, 65, 28, 1, 58, 24 };
		array2[158] = new int[6] { 15, 38, 32, 1, 27, 28 };
		array2[159] = new int[9] { 20, 20, 30, 1, 20, 32, 1, 21, 32 };
		array2[160] = new int[6] { 6, 136, 26, 1, 130, 24 };
		array2[161] = new int[6] { 11, 66, 28, 1, 62, 30 };
		array2[162] = new int[9] { 14, 34, 28, 3, 34, 32, 1, 30, 30 };
		array2[163] = new int[9] { 18, 20, 30, 3, 20, 28, 2, 15, 26 };
		array2[164] = new int[9] { 5, 105, 20, 2, 115, 22, 2, 116, 22 };
		array2[165] = new int[6] { 10, 75, 32, 1, 73, 32 };
		array2[166] = new int[6] { 16, 38, 32, 1, 27, 28 };
		array2[167] = new int[9] { 22, 19, 28, 2, 16, 30, 1, 19, 30 };
		array2[168] = new int[6] { 6, 147, 28, 1, 146, 28 };
		array2[169] = new int[6] { 11, 66, 28, 2, 65, 30 };
		array2[170] = new int[6] { 18, 33, 28, 2, 33, 30 };
		array2[171] = new int[6] { 22, 21, 32, 1, 28, 30 };
		array2[172] = new int[6] { 6, 116, 22, 3, 125, 24 };
		array2[173] = new int[6] { 11, 75, 32, 1, 68, 30 };
		array2[174] = new int[9] { 13, 35, 28, 6, 34, 32, 1, 30, 30 };
		array2[175] = new int[6] { 23, 21, 32, 1, 26, 30 };
		array2[176] = new int[6] { 7, 105, 20, 4, 95, 18 };
		array2[177] = new int[9] { 12, 67, 28, 1, 63, 30, 1, 62, 32 };
		array2[178] = new int[6] { 21, 31, 26, 2, 33, 32 };
		array2[179] = new int[6] { 23, 21, 32, 2, 24, 30 };
		array2[180] = new int[3] { 10, 116, 22 };
		array2[181] = new int[6] { 12, 74, 32, 1, 78, 30 };
		array2[182] = new int[9] { 18, 37, 32, 1, 39, 30, 1, 41, 28 };
		array2[183] = new int[6] { 25, 21, 32, 1, 27, 28 };
		array2[184] = new int[9] { 5, 126, 24, 4, 115, 22, 1, 114, 22 };
		array2[185] = new int[9] { 12, 67, 28, 2, 66, 32, 1, 68, 30 };
		array2[186] = new int[6] { 21, 35, 30, 1, 39, 30 };
		array2[187] = new int[6] { 26, 21, 32, 1, 28, 28 };
		array2[188] = new int[6] { 9, 126, 24, 1, 117, 22 };
		array2[189] = new int[6] { 13, 75, 32, 1, 68, 30 };
		array2[190] = new int[6] { 20, 35, 30, 3, 35, 28 };
		array2[191] = new int[6] { 27, 21, 32, 1, 28, 30 };
		array2[192] = new int[6] { 9, 126, 24, 1, 137, 26 };
		array2[193] = new int[6] { 13, 71, 30, 2, 68, 32 };
		array2[194] = new int[9] { 20, 37, 32, 1, 39, 28, 1, 38, 28 };
		array2[195] = new int[6] { 24, 20, 32, 5, 25, 28 };
		array2[196] = new int[6] { 8, 147, 28, 1, 141, 28 };
		array2[197] = new int[9] { 10, 73, 32, 4, 74, 30, 1, 73, 30 };
		array2[198] = new int[9] { 16, 36, 32, 6, 39, 30, 1, 37, 30 };
		array2[199] = new int[6] { 27, 21, 32, 3, 20, 26 };
		array2[200] = new int[6] { 9, 137, 26, 1, 135, 26 };
		array2[201] = new int[6] { 12, 70, 30, 4, 75, 32 };
		array2[202] = new int[6] { 24, 35, 30, 1, 40, 28 };
		array2[203] = new int[6] { 23, 20, 32, 8, 24, 30 };
		array2[204] = new int[6] { 14, 95, 18, 1, 86, 18 };
		array2[205] = new int[6] { 13, 73, 32, 3, 77, 30 };
		array2[206] = new int[6] { 24, 35, 30, 2, 35, 28 };
		array2[207] = new int[9] { 26, 21, 32, 5, 21, 30, 1, 23, 30 };
		array2[208] = new int[6] { 9, 147, 28, 1, 142, 28 };
		array2[209] = new int[9] { 10, 73, 30, 6, 70, 32, 1, 71, 32 };
		array2[210] = new int[6] { 25, 35, 30, 2, 34, 26 };
		array2[211] = new int[6] { 29, 21, 32, 4, 22, 30 };
		array2[212] = new int[6] { 11, 126, 24, 1, 131, 24 };
		array2[213] = new int[6] { 16, 74, 32, 1, 79, 30 };
		array2[214] = new int[6] { 25, 38, 32, 1, 25, 30 };
		array2[215] = new int[6] { 33, 21, 32, 1, 28, 28 };
		array2[216] = new int[6] { 14, 105, 20, 1, 99, 18 };
		array2[217] = new int[6] { 19, 65, 28, 1, 72, 28 };
		array2[218] = new int[9] { 24, 37, 32, 2, 40, 30, 1, 41, 30 };
		array2[219] = new int[6] { 31, 21, 32, 4, 24, 32 };
		array2[220] = new int[6] { 10, 147, 28, 1, 151, 28 };
		array2[221] = new int[9] { 15, 71, 30, 3, 71, 32, 1, 73, 32 };
		array2[222] = new int[9] { 24, 37, 32, 3, 38, 30, 1, 39, 30 };
		array2[223] = new int[6] { 36, 19, 30, 3, 29, 26 };
		array2[224] = new int[6] { 15, 105, 20, 1, 99, 18 };
		array2[225] = new int[6] { 19, 70, 30, 1, 64, 28 };
		array2[226] = new int[6] { 27, 38, 32, 2, 25, 26 };
		array2[227] = new int[6] { 38, 20, 30, 2, 18, 28 };
		array2[228] = new int[9] { 14, 105, 20, 1, 113, 22, 1, 114, 22 };
		array2[229] = new int[6] { 17, 67, 30, 3, 92, 32 };
		array2[230] = new int[6] { 30, 35, 30, 1, 41, 30 };
		array2[231] = new int[9] { 36, 21, 32, 1, 26, 30, 1, 27, 30 };
		array2[232] = new int[6] { 11, 146, 28, 1, 146, 26 };
		array2[233] = new int[6] { 20, 70, 30, 1, 60, 26 };
		array2[234] = new int[6] { 29, 38, 32, 1, 24, 32 };
		array2[235] = new int[6] { 40, 20, 30, 2, 17, 26 };
		array2[236] = new int[9] { 3, 137, 26, 1, 136, 26, 10, 126, 24 };
		array2[237] = new int[6] { 22, 65, 28, 1, 75, 30 };
		array2[238] = new int[6] { 30, 37, 32, 1, 51, 30 };
		array2[239] = new int[6] { 42, 20, 30, 1, 21, 30 };
		array2[240] = new int[9] { 12, 126, 24, 2, 118, 22, 1, 116, 22 };
		array2[241] = new int[9] { 19, 74, 32, 1, 74, 30, 1, 72, 28 };
		array2[242] = new int[6] { 30, 38, 32, 2, 29, 30 };
		array2[243] = new int[9] { 39, 20, 32, 2, 37, 26, 1, 38, 26 };
		array2[244] = new int[6] { 12, 126, 24, 3, 136, 26 };
		array2[245] = new int[6] { 21, 70, 30, 2, 65, 28 };
		array2[246] = new int[6] { 34, 35, 30, 1, 44, 32 };
		array2[247] = new int[9] { 42, 20, 30, 2, 19, 28, 2, 18, 28 };
		array2[248] = new int[9] { 12, 126, 24, 3, 117, 22, 1, 116, 22 };
		array2[249] = new int[6] { 25, 61, 26, 2, 62, 28 };
		array2[250] = new int[9] { 34, 35, 30, 1, 40, 32, 1, 41, 32 };
		array2[251] = new int[9] { 45, 20, 30, 1, 20, 32, 1, 21, 32 };
		array2[252] = new int[9] { 15, 105, 20, 2, 115, 22, 2, 116, 22 };
		array2[253] = new int[6] { 25, 65, 28, 1, 72, 28 };
		array2[254] = new int[9] { 18, 35, 30, 17, 37, 32, 1, 50, 32 };
		array2[255] = new int[9] { 42, 20, 30, 6, 19, 28, 1, 15, 28 };
		array2[256] = new int[6] { 19, 105, 20, 1, 101, 20 };
		array2[257] = new int[6] { 33, 51, 22, 1, 65, 22 };
		array2[258] = new int[6] { 40, 33, 28, 1, 28, 28 };
		array2[259] = new int[6] { 49, 20, 30, 1, 18, 28 };
		array2[260] = new int[6] { 18, 105, 20, 2, 117, 22 };
		array2[261] = new int[6] { 26, 65, 28, 1, 80, 30 };
		array2[262] = new int[9] { 35, 35, 30, 3, 35, 28, 1, 36, 28 };
		array2[263] = new int[6] { 52, 18, 28, 2, 38, 30 };
		array2[264] = new int[3] { 26, 84, 16 };
		array2[265] = new int[3] { 26, 70, 30 };
		array2[266] = new int[6] { 45, 31, 26, 1, 9, 26 };
		array2[267] = new int[3] { 52, 20, 30 };
		array2[268] = new int[9] { 16, 126, 24, 1, 114, 22, 1, 115, 22 };
		array2[269] = new int[9] { 23, 70, 30, 3, 65, 28, 1, 66, 28 };
		array2[270] = new int[6] { 40, 35, 30, 1, 43, 30 };
		array2[271] = new int[9] { 46, 20, 30, 7, 19, 28, 1, 16, 28 };
		array2[272] = new int[6] { 19, 116, 22, 1, 105, 22 };
		array2[273] = new int[9] { 20, 70, 30, 7, 66, 28, 1, 63, 28 };
		array2[274] = new int[9] { 40, 35, 30, 1, 42, 32, 1, 43, 32 };
		array2[275] = new int[6] { 54, 20, 30, 1, 19, 30 };
		array2[276] = new int[6] { 17, 126, 24, 2, 115, 22 };
		array2[277] = new int[6] { 24, 70, 30, 4, 74, 32 };
		array2[278] = new int[6] { 48, 31, 26, 2, 18, 26 };
		array2[279] = new int[9] { 54, 19, 28, 6, 15, 26, 1, 14, 26 };
		array2[280] = new int[3] { 29, 84, 16 };
		array2[281] = new int[3] { 29, 70, 30 };
		array2[282] = new int[9] { 6, 34, 30, 3, 36, 30, 38, 33, 28 };
		array2[283] = new int[3] { 58, 20, 30 };
		array2[284] = new int[6] { 16, 147, 28, 1, 149, 28 };
		array2[285] = new int[6] { 31, 66, 28, 1, 37, 26 };
		array2[286] = new int[6] { 48, 33, 28, 1, 23, 26 };
		array2[287] = new int[9] { 53, 20, 30, 6, 19, 28, 1, 17, 28 };
		array2[288] = new int[6] { 20, 115, 22, 2, 134, 24 };
		array2[289] = new int[9] { 29, 66, 28, 2, 56, 26, 2, 57, 26 };
		array2[290] = new int[6] { 45, 36, 30, 2, 15, 28 };
		array2[291] = new int[6] { 59, 20, 30, 2, 21, 32 };
		array2[292] = new int[6] { 17, 147, 28, 1, 134, 26 };
		array2[293] = new int[6] { 26, 70, 30, 5, 75, 32 };
		array2[294] = new int[6] { 47, 35, 30, 1, 48, 32 };
		array2[295] = new int[9] { 64, 18, 28, 2, 33, 30, 1, 35, 30 };
		array2[296] = new int[6] { 22, 115, 22, 1, 133, 24 };
		array2[297] = new int[6] { 33, 65, 28, 1, 74, 28 };
		array2[298] = new int[9] { 43, 36, 30, 5, 27, 28, 1, 30, 28 };
		array2[299] = new int[9] { 57, 20, 30, 5, 21, 32, 1, 24, 32 };
		array2[300] = new int[6] { 18, 136, 26, 2, 142, 26 };
		array2[301] = new int[6] { 33, 66, 28, 2, 49, 26 };
		array2[302] = new int[6] { 48, 35, 30, 2, 38, 28 };
		array2[303] = new int[6] { 64, 20, 30, 1, 20, 32 };
		array2[304] = new int[9] { 19, 126, 24, 2, 135, 26, 1, 136, 26 };
		array2[305] = new int[9] { 32, 66, 28, 2, 55, 26, 2, 56, 26 };
		array2[306] = new int[6] { 49, 36, 30, 2, 18, 32 };
		array2[307] = new int[9] { 65, 18, 28, 5, 27, 30, 1, 29, 30 };
		array2[308] = new int[6] { 20, 137, 26, 1, 130, 26 };
		array2[309] = new int[6] { 30, 75, 32, 2, 71, 32 };
		array2[310] = new int[6] { 46, 35, 30, 6, 39, 32 };
		array2[311] = new int[6] { 3, 12, 30, 70, 19, 28 };
		array2[312] = new int[3] { 20, 147, 28 };
		array2[313] = new int[3] { 35, 70, 30 };
		array2[314] = new int[6] { 49, 35, 30, 5, 35, 28 };
		array2[315] = new int[3] { 70, 20, 30 };
		array2[316] = new int[6] { 21, 136, 26, 1, 155, 28 };
		array2[317] = new int[9] { 34, 70, 30, 1, 64, 28, 1, 65, 28 };
		array2[318] = new int[6] { 54, 35, 30, 1, 45, 30 };
		array2[319] = new int[9] { 68, 20, 30, 3, 18, 28, 1, 19, 28 };
		array2[320] = new int[9] { 19, 126, 24, 5, 115, 22, 1, 114, 22 };
		array2[321] = new int[9] { 33, 70, 30, 3, 65, 28, 1, 64, 28 };
		array2[322] = new int[9] { 52, 35, 30, 3, 41, 32, 1, 40, 32 };
		array2[323] = new int[9] { 67, 20, 30, 5, 21, 32, 1, 24, 32 };
		array2[324] = new int[6] { 2, 150, 28, 21, 136, 26 };
		array2[325] = new int[6] { 32, 70, 30, 6, 65, 28 };
		array2[326] = new int[6] { 52, 38, 32, 2, 27, 32 };
		array2[327] = new int[6] { 73, 20, 30, 2, 22, 32 };
		array2[328] = new int[6] { 21, 126, 24, 4, 136, 26 };
		array2[329] = new int[6] { 30, 74, 32, 6, 73, 30 };
		array2[330] = new int[6] { 54, 35, 30, 4, 40, 32 };
		array2[331] = new int[6] { 75, 20, 30, 1, 20, 28 };
		array2[332] = new int[6] { 30, 105, 20, 1, 114, 22 };
		array2[333] = new int[6] { 3, 45, 22, 55, 47, 20 };
		array2[334] = new int[6] { 2, 26, 26, 62, 33, 28 };
		array2[335] = new int[6] { 79, 18, 28, 4, 33, 30 };
		fld_1025 = array2;
		fld_1026 = new int[243]
		{
			0, 14, 1, 0, 16, 1, 0, 16, 1, 0,
			17, 1, 0, 18, 1, 0, 19, 1, 0, 20,
			1, 15, 14, 2, 15, 15, 2, 15, 16, 2,
			17, 16, 2, 17, 17, 2, 19, 17, 2, 19,
			18, 2, 19, 19, 2, 19, 20, 2, 21, 20,
			2, 21, 21, 2, 17, 16, 3, 16, 17, 3,
			18, 17, 3, 17, 18, 3, 19, 18, 3, 18,
			19, 3, 20, 19, 3, 19, 20, 3, 21, 20,
			3, 20, 21, 3, 17, 17, 4, 19, 17, 4,
			17, 18, 4, 19, 18, 4, 17, 19, 4, 19,
			19, 4, 21, 19, 4, 19, 20, 4, 21, 20,
			4, 18, 17, 5, 20, 17, 5, 17, 18, 5,
			19, 18, 5, 21, 18, 5, 18, 19, 5, 20,
			19, 5, 22, 19, 5, 17, 17, 6, 19, 17,
			6, 15, 18, 6, 17, 18, 6, 19, 18, 6,
			21, 18, 6, 17, 19, 6, 19, 19, 6, 21,
			19, 6, 18, 17, 7, 20, 17, 7, 15, 18,
			7, 17, 18, 7, 19, 18, 7, 21, 18, 7,
			16, 19, 7, 18, 19, 7, 17, 17, 8, 19,
			17, 8, 21, 17, 8, 15, 18, 8, 17, 18,
			8, 19, 18, 8, 21, 18, 8, 15, 19, 8,
			17, 19, 8, 18, 17, 9, 20, 17, 9, 22,
			17, 9, 15, 18, 9, 17, 18, 9, 19, 18,
			9, 21, 18, 9, 23, 18, 9, 17, 17, 10,
			19, 17, 10
		};
	}

	public string mth_635()
	{
		_ = 1;
		if (5 == 0)
		{
		}
		return fld_1038;
	}

	public void mth_636(string p_0)
	{
		if (8u != 0)
		{
			fld_1038 = p_0;
		}
		try
		{
			Encoding encoding = Encoding.GetEncoding(p_0);
			if (7u != 0)
			{
				fld_1037 = encoding;
			}
		}
		catch
		{
			try
			{
				Encoding encoding2 = Encoding.GetEncoding(int.Parse(p_0));
				if (0 == 0)
				{
					fld_1037 = encoding2;
				}
			}
			catch
			{
				fld_1037 = Encoding.GetEncoding("ISO-8859-1");
			}
		}
	}

	public double mth_637()
	{
		_ = 0;
		if (7 == 0)
		{
		}
		return fld_1040;
	}

	public void mth_638(double p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1040 = p_0;
		}
	}

	public HanXinCodeEncoding mth_639()
	{
		_ = 4;
		if (5 == 0)
		{
		}
		return fld_1041;
	}

	public void mth_640(HanXinCodeEncoding p_0)
	{
		if (6u != 0)
		{
			fld_1041 = p_0;
		}
	}

	public HanXinCodeVersion mth_641()
	{
		_ = 3;
		if (-1 == 0)
		{
		}
		return fld_1042;
	}

	public void mth_642(HanXinCodeVersion p_0)
	{
		if (0 == 0)
		{
			fld_1042 = p_0;
		}
	}

	public HanXinCodeErrorCorrectionLevel mth_643()
	{
		_ = 7;
		if (7 == 0)
		{
		}
		return fld_1043;
	}

	public void mth_644(HanXinCodeErrorCorrectionLevel p_0)
	{
		if (2u != 0)
		{
			fld_1043 = p_0;
		}
	}

	public bool mth_645()
	{
		_ = 4;
		if (1 == 0)
		{
		}
		return fld_1044;
	}

	public void mth_646(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_1044 = flag;
		}
	}

	public override bool mth_1251()
	{
		return true;
	}

	protected void mth_648(string p_0)
	{
		if (string.IsNullOrEmpty(p_0))
		{
			return;
		}
		if (mth_645())
		{
			List<int> list = new List<int>();
			List<int> list2 = default;
			if (0 == 0)
			{
				list2 = list;
			}
			int length = p_0.Length;
			int num;
			if (4u != 0)
			{
				num = length;
			}
			int num2 = default;
			if (0 == 0)
			{
				num2 = 0;
			}
			while (num2 < num)
			{
				if (fld_1044 && p_0[num2] == '~')
				{
					if (num2 + 1 < num)
					{
						if (p_0[num2 + 1] == 'd' || p_0[num2 + 1] == 'D')
						{
							if (num2 + 4 >= num || !mth_650(p_0[num2 + 2]) || !mth_650(p_0[num2 + 3]) || !mth_650(p_0[num2 + 4]))
							{
								throw new BarcodeException(14002, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14002]);
							}
							try
							{
								list2.Add(byte.Parse(p_0.Substring(num2 + 2, 3)));
								int num3 = num2 + 4;
								if (true)
								{
									num2 = num3;
								}
							}
							catch
							{
								throw new BarcodeException(14002, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14002]);
							}
						}
						else if (p_0[num2 + 1] == 'h' || p_0[num2 + 1] == 'H')
						{
							if (num2 + 3 >= num)
							{
								throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
							}
							try
							{
								int num4 = Convert.ToInt32(p_0.Substring(num2 + 2, 2), 16);
								int num5;
								if (2u != 0)
								{
									num5 = num4;
								}
								if (num5 > 255)
								{
									throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
								}
								list2.Add(num5);
								int num6 = num2 + 3;
								if (uint.MaxValue != 0)
								{
									num2 = num6;
								}
							}
							catch
							{
								throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
							}
						}
						else if (p_0[num2 + 1] == '~')
						{
							list2.Add((byte)p_0[num2 + 1]);
							int num7 = num2 + 1;
							if (3u != 0)
							{
								num2 = num7;
							}
						}
						else if (p_0[num2 + 1] == 'e' || p_0[num2 + 1] == 'E')
						{
							if (num2 + 7 >= num || !mth_650(p_0[num2 + 2]) || !mth_650(p_0[num2 + 3]) || !mth_650(p_0[num2 + 4]) || !mth_650(p_0[num2 + 5]) || !mth_650(p_0[num2 + 6]) || !mth_650(p_0[num2 + 7]))
							{
								throw new BarcodeException(14001, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14001]);
							}
							try
							{
								int num8 = int.Parse(p_0.Substring(num2 + 2, 6));
								int num9;
								if (3u != 0)
								{
									num9 = num8;
								}
								list2.Add(-(num9 + 1));
								int num10 = num2 + 7;
								if (7u != 0)
								{
									num2 = num10;
								}
							}
							catch
							{
								throw new BarcodeException(14001, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14001]);
							}
						}
						else
						{
							list2.AddRange(T110.mth_454(fld_1037.GetBytes(p_0.Substring(num2, 1))));
						}
					}
					else
					{
						list2.AddRange(T110.mth_454(fld_1037.GetBytes(p_0.Substring(num2, 1))));
					}
				}
				else
				{
					list2.AddRange(T110.mth_454(fld_1037.GetBytes(p_0.Substring(num2, 1))));
				}
				int num11 = num2 + 1;
				if (7u != 0)
				{
					num2 = num11;
				}
			}
			fld_1034 = list2.ToArray();
		}
		else
		{
			byte[] bytes = fld_1037.GetBytes(p_0);
			fld_1034 = new int[bytes.Length];
			for (int i = 0; i < bytes.Length; i++)
			{
				fld_1034[i] = bytes[i];
			}
		}
	}

	private bool mth_649(string p_0)
	{
		_ = 1;
		if (8 == 0)
		{
		}
		if (p_0 != null)
		{
			_ = 0;
			if (3 == 0)
			{
			}
			if (p_0.Length != 0)
			{
				_ = 1;
				if (2 == 0)
				{
				}
				return mth_650(p_0[0]);
			}
		}
		return false;
	}

	private bool mth_650(char p_0)
	{
		_ = 5;
		if (6 == 0)
		{
		}
		char c = p_0;
		_ = 5;
		if (1 == 0)
		{
		}
		return mth_651((byte)c);
	}

	private bool mth_651(byte p_0)
	{
		byte b = p_0;
		_ = 0;
		if (5 == 0)
		{
		}
		if (b >= 48)
		{
			byte b2 = p_0;
			_ = 1;
			if (8 == 0)
			{
			}
			return b2 <= 57;
		}
		return false;
	}

	private bool mth_652(int p_0)
	{
		_ = 4;
		if (8 == 0)
		{
		}
		if (p_0 >= 48)
		{
			_ = 0;
			if (7 == 0)
			{
			}
			return p_0 <= 57;
		}
		return false;
	}

	private bool mth_653(int p_0, int p_1)
	{
		_ = 1;
		if (5 == 0)
		{
		}
		if (p_0 >= 176)
		{
			_ = 1;
			if (4 == 0)
			{
			}
			if (p_0 <= 215)
			{
				_ = 0;
				if (7 == 0)
				{
				}
				if (p_1 >= 161 && p_1 <= 254)
				{
					goto IL_007c;
				}
			}
		}
		if (p_0 < 161 || p_0 > 163 || p_1 < 161 || p_1 > 254)
		{
			if (p_0 == 168 && p_1 >= 161)
			{
				return p_1 <= 192;
			}
			return false;
		}
		goto IL_007c;
		IL_007c:
		return true;
	}

	private bool mth_654(int p_0, int p_1)
	{
		_ = 4;
		if (5 == 0)
		{
		}
		if (p_0 >= 216)
		{
			_ = -1;
			if (6 == 0)
			{
			}
			if (p_0 <= 247)
			{
				_ = 8;
				if (8 == 0)
				{
				}
				if (p_1 >= 161)
				{
					return p_1 <= 254;
				}
			}
		}
		return false;
	}

	private bool mth_655(int p_0, int p_1)
	{
		_ = 4;
		if (1 == 0)
		{
		}
		if (p_0 >= 129)
		{
			_ = 0;
			if (7 == 0)
			{
			}
			if (p_0 <= 254)
			{
				_ = -1;
				if (4 == 0)
				{
				}
				if (p_1 < 64 || p_1 > 126)
				{
					if (p_1 >= 128)
					{
						return p_1 <= 254;
					}
					return false;
				}
				return true;
			}
		}
		return false;
	}

	private bool mth_656(int p_0, int p_1, int p_2, int p_3)
	{
		_ = 0;
		if (6 == 0)
		{
		}
		if (p_0 >= 129)
		{
			_ = 4;
			if (3 == 0)
			{
			}
			if (p_0 <= 254)
			{
				_ = -1;
				if (4 == 0)
				{
				}
				if (p_1 >= 48 && p_1 <= 57 && p_2 >= 129 && p_2 <= 254 && p_3 >= 48)
				{
					return p_3 <= 57;
				}
			}
		}
		return false;
	}

	private bool mth_657(int p_0)
	{
		string text = p_0.ToString("X4");
		int num = Convert.ToInt32(text.Substring(0, 2), 16);
		int num2;
		if (2u != 0)
		{
			num2 = num;
		}
		int num3 = Convert.ToInt32(text.Substring(2, 2), 16);
		int num4;
		if (3u != 0)
		{
			num4 = num3;
		}
		if ((num2 < 176 || num2 > 215 || num4 < 161 || num4 > 254) && (num2 < 161 || num2 > 163 || num4 < 161 || num4 > 254))
		{
			if (num2 == 168 && num4 >= 161)
			{
				return num4 <= 192;
			}
			return false;
		}
		return true;
	}

	private bool mth_658(int p_0)
	{
		string text = p_0.ToString("X4").PadLeft(4, '0');
		int num = Convert.ToInt32(text.Substring(0, 2), 16);
		int num2 = default;
		if (0 == 0)
		{
			num2 = num;
		}
		int num3 = Convert.ToInt32(text.Substring(2, 2), 16);
		int num4;
		if (2u != 0)
		{
			num4 = num3;
		}
		if (num2 >= 216 && num2 <= 247 && num4 >= 161)
		{
			return num4 <= 254;
		}
		return false;
	}

	private bool mth_659(int p_0)
	{
		string text = p_0.ToString("X4").PadLeft(4, '0');
		int num = Convert.ToInt32(text.Substring(0, 2), 16);
		int num2;
		if (4u != 0)
		{
			num2 = num;
		}
		int num3 = Convert.ToInt32(text.Substring(2, 2), 16);
		int num4;
		if (true)
		{
			num4 = num3;
		}
		if (num2 >= 129 && num2 <= 254)
		{
			if (num4 < 64 || num4 > 126)
			{
				if (num4 >= 128)
				{
					return num4 <= 254;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool mth_660(int p_0)
	{
		string text = p_0.ToString("X8").PadLeft(8, '0');
		int num = Convert.ToInt32(text.Substring(0, 2), 16);
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = num;
		}
		int num3 = Convert.ToInt32(text.Substring(2, 2), 16);
		int num4;
		if (6u != 0)
		{
			num4 = num3;
		}
		int num5 = Convert.ToInt32(text.Substring(4, 2), 16);
		int num6 = default;
		if (0 == 0)
		{
			num6 = num5;
		}
		int num7 = Convert.ToInt32(text.Substring(6, 2), 16);
		if (num2 >= 129 && num2 <= 254 && num4 >= 48 && num4 <= 57 && num6 >= 129 && num6 <= 254 && num7 >= 48)
		{
			return num7 <= 57;
		}
		return false;
	}

	private bool mth_661(int p_0)
	{
		_ = 1;
		if (1 == 0)
		{
		}
		if (p_0 >= 48)
		{
			_ = 4;
			if (8 == 0)
			{
			}
			if (p_0 <= 57)
			{
				goto IL_0042;
			}
		}
		_ = 3;
		if (-1 == 0)
		{
		}
		if (p_0 < 65 || p_0 > 90)
		{
			if (p_0 >= 97)
			{
				return p_0 <= 122;
			}
			return false;
		}
		goto IL_0042;
		IL_0042:
		return true;
	}

	private bool mth_662(int p_0)
	{
		_ = 1;
		if (6 == 0)
		{
		}
		if (p_0 >= 0)
		{
			_ = 8;
			if (8 == 0)
			{
			}
			if (p_0 <= 27)
			{
				goto IL_0055;
			}
		}
		_ = 5;
		if (6 == 0)
		{
		}
		if ((p_0 < 32 || p_0 > 47) && (p_0 < 58 || p_0 > 64) && (p_0 < 91 || p_0 > 96))
		{
			if (p_0 >= 123)
			{
				return p_0 <= 127;
			}
			return false;
		}
		goto IL_0055;
		IL_0055:
		return true;
	}

	private bool mth_663(int p_0)
	{
		_ = 1;
		if (1 == 0)
		{
		}
		if (p_0 >= 0)
		{
			_ = 5;
			if (1 == 0)
			{
			}
			return p_0 <= 255;
		}
		return false;
	}

	private bool mth_664(int p_0)
	{
		_ = 7;
		if (5 == 0)
		{
		}
		return p_0 < 0;
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (true)
		{
			base.mth_1226();
		}
		mth_666();
	}

	protected virtual void mth_666()
	{
		if (8u != 0)
		{
			mth_668();
		}
		if (3u != 0)
		{
			fld_1036 = 0.0;
		}
		double num;
		if (uint.MaxValue != 0)
		{
			num = 0.0;
		}
		double num2 = fld_1036;
		double num3;
		if (4u != 0)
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
			for (; i < fld_1032; i++)
			{
				int num5;
				if (4u != 0)
				{
					num5 = 0;
				}
				while (num5 < fld_1031)
				{
					int num6 = fld_1033[i * fld_1031 + num5];
					int num4;
					if (2u != 0)
					{
						num4 = num6;
					}
					if (mth_675(num4))
					{
						double p_ = num + fld_1040 * (double)num5;
						double p_2 = num3 + fld_1040 * (double)i;
						double p_3 = fld_1040;
						if (2u != 0)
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
				fld_1036 += fld_1040;
			}
			return;
		}
		num3 += mth_1221();
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		for (int j = 0; j < fld_1032; j++)
		{
			for (int k = 0; k < fld_1031; k++)
			{
				int num4 = fld_1033[j * fld_1031 + k];
				if (mth_675(num4))
				{
					num8 = ((j > 0) ? fld_1033[(j - 1) * fld_1031 + k] : 0);
					num9 = ((k < fld_1031 - 1) ? fld_1033[j * fld_1031 + k + 1] : 0);
					num10 = ((j > 0 && k < fld_1031 - 1) ? fld_1033[(j - 1) * fld_1031 + k + 1] : 0);
					if (!mth_675(num8) && !mth_675(num9))
					{
						fld_1299.mth_485().Add(new T152(num + fld_1040 * (double)k, num3 + fld_1040 * (double)j - mth_1221(), fld_1040 + mth_1221(), fld_1040 + mth_1221()));
					}
					else if (!mth_675(num8) && mth_675(num9))
					{
						fld_1299.mth_485().Add(new T152(num + fld_1040 * (double)k, num3 + fld_1040 * (double)j - mth_1221(), fld_1040, fld_1040 + mth_1221()));
					}
					else if (mth_675(num8) && !mth_675(num9))
					{
						fld_1299.mth_485().Add(new T152(num + fld_1040 * (double)k, num3 + fld_1040 * (double)j, fld_1040 + mth_1221(), fld_1040));
					}
					else if (!mth_675(num10))
					{
						fld_1299.mth_485().Add(new T152(num + fld_1040 * (double)k, num3 + fld_1040 * (double)j, fld_1040 + mth_1221(), fld_1040));
						fld_1299.mth_485().Add(new T152(num + fld_1040 * (double)k + fld_1040 + mth_1221(), num3 + fld_1040 * (double)j - mth_1221(), Math.Abs(mth_1221()), fld_1040 + mth_1221()));
					}
					else
					{
						fld_1299.mth_485().Add(new T152(num + fld_1040 * (double)k, num3 + fld_1040 * (double)j, fld_1040, fld_1040));
					}
				}
			}
			fld_1036 += fld_1040;
		}
	}

	private string mth_667()
	{
		int num = fld_1034.Length;
		int num2 = default;
		if (0 == 0)
		{
			num2 = num;
		}
		int[] array = new int[num2];
		int[] array2;
		if (3u != 0)
		{
			array2 = array;
		}
		int i;
		if (uint.MaxValue != 0)
		{
			i = 0;
		}
		for (; i < num2; i++)
		{
			if (fld_1041 == HanXinCodeEncoding.fld_1781)
			{
				if (mth_664(fld_1034[i]))
				{
					array2[i] = 8;
				}
				else if (mth_652(fld_1034[i]))
				{
					array2[i] = 1;
				}
				else if (mth_661(fld_1034[i]))
				{
					array2[i] = 17;
				}
				else if (mth_662(fld_1034[i]))
				{
					array2[i] = 18;
				}
				else if (i + 1 < num2 && mth_653(fld_1034[i], fld_1034[i + 1]))
				{
					array2[i] = 4;
					array2[i + 1] = 4;
					int num3 = i + 1;
					if (0 == 0)
					{
						i = num3;
					}
				}
				else if (i + 1 < num2 && mth_654(fld_1034[i], fld_1034[i + 1]))
				{
					array2[i] = 5;
					array2[i + 1] = 5;
					int num4 = i + 1;
					if (5u != 0)
					{
						i = num4;
					}
				}
				else if (i + 1 < num2 && mth_655(fld_1034[i], fld_1034[i + 1]))
				{
					array2[i] = 6;
					array2[i + 1] = 6;
					int num5 = i + 1;
					if (8u != 0)
					{
						i = num5;
					}
				}
				else if (i + 3 < num2 && mth_656(fld_1034[i], fld_1034[i + 1], fld_1034[i + 2], fld_1034[i + 3]))
				{
					array2[i] = 7;
					array2[i + 1] = 7;
					array2[i + 2] = 7;
					array2[i + 3] = 7;
					int num6 = i + 3;
					if (8u != 0)
					{
						i = num6;
					}
				}
				else
				{
					array2[i] = 3;
				}
			}
			else if (fld_1041 == HanXinCodeEncoding.fld_1782)
			{
				if (!mth_652(fld_1034[i]))
				{
					throw new BarcodeException(11000);
				}
				array2[i] = 1;
			}
			else if (fld_1041 == HanXinCodeEncoding.fld_1783)
			{
				if (mth_661(fld_1034[i]))
				{
					array2[i] = 17;
					continue;
				}
				if (!mth_662(fld_1034[i]))
				{
					throw new BarcodeException(11000);
				}
				array2[i] = 18;
			}
			else if (fld_1041 == HanXinCodeEncoding.fld_1785)
			{
				if (i + 1 >= num2 || !mth_653(fld_1034[i], fld_1034[i + 1]))
				{
					throw new BarcodeException(11000);
				}
				array2[i] = 4;
				array2[i + 1] = 4;
				int num7 = i + 1;
				if (6u != 0)
				{
					i = num7;
				}
			}
			else if (fld_1041 == HanXinCodeEncoding.fld_1786)
			{
				if (i + 1 >= num2 || !mth_654(fld_1034[i], fld_1034[i + 1]))
				{
					throw new BarcodeException(11000);
				}
				array2[i] = 5;
				array2[i + 1] = 5;
				int num8 = i + 1;
				if (3u != 0)
				{
					i = num8;
				}
			}
			else if (fld_1041 == HanXinCodeEncoding.fld_1787)
			{
				if (i + 1 >= num2 || !mth_655(fld_1034[i], fld_1034[i + 1]))
				{
					throw new BarcodeException(11000);
				}
				array2[i] = 6;
				array2[i + 1] = 6;
				int num9 = i + 1;
				if (2u != 0)
				{
					i = num9;
				}
			}
			else if (fld_1041 == HanXinCodeEncoding.fld_1788)
			{
				if (i + 3 >= num2 || !mth_656(fld_1034[i], fld_1034[i + 1], fld_1034[i + 2], fld_1034[i + 3]))
				{
					throw new BarcodeException(11000);
				}
				array2[i] = 7;
				array2[i + 1] = 7;
				array2[i + 2] = 7;
				array2[i + 3] = 7;
				i += 3;
			}
			else if (fld_1041 == HanXinCodeEncoding.fld_1784)
			{
				if (mth_664(fld_1034[i]))
				{
					array2[i] = 8;
				}
				else
				{
					array2[i] = 3;
				}
			}
		}
		for (i = 0; i < num2; i++)
		{
			if (array2[i] == 1)
			{
				if (i > 0 && array2[i - 1] == 17)
				{
					int j;
					for (j = 0; i + j < num2 && array2[i + j] == 1; j++)
					{
					}
					if (j <= 11)
					{
						for (int k = 0; k < j; k++)
						{
							array2[i + k] = 17;
						}
					}
				}
				else
				{
					if (i <= 0 || array2[i - 1] != 18)
					{
						continue;
					}
					int j;
					for (j = 0; i + j < num2 && array2[i + j] == 1; j++)
					{
					}
					if (j <= 8)
					{
						for (int k = 0; k < j; k++)
						{
							array2[i + k] = 17;
						}
					}
				}
			}
			else if (array2[i] == 4)
			{
				if (i <= 0 || array2[i - 1] != 6)
				{
					continue;
				}
				int j;
				for (j = 0; i + j < num2 && array2[i + j] == 4; j++)
				{
				}
				if (j <= 22)
				{
					for (int k = 0; k < j; k++)
					{
						array2[i + k] = 6;
					}
				}
			}
			else
			{
				if (array2[i] != 5 || i <= 0 || array2[i - 1] != 6)
				{
					continue;
				}
				int j;
				for (j = 0; i + j < num2 && array2[i + j] == 5; j++)
				{
				}
				if (j <= 22)
				{
					for (int k = 0; k < j; k++)
					{
						array2[i + k] = 6;
					}
				}
			}
		}
		i = 0;
		while (i < num2)
		{
			int num10 = 0;
			int j = 0;
			switch (array2[i])
			{
			case 8:
				num10 = fld_1034[i];
				num10 *= -1;
				num10--;
				if (num10 >= 0 && num10 <= 127)
				{
					fld_1047.Add(8);
					fld_1048.Add(num10);
					continue;
				}
				if (num10 >= 128 && num10 <= 16383)
				{
					string text = "10" + Convert.ToString(num10, 2).PadLeft(14, '0');
					fld_1047.Add(8);
					fld_1048.Add(int.Parse(text.Substring(0, 8)));
					fld_1047.Add(8);
					fld_1048.Add(int.Parse(text.Substring(8, 8)));
					continue;
				}
				if (num10 >= 16387 && num10 <= 811799)
				{
					string text2 = "110" + Convert.ToString(num10, 2).PadLeft(21, '0');
					fld_1047.Add(8);
					fld_1048.Add(int.Parse(text2.Substring(0, 8)));
					fld_1047.Add(8);
					fld_1048.Add(int.Parse(text2.Substring(8, 8)));
					fld_1047.Add(8);
					fld_1048.Add(int.Parse(text2.Substring(16, 8)));
					continue;
				}
				throw new BarcodeException(14001);
			case 1:
			{
				for (; i + j < num2 && array2[i + j] == 1; j++)
				{
				}
				mth_670(1);
				for (int k = i; k < i + j; k += 3)
				{
					if (k + 2 < i + j)
					{
						num10 = 3;
						fld_1047.Add(10);
						fld_1048.Add((fld_1034[k] - 48) * 100 + (fld_1034[k + 1] - 48) * 10 + (fld_1034[k + 2] - 48));
					}
					else if (k + 1 < i + j)
					{
						num10 = 2;
						fld_1047.Add(10);
						fld_1048.Add((fld_1034[k] - 48) * 10 + (fld_1034[k + 1] - 48));
					}
					else
					{
						num10 = 1;
						fld_1047.Add(10);
						fld_1048.Add(fld_1034[k] - 48);
					}
				}
				switch (num10)
				{
				case 1:
					fld_1047.Add(10);
					fld_1048.Add(1021);
					break;
				case 2:
					fld_1047.Add(10);
					fld_1048.Add(1022);
					break;
				case 3:
					fld_1047.Add(10);
					fld_1048.Add(1023);
					break;
				}
				i += j;
				continue;
			}
			case 3:
			{
				for (; i + j < num2 && array2[i + j] == 3; j++)
				{
				}
				mth_670(3);
				fld_1047.Add(13);
				fld_1048.Add(j);
				for (int k = i; k < i + j; k++)
				{
					fld_1047.Add(8);
					fld_1048.Add(fld_1034[k]);
				}
				i += j;
				continue;
			}
			case 4:
			{
				for (; i + j < num2 && array2[i + j] == 4; j++)
				{
				}
				if (i == 0 || (i > 0 && array2[i - 1] != 5))
				{
					mth_670(4);
				}
				for (int k = i; k < i + j; k += 2)
				{
					int num11 = fld_1034[k];
					int num12 = fld_1034[k + 1];
					if (num11 >= 176 && num11 <= 215 && num12 >= 161 && num12 <= 254)
					{
						fld_1047.Add(12);
						fld_1048.Add((num11 - 176) * 94 + (num12 - 161));
					}
					else if (num11 >= 161 && num11 <= 163 && num12 >= 161 && num12 <= 254)
					{
						fld_1047.Add(12);
						fld_1048.Add((num11 - 161) * 94 + (num12 - 161) + 3760);
					}
					else if (num11 == 168 && num12 >= 161 && num12 <= 192)
					{
						fld_1047.Add(12);
						fld_1048.Add(num12 - 161 + 4042);
					}
				}
				if (i + j >= num2 || array2[i + j] != 5)
				{
					fld_1047.Add(12);
					fld_1048.Add(4095);
				}
				else
				{
					fld_1047.Add(12);
					fld_1048.Add(4094);
				}
				i += j;
				continue;
			}
			case 5:
			{
				for (; i + j < num2 && array2[i + j] == 5; j++)
				{
				}
				if (i == 0 || (i > 0 && array2[i - 1] != 4))
				{
					mth_670(5);
				}
				for (int k = i; k < i + j; k += 2)
				{
					int num11 = fld_1034[k];
					int num12 = fld_1034[k + 1];
					if (num11 >= 216 && num11 <= 247 && num12 >= 161 && num12 <= 254)
					{
						fld_1047.Add(12);
						fld_1048.Add((num11 - 216) * 94 + (num12 - 161));
					}
				}
				if (i + j >= num2 || array2[i + j] != 4)
				{
					fld_1047.Add(12);
					fld_1048.Add(4095);
				}
				else
				{
					fld_1047.Add(12);
					fld_1048.Add(4094);
				}
				i += j;
				continue;
			}
			case 6:
			{
				for (; i + j < num2 && array2[i + j] == 6; j++)
				{
				}
				mth_670(6);
				for (int k = i; k < i + j; k += 2)
				{
					int num11 = fld_1034[k];
					int num12 = fld_1034[i + 1];
					if (num12 >= 64 && num12 <= 126)
					{
						fld_1047.Add(15);
						fld_1048.Add((num11 - 129) * 190 + (num12 - 64));
					}
					else if (num12 >= 128 && num12 <= 254)
					{
						fld_1047.Add(15);
						fld_1048.Add((num11 - 129) * 190 + (num12 - 65) + 3760);
					}
				}
				fld_1047.Add(15);
				fld_1048.Add(32767);
				i += j;
				continue;
			}
			case 7:
			{
				for (; i + j < num2 && array2[i + j] == 7; j++)
				{
				}
				for (int k = i; k < i + j; k += 4)
				{
					mth_670(7);
					int num11 = fld_1034[k];
					int num12 = fld_1034[i + 1];
					int num13 = fld_1034[i + 2];
					int num14 = fld_1034[i + 3];
					fld_1047.Add(21);
					fld_1048.Add((num11 - 129) * 12600 + (num12 - 48) * 1260 + (num13 - 129) * 10 + (num14 - 48));
				}
				i += j;
				continue;
			}
			case 17:
			{
				for (; i + j < num2 && array2[i + j] == 17; j++)
				{
				}
				if (i == 0 || (i > 0 && array2[i - 1] != 18))
				{
					mth_670(17);
				}
				for (int k = i; k < i + j; k++)
				{
					int num11 = fld_1034[k];
					fld_1047.Add(6);
					if (num11 >= 48 && num11 <= 57)
					{
						fld_1048.Add(num11 - 48);
						continue;
					}
					if (num11 >= 65 && num11 <= 90)
					{
						fld_1048.Add(num11 - 55);
						continue;
					}
					if (num11 >= 97 && num11 <= 122)
					{
						fld_1048.Add(num11 - 61);
						continue;
					}
					if (num11 >= 0 && num11 <= 27)
					{
						fld_1048.Add(num11);
						continue;
					}
					if (num11 >= 32 && num11 <= 47)
					{
						fld_1048.Add(num11 - 4);
						continue;
					}
					if (num11 >= 58 && num11 <= 64)
					{
						fld_1048.Add(num11 - 14);
						continue;
					}
					if (num11 >= 91 && num11 <= 96)
					{
						fld_1048.Add(num11 - 40);
						continue;
					}
					if (num11 >= 123 && num11 <= 127)
					{
						fld_1048.Add(num11 - 66);
						continue;
					}
					throw new BarcodeException(16000, "Character is not valid for Text Encoding Mode.");
				}
				if (i + j >= num2 || array2[i + j] != 18)
				{
					fld_1047.Add(6);
					fld_1048.Add(63);
				}
				else
				{
					fld_1047.Add(6);
					fld_1048.Add(62);
				}
				i += j;
				continue;
			}
			case 18:
				break;
			default:
				continue;
			}
			for (; i + j < num2 && array2[i + j] == 18; j++)
			{
			}
			if (i == 0 || (i > 0 && array2[i - 1] != 17))
			{
				mth_670(17);
				fld_1047.Add(6);
				fld_1048.Add(62);
			}
			for (int k = i; k < i + j; k++)
			{
				int num11 = fld_1034[k];
				fld_1047.Add(6);
				if (num11 >= 48 && num11 <= 57)
				{
					fld_1048.Add(num11 - 48);
					continue;
				}
				if (num11 >= 65 && num11 <= 90)
				{
					fld_1048.Add(num11 - 55);
					continue;
				}
				if (num11 >= 97 && num11 <= 122)
				{
					fld_1048.Add(num11 - 61);
					continue;
				}
				if (num11 >= 0 && num11 <= 27)
				{
					fld_1048.Add(num11);
					continue;
				}
				if (num11 >= 32 && num11 <= 47)
				{
					fld_1048.Add(num11 - 4);
					continue;
				}
				if (num11 >= 58 && num11 <= 64)
				{
					fld_1048.Add(num11 - 14);
					continue;
				}
				if (num11 >= 91 && num11 <= 96)
				{
					fld_1048.Add(num11 - 40);
					continue;
				}
				if (num11 >= 123 && num11 <= 127)
				{
					fld_1048.Add(num11 - 66);
					continue;
				}
				throw new BarcodeException(16000, "Character is not valid for Text Encoding Mode.");
			}
			if (i + j >= num2 || array2[i + j] != 17)
			{
				fld_1047.Add(6);
				fld_1048.Add(63);
			}
			else
			{
				fld_1047.Add(6);
				fld_1048.Add(62);
			}
			i += j;
		}
		StringBuilder stringBuilder = new StringBuilder();
		num2 = fld_1047.Count;
		for (i = 0; i < num2; i++)
		{
			stringBuilder.Append(Convert.ToString(fld_1048[i], 2).PadLeft(fld_1047[i], '0'));
		}
		int num15 = stringBuilder.Length % 8;
		if (num15 > 0)
		{
			stringBuilder.Append("0".PadLeft(8 - num15, '0'));
		}
		return stringBuilder.ToString();
	}

	private void mth_668()
	{
		HanXinCodeVersion hanXinCodeVersion = fld_1042;
		if (4u != 0)
		{
			fld_1028 = (int)hanXinCodeVersion;
		}
		string p_ = mth_1189();
		if (8u != 0)
		{
			mth_648(p_);
		}
		if (fld_1034 == null)
		{
			throw new BarcodeException(10000);
		}
		int num = fld_1034.Length;
		int num2;
		if (true)
		{
			num2 = num;
		}
		int num3;
		if (2u != 0)
		{
			num3 = 0;
		}
		string text = mth_667();
		string text2 = default;
		if (0 == 0)
		{
			text2 = text;
		}
		int num4 = text2.Length / 8;
		int num5;
		if (uint.MaxValue != 0)
		{
			num5 = num4;
		}
		int num6;
		if (4u != 0)
		{
			num6 = 1;
		}
		if (uint.MaxValue != 0)
		{
			num3 = 1;
		}
		while (num3 < fld_1024.Length)
		{
			int num7 = num3;
			if (4u != 0)
			{
				num6 = num7;
			}
			if (fld_1024[num3] >= num5)
			{
				break;
			}
			int num8 = num3 + 1;
			if (5u != 0)
			{
				num3 = num8;
			}
		}
		if (fld_1028 == 0)
		{
			fld_1028 = num6;
		}
		else if (fld_1028 < num6)
		{
			throw new BarcodeException(15000);
		}
		if (fld_1024[fld_1028] < num5)
		{
			throw new BarcodeException(15000);
		}
		mth_1225().Add("HanXinCodeVersion", (HanXinCodeVersion)fld_1028);
		int num9 = fld_1024[fld_1028];
		string text3 = text2;
		for (int i = 0; i < text3.Length; i += 8)
		{
			fld_1029.Add(Convert.ToInt32(text3.Substring(i, 8), 2));
		}
		for (int j = 0; j < num9 - num5; j++)
		{
			fld_1029.Add(0);
		}
		int p_2 = 355;
		T207 t = new T207();
		t.mth_1416(p_2);
		int num10 = (int)fld_1043;
		int[] array = fld_1025[(fld_1028 - 1) * 4 + num10];
		int num11 = array.Length / 3;
		int num12 = 0;
		int num13 = 0;
		int[] array2 = null;
		int num14 = 0;
		num3 = 0;
		int[] sourceArray = fld_1029.ToArray();
		List<int> list = new List<int>();
		for (int k = 0; k < num11; k++)
		{
			num14 = array[k * 3];
			for (int l = 0; l < num14; l++)
			{
				num12 = array[k + 1 + k * 2];
				num13 = array[k + 2 + k * 2];
				array2 = new int[num12 + num13];
				Array.Copy(sourceArray, num3, array2, 0, num12);
				num3 += num12;
				t.mth_1417(num13, 1);
				t.mth_1418(ref array2, num12);
				list.AddRange(array2);
			}
		}
		fld_1030 = new List<int>();
		int num15 = list.Count / 13;
		if (list.Count % 13 != 0)
		{
			num15++;
		}
		num2 = list.Count;
		num3 = 0;
		for (int m = 0; m < 13; m++)
		{
			for (int n = 0; n < num15; n++)
			{
				num3 = m + 13 * n;
				if (num3 < num2)
				{
					fld_1030.Add(list[num3]);
				}
			}
		}
		int num16 = mth_673(fld_1028);
		fld_1031 = (fld_1032 = num16);
		fld_1033 = new int[num16 * num16];
		int[] p_3 = new int[64]
		{
			1, 1, 1, 1, 1, 1, 1, 0, 1, 0,
			0, 0, 0, 0, 0, 0, 1, 0, 1, 1,
			1, 1, 1, 0, 1, 0, 1, 0, 0, 0,
			0, 0, 1, 0, 1, 0, 1, 1, 1, 0,
			1, 0, 1, 0, 1, 1, 1, 0, 1, 0,
			1, 0, 1, 1, 1, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		};
		mth_674(p_3, num16, 0, 0);
		p_3 = new int[64]
		{
			0, 1, 1, 1, 1, 1, 1, 1, 0, 0,
			0, 0, 0, 0, 0, 1, 0, 1, 1, 1,
			1, 1, 0, 1, 0, 0, 0, 0, 0, 1,
			0, 1, 0, 1, 1, 1, 0, 1, 0, 1,
			0, 1, 1, 1, 0, 1, 0, 1, 0, 1,
			1, 1, 0, 1, 0, 1, 0, 0, 0, 0,
			0, 0, 0, 0
		};
		mth_674(p_3, num16, num16 - 8, 0);
		p_3 = new int[64]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 1, 1, 1, 0, 0, 0, 0, 0,
			0, 0, 1, 0, 1, 1, 1, 1, 1, 0,
			1, 0, 0, 0, 0, 0, 1, 0, 1, 0,
			1, 1, 1, 0, 1, 0, 1, 0, 1, 1,
			1, 0, 1, 0, 1, 0, 1, 1, 1, 0,
			1, 0, 1, 0
		};
		mth_674(p_3, num16, 0, num16 - 8);
		p_3 = new int[64]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 1,
			1, 1, 0, 1, 0, 1, 0, 1, 1, 1,
			0, 1, 0, 1, 0, 1, 1, 1, 0, 1,
			0, 1, 0, 0, 0, 0, 0, 1, 0, 1,
			0, 1, 1, 1, 1, 1, 0, 1, 0, 0,
			0, 0, 0, 0, 0, 1, 0, 1, 1, 1,
			1, 1, 1, 1
		};
		mth_674(p_3, num16, num16 - 8, num16 - 8);
		int[] array3 = new int[34];
		int[] array4 = new int[34];
		for (int num17 = 0; num17 < 9; num17++)
		{
			array3[num17] = num16 * 8 + num17;
			array3[num17 + 8] = 8 + (8 - num17) * num16;
			array3[num17 + 17] = num16 - 9 + num16 * num17;
			array3[num17 + 25] = num16 * 8 + (num16 - 9) + num17;
			array4[num17] = num16 * (num16 - 8) - num17 - 1;
			array4[num17 + 8] = num16 * (num16 - 8) - 9 + num16 * num17;
			array4[num17 + 17] = num16 * (num16 - num17 - 1) + 8;
			array4[num17 + 25] = num16 * (num16 - 9) + (8 - num17);
		}
		for (int num18 = 0; num18 < 34; num18++)
		{
			fld_1033[array3[num18]] = 64;
			fld_1033[array4[num18]] = 64;
		}
		if (fld_1028 >= 4)
		{
			int num19 = fld_1026[(fld_1028 - 4) * 3];
			int num20 = fld_1026[(fld_1028 - 4) * 3 + 1];
			int num21 = fld_1026[(fld_1028 - 4) * 3 + 2];
			if (fld_1028 >= 4 && fld_1028 <= 10)
			{
				for (int num22 = 9; num22 <= num20; num22++)
				{
					fld_1033[num16 * num22] = 5;
					if (num22 <= num20 - 1)
					{
						fld_1033[num16 * num16 - 1 - 9 - (num22 - 9)] = 5;
					}
				}
				for (int num23 = 1; num23 < num16 - num20; num23++)
				{
					fld_1033[num16 * num20 + num23] = 5;
					fld_1033[num16 * (num20 + 1) + num23 - 1] = 4;
					fld_1033[num16 * (num20 + num23) + (num16 - num20 - 1)] = 5;
					fld_1033[num16 * (num20 + num23) + (num16 - num20 - 2)] = 4;
				}
				fld_1033[num20] = 5;
				fld_1033[num20 - 1] = (fld_1033[num20 + 1] = (fld_1033[num16 + num20 - 1] = (fld_1033[num16 + num20] = (fld_1033[num16 + num20 + 1] = 4))));
				fld_1033[num16 * num20 + num16 - 1] = 5;
				fld_1033[num16 * num20 + num16 - 2] = (fld_1033[num16 * (num20 - 1) + num16 - 1] = (fld_1033[num16 * (num20 - 1) + num16 - 2] = (fld_1033[num16 * (num20 + 1) + num16 - 1] = (fld_1033[num16 * (num20 + 1) + num16 - 2] = 4))));
			}
			else
			{
				for (int num24 = 0; num24 < num21 + 2; num24++)
				{
					bool flag = ((num21 + num24) & 1) == 0;
					int num25 = ((num24 == num21 + 1) ? (num16 * (num16 - 1)) : (num16 * num20 * num24));
					int num26 = num25 + num16;
					int num27 = ((num24 == num21 + 1) ? (num16 * (num16 - 1)) : (num16 * num16 - num20 * num24 - 1));
					int num28 = 0;
					int num29 = num19;
					while (num25 < num26)
					{
						if (num28 == num29)
						{
							num29 = num20;
							num28 = 0;
							flag = !flag;
							if (flag && num24 > 0 && num24 < num21 + 1)
							{
								fld_1033[num25 - 1] = 5;
								fld_1033[num25 - 2] = (fld_1033[num25 - 2 + num16] = (fld_1033[num25 - 1 + num16] = 4));
							}
							if (flag && num24 == 0)
							{
								fld_1033[num25 - 1] = 5;
								fld_1033[num25 - 2] = (fld_1033[num25] = (fld_1033[num25 - 2 + num16] = (fld_1033[num25 - 1 + num16] = (fld_1033[num25 + num16] = 4))));
								fld_1033[num27 + num16] = 5;
								fld_1033[num27] = (fld_1033[num27 - 1] = (fld_1033[num27 + num16 - 1] = (fld_1033[num27 + 2 * num16] = (fld_1033[num27 + 2 * num16 - 1] = 4))));
							}
						}
						if (flag && fld_1033[num25] == 0)
						{
							if (num24 == 0)
							{
								if (num25 < num16 - num20)
								{
									fld_1033[num25] = 5;
									fld_1033[num27] = 5;
									if (num28 < num29 - 1)
									{
										fld_1033[num25 + num16] = 4;
										fld_1033[num27 - 1] = 4;
									}
								}
							}
							else
							{
								fld_1033[num25] = 5;
								fld_1033[num27] = 5;
								if (num24 < num21 + 1 && num28 < num29 - 1)
								{
									fld_1033[num25 + num16] = 4;
									fld_1033[num27 - 1] = 4;
								}
							}
						}
						num28++;
						num25++;
						num27 -= num16;
					}
				}
				for (int num30 = num20; num30 < num16 - num19; num30 += num20)
				{
					if (fld_1033[num30 * num16 + 1] == 0)
					{
						fld_1033[num30 * num16] = 5;
						fld_1033[num30 * num16 + 1] = (fld_1033[(num30 - 1) * num16] = (fld_1033[(num30 - 1) * num16 + 1] = (fld_1033[(num30 + 1) * num16] = (fld_1033[(num30 + 1) * num16 + 1] = 4))));
						fld_1033[num16 * num16 - num30 - 1] = 5;
						fld_1033[num16 * (num16 - 1) - num30] = (fld_1033[num16 * (num16 - 1) - num30 - 1] = (fld_1033[num16 * (num16 - 1) - num30 - 2] = (fld_1033[num16 * num16 - num30 - 2] = (fld_1033[num16 * num16 - num30] = 4))));
					}
				}
			}
		}
		string text4 = mth_677();
		num2 = num16 * num16;
		num3 = 0;
		int num31 = 0;
		int length = text4.Length;
		for (; num3 < num2; num3++)
		{
			if (fld_1033[num3] == 0)
			{
				if (num31 >= length)
				{
					break;
				}
				fld_1033[num3] = mth_676(text4[num31]);
				num31++;
			}
		}
		int p_4 = mth_680(ref fld_1033, num16);
		string text5 = mth_679(fld_1028 + 20, 8) + mth_679(num10, 2) + mth_679(p_4, 2);
		int[] array5 = new int[3];
		for (int num32 = 0; num32 < 12; num32 += 4)
		{
			array5[num32 / 4] = Convert.ToInt32(text5.Substring(num32, 4), 2);
		}
		p_2 = 19;
		t = new T207();
		t.mth_1416(p_2);
		num12 = 3;
		num13 = 4;
		array2 = new int[num12 + num13];
		Array.Copy(array5, 0, array2, 0, num12);
		t.mth_1417(num13, 1);
		t.mth_1418(ref array2, num12);
		for (int num33 = 3; num33 < array2.Length; num33++)
		{
			text5 += mth_679(array2[num33], 4);
		}
		for (int num34 = 0; num34 < text5.Length; num34++)
		{
			fld_1033[array3[num34]] = (fld_1033[array4[num34]] = ((text5[num34] == '1') ? 65 : 64));
		}
	}

	private void mth_669(int p_0, int p_1)
	{
		int num = ((fld_1045.Count == 0) ? (-1) : fld_1045[fld_1045.Count - 1]);
		int num2 = default;
		if (0 == 0)
		{
			num2 = num;
		}
		if (p_0 != num2)
		{
			fld_1045.Add(p_0);
			fld_1046.Add(1);
		}
		else
		{
			fld_1046[fld_1046.Count - 1] = fld_1046[fld_1046.Count - 1] + p_1;
		}
	}

	private void mth_670(int p_0)
	{
		_ = 0;
		if (3 == 0)
		{
		}
		if (p_0 == 1)
		{
			_ = 7;
			if (false)
			{
			}
			fld_1047.Add(4);
			_ = 8;
			if (4 == 0)
			{
			}
			fld_1048.Add(1);
			return;
		}
		switch (p_0)
		{
		case 17:
		case 18:
			fld_1047.Add(4);
			fld_1048.Add(2);
			break;
		case 3:
			fld_1047.Add(4);
			fld_1048.Add(3);
			break;
		case 4:
			fld_1047.Add(4);
			fld_1048.Add(4);
			break;
		case 5:
			fld_1047.Add(4);
			fld_1048.Add(5);
			break;
		case 6:
			fld_1047.Add(4);
			fld_1048.Add(6);
			break;
		case 7:
			fld_1047.Add(4);
			fld_1048.Add(7);
			break;
		case 8:
			fld_1047.Add(4);
			fld_1048.Add(8);
			break;
		}
	}

	private void mth_671(int p_0)
	{
		_ = 6;
		if (1 == 0)
		{
		}
		if (fld_1027 == 3)
		{
			_ = 6;
			if (8 == 0)
			{
			}
			fld_1047.Add(4);
			_ = 4;
			if (6 == 0)
			{
			}
			fld_1048.Add(1);
		}
		else if (fld_1027 == 1 || fld_1027 == 2)
		{
			fld_1047.Add(4);
			fld_1048.Add(2);
		}
		else if (fld_1027 == 4)
		{
			fld_1047.Add(4);
			fld_1048.Add(3);
		}
		else if (fld_1027 == 5)
		{
			fld_1047.Add(4);
			fld_1048.Add(4);
		}
		else if (fld_1027 == 6)
		{
			fld_1047.Add(4);
			fld_1048.Add(5);
		}
		else if (fld_1027 == 7)
		{
			fld_1047.Add(4);
			fld_1048.Add(6);
		}
		else if (fld_1027 == 8)
		{
			fld_1047.Add(4);
			fld_1048.Add(7);
		}
		else if (fld_1027 == 9)
		{
			fld_1047.Add(4);
			fld_1048.Add(8);
		}
	}

	private int mth_672(int p_0)
	{
		int num = fld_1034[p_0];
		int num2;
		if (true)
		{
			num2 = num;
		}
		int num3 = ((fld_1046.Count > 0) ? fld_1046[fld_1046.Count - 1] : 0);
		int num4;
		if (true)
		{
			num4 = num3;
		}
		if (num2 < 0)
		{
			return 9;
		}
		if (mth_652(num2))
		{
			if (fld_1027 == -1 || (fld_1027 != 1 && fld_1027 != 2))
			{
				return 3;
			}
			if (fld_1027 == 1)
			{
				if (num4 <= 11)
				{
					return 1;
				}
				return 3;
			}
			if (num4 <= 8)
			{
				return 2;
			}
			return 3;
		}
		if (mth_661(num2) || mth_662(num2))
		{
			return 1;
		}
		if (mth_663(num2))
		{
			return 4;
		}
		if (mth_657(num2))
		{
			if (fld_1027 == 7)
			{
				if (num4 <= 11)
				{
					return 7;
				}
				return 5;
			}
			return 5;
		}
		if (mth_658(num2))
		{
			if (fld_1027 == 7)
			{
				if (num4 <= 11)
				{
					return 7;
				}
				return 6;
			}
			return 6;
		}
		if (mth_659(num2))
		{
			return 7;
		}
		if (mth_660(num2))
		{
			return 8;
		}
		throw new BarcodeException(11000);
	}

	protected int mth_673(int p_0)
	{
		_ = 7;
		if (1 == 0)
		{
		}
		return 23 + 2 * (p_0 - 1);
	}

	protected void mth_674(int[] p_0, int p_1, int p_2, int p_3)
	{
		int i = default;
		if (0 == 0)
		{
			i = 0;
		}
		for (; i < 8; i++)
		{
			int num;
			if (uint.MaxValue != 0)
			{
				num = 0;
			}
			while (num < 8)
			{
				if (p_0[i + 8 * num] == 1)
				{
					fld_1033[(num + p_3) * p_1 + (i + p_2)] = 3;
				}
				else
				{
					fld_1033[(num + p_3) * p_1 + (i + p_2)] = 2;
				}
				int num2 = num + 1;
				if (7u != 0)
				{
					num = num2;
				}
			}
		}
	}

	protected bool mth_675(int p_0)
	{
		_ = 6;
		if (3 == 0)
		{
		}
		if (p_0 != 3)
		{
			_ = 7;
			if (1 == 0)
			{
			}
			if (p_0 != 17)
			{
				_ = 5;
				if (8 == 0)
				{
				}
				if (p_0 != 1 && p_0 != 65 && p_0 != 5)
				{
					return p_0 == 33;
				}
			}
		}
		return true;
	}

	protected int mth_676(char p_0)
	{
		char c = p_0;
		_ = 4;
		if (6 == 0)
		{
		}
		if (c != '1')
		{
			return 0;
		}
		return 1;
	}

	private string mth_677()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (uint.MaxValue != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int count = fld_1030.Count;
		int num;
		if (true)
		{
			num = count;
		}
		int i = default;
		if (0 == 0)
		{
			i = 0;
		}
		for (; i < num; i++)
		{
			stringBuilder2.Append(mth_679(fld_1030[i], 8));
		}
		return stringBuilder2.ToString();
	}

	protected string mth_678(int p_0)
	{
		_ = 3;
		if (4 == 0)
		{
		}
		_ = 5;
		if (5 == 0)
		{
		}
		return mth_679(p_0, 0);
	}

	protected string mth_679(int p_0, int p_1)
	{
		_ = 8;
		if (4 == 0)
		{
		}
		string text = Convert.ToString(p_0, 2);
		_ = 6;
		if (-1 == 0)
		{
		}
		return text.PadLeft(p_1, '0');
	}

	private int mth_680(ref int[] p_0, int p_1)
	{
		int[] array = new int[4];
		int[] array2;
		if (7u != 0)
		{
			array2 = array;
		}
		int[] array3 = new int[p_1 * p_1];
		int[] array4;
		if (5u != 0)
		{
			array4 = array3;
		}
		int[] array5 = new int[p_1 * p_1];
		int[] p_2;
		if (6u != 0)
		{
			p_2 = array5;
		}
		int num;
		if (uint.MaxValue != 0)
		{
			num = 0;
		}
		while (num < p_1)
		{
			int num2;
			if (4u != 0)
			{
				num2 = 0;
			}
			while (num2 < p_1)
			{
				if (p_0[num2 * p_1 + num] <= 1)
				{
					if ((num2 + 1 + (num + 1)) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 2;
					}
					if (((num2 + 1 + (num + 1)) % 3 + (num + 1) % 3) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 4;
					}
					if (((num2 + 1) % (num + 1) + (num + 1) % (num2 + 1) + (num2 + 1) % 3 + (num + 1) % 3) % 2 == 0)
					{
						array4[num2 * p_1 + num] += 8;
					}
				}
				else
				{
					array4[num2 * p_1 + num] = 129;
				}
				int num3 = num2 + 1;
				if (3u != 0)
				{
					num2 = num3;
				}
			}
			int num4 = num + 1;
			if (8u != 0)
			{
				num = num4;
			}
		}
		if (4u != 0)
		{
			num = 0;
		}
		for (; num < p_1; num++)
		{
			int num2;
			if (3u != 0)
			{
				num2 = 0;
			}
			for (; num2 < p_1; num2++)
			{
				if (p_0[num2 * p_1 + num] != 129)
				{
					int num5;
					if (p_0[num2 * p_1 + num] == 1)
					{
						if (2u != 0)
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
				else
				{
					p_2[num2 * p_1 + num] = array4[num2 * p_1 + num];
				}
			}
		}
		for (int i = 1; i < 4; i++)
		{
			array2[i] = mth_681(ref p_2, p_1, i);
		}
		for (num = 0; num < p_1; num++)
		{
			for (int num2 = 0; num2 < p_1; num2++)
			{
				if (p_0[num2 * p_1 + num] != 129)
				{
					if (p_0[num2 * p_1 + num] <= 1)
					{
						p_2[num2 * p_1 + num] = p_0[num2 * p_1 + num];
					}
					else
					{
						p_2[num2 * p_1 + num] = 0;
					}
				}
				else
				{
					p_2[num2 * p_1 + num] = array4[num2 * p_1 + num];
				}
			}
		}
		array2[0] = mth_681(ref p_2, p_1, 0);
		int num6 = 0;
		int num7 = array2[0];
		for (int i = 1; i < 4; i++)
		{
			if (array2[i] < num7)
			{
				num6 = i;
				num7 = array2[i];
			}
		}
		if (num6 > 0)
		{
			for (num = 0; num < p_1; num++)
			{
				for (int num2 = 0; num2 < p_1; num2++)
				{
					bool flag = false;
					switch (num6)
					{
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
		}
		return num6;
	}

	private int mth_681(ref int[] p_0, int p_1, int p_2)
	{
		int num = default;
		if (0 == 0)
		{
			num = 0;
		}
		byte[] array = new byte[p_1 * p_1];
		byte[] array2;
		if (7u != 0)
		{
			array2 = array;
		}
		int num2;
		if (3u != 0)
		{
			num2 = 0;
		}
		while (num2 < p_1)
		{
			int num3;
			if (2u != 0)
			{
				num3 = 0;
			}
			while (num3 < p_1)
			{
				int num4 = num3 * p_1 + num2;
				int num5;
				if (4u != 0)
				{
					num5 = num4;
				}
				if (p_0[num5] != 129)
				{
					switch (p_2)
					{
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
					}
				}
				else
				{
					array2[num5] = (byte)p_0[num5];
				}
				int num6 = num3 + 1;
				if (2u != 0)
				{
					num3 = num6;
				}
			}
			int num7 = num2 + 1;
			if (uint.MaxValue != 0)
			{
				num2 = num7;
			}
		}
		if (4u != 0)
		{
			num2 = 0;
		}
		for (; num2 < p_1; num2++)
		{
			int num3;
			if (7u != 0)
			{
				num3 = 0;
			}
			for (; num3 < p_1 - 7; num3++)
			{
				int num8;
				if (6u != 0)
				{
					num8 = 0;
				}
				if (array2[num3 * p_1 + num2] == 1)
				{
					num8 += 64;
				}
				if (array2[(num3 + 1) * p_1 + num2] == 1)
				{
					num8 += 32;
				}
				if (array2[(num3 + 2) * p_1 + num2] == 1)
				{
					num8 += 16;
				}
				if (array2[(num3 + 3) * p_1 + num2] == 1)
				{
					num8 += 8;
				}
				if (array2[(num3 + 4) * p_1 + num2] == 1)
				{
					num8 += 4;
				}
				if (array2[(num3 + 5) * p_1 + num2] == 1)
				{
					num8 += 2;
				}
				if (array2[(num3 + 6) * p_1 + num2] == 1)
				{
					num8++;
				}
				if (num8 == 87 || num8 == 117)
				{
					num += 50;
				}
			}
		}
		for (int num3 = 0; num3 < p_1; num3++)
		{
			for (num2 = 0; num2 < p_1 - 7; num2++)
			{
				int num8 = 0;
				if (array2[num3 * p_1 + num2] == 1)
				{
					num8 += 64;
				}
				if (array2[num3 * p_1 + num2 + 1] == 1)
				{
					num8 += 32;
				}
				if (array2[num3 * p_1 + num2 + 2] == 1)
				{
					num8 += 16;
				}
				if (array2[num3 * p_1 + num2 + 3] == 1)
				{
					num8 += 8;
				}
				if (array2[num3 * p_1 + num2 + 4] == 1)
				{
					num8 += 4;
				}
				if (array2[num3 * p_1 + num2 + 5] == 1)
				{
					num8 += 2;
				}
				if (array2[num3 * p_1 + num2 + 6] == 1)
				{
					num8++;
				}
				if (num8 == 87 || num8 == 117)
				{
					num += 50;
				}
			}
		}
		int num9 = 0;
		for (num2 = 0; num2 < p_1; num2++)
		{
			byte b = array2[num2];
			int num10 = 1;
			num9 = 0;
			for (int num3 = 0; num3 < p_1; num3++)
			{
				if (array2[num3 * p_1 + num2] != 129)
				{
					if (array2[num3 * p_1 + num2] == b)
					{
						num10++;
						num9 += (3 + num3) * 4;
						continue;
					}
					if (num10 >= 3)
					{
						num += (3 + num10) * 4;
					}
					num10 = 1;
					num9 = (3 + num3) * 4;
					b = array2[num3 * p_1 + num2];
				}
				else
				{
					if (num10 >= 3)
					{
						num += (3 + num10) * 4;
					}
					num10 = 1;
					num9 = (3 + num3) * 4;
					b = array2[num3 * p_1 + num2];
				}
			}
			if (num10 >= 3)
			{
				num += (3 + num10) * 4;
			}
		}
		for (int num3 = 0; num3 < p_1; num3++)
		{
			byte b = array2[num3 * p_1];
			int num10 = 1;
			num9 = 0;
			for (num2 = 0; num2 < p_1; num2++)
			{
				if (array2[num3 * p_1 + num2] != 129)
				{
					if (array2[num3 * p_1 + num2] == b)
					{
						num10++;
						num9 += (3 + num2) * 4;
						continue;
					}
					if (num10 >= 3)
					{
						num += (3 + num10) * 4;
					}
					num10 = 1;
					num9 = (3 + num2) * 4;
					b = array2[num3 * p_1 + num2];
				}
				else
				{
					if (num10 >= 3)
					{
						num += (3 + num10) * 4;
					}
					num10 = 1;
					num9 = (3 + num2) * 4;
					b = array2[num3 * p_1 + num2];
				}
			}
			if (num10 >= 3)
			{
				num += (3 + num10) * 4;
			}
		}
		return num;
	}
}
