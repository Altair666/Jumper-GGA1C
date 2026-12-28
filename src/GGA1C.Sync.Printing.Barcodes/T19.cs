using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T19 : T172
{
	private static string fld_77;

	private static readonly int[,] fld_78;

	private int[,] fld_79;

	private int[] fld_80;

	private int fld_81;

	private bool fld_82;

	private int fld_83;

	private int fld_84;

	private bool fld_85;

	public T19(int _0002)
	{
		int[,] array = new int[33, 30];
		if (8u != 0)
		{
			__RvaInit.Load(array, "7A00000079000000800000007F00000086000000850000008C0000008B000000920000009100000098000000970000009E0000009D000000A4000000A3000000AA000000A9000000B0000000AF000000B6000000B5000000BC000000BB000000C2000000C1000000C8000000C7000000FFFFFFFFFFFFFFFF7C0000007B000000820000008100000088000000870000008E0000008D00000094000000930000009A00000099000000A00000009F000000A6000000A5000000AC000000AB000000B2000000B1000000B8000000B7000000BE000000BD000000C4000000C3000000CA000000C900000031030000000000007E0000007D00000084000000830000008A00000089000000900000008F00000096000000950000009C0000009B000000A2000000A1000000A8000000A7000000AE000000AD000000B4000000B3000000BA000000B9000000C0000000BF000000C6000000C5000000CC000000CB00000033030000320300001C0100001B0100001601000015010000100100000F0100000A010000090100000401000003010000FE000000FD000000F8000000F7000000F2000000F1000000EC000000EB000000E6000000E5000000E0000000DF000000DA000000D9000000D4000000D3000000CE000000CD00000034030000000000001E0100001D010000180100001701000012010000110100000C0100000B010000060100000501000000010000FF000000FA000000F9000000F4000000F3000000EE000000ED000000E8000000E7000000E2000000E1000000DC000000DB000000D6000000D5000000D0000000CF0000003603000035030000200100001F0100001A0100001901000014010000130100000E0100000D01000008010000070100000201000001010000FC000000FB000000F6000000F5000000F0000000EF000000EA000000E9000000E4000000E3000000DE000000DD000000D8000000D7000000D2000000D10000003703000000000000220100002101000028010000270100002E0100002D01000034010000330100003A01000039010000400100003F01000046010000450100004C0100004B010000520100005101000058010000570100005E0100005D01000064010000630100006A01000069010000700100006F010000390300003803000024010000230100002A01000029010000300100002F01000036010000350100003C0100003B010000420100004101000048010000470100004E0100004D01000054010000530100005A01000059010000600100005F01000066010000650100006C0100006B01000072010000710100003A0300000000000026010000250100002C0100002B010000320100003101000038010000370100003E0100003D01000044010000430100004A01000049010000500100004F01000056010000550100005C0100005B010000620100006101000068010000670100006E0100006D01000074010000730100003C0300003B0300009A0100009901000094010000930100008E0100008D0100008801000087010000500000004F000000FFFFFFFFFFFFFFFF0E0000000D000000260000002500000003000000000000002D0000002C0000006E0000006D00000082010000810100007C0100007B01000076010000750100003D030000000000009C0100009B0100009601000095010000900100008F0100008A01000089010000520000005100000029000000FFFFFFFF100000000F00000028000000270000000400000000000000000000002E000000700000006F00000084010000830100007E0100007D01000078010000770100003F0300003E0300009E0100009D010000980100009701000092010000910100008C0100008B01000054000000530000002A00000000000000000000000000000000000000000000000600000005000000300000002F00000072000000710000008601000085010000800100007F0100007A010000790100004003000000000000A00100009F010000A6010000A5010000AC010000AB01000068000000670000003800000037000000110000000000000000000000000000000000000000000000000000000000000015000000140000005600000055000000B2010000B1010000B8010000B7010000BE010000BD0100004203000041030000A2010000A1010000A8010000A7010000AE010000AD0100006A000000690000003A00000039000000000000000000000000000000000000000000000000000000000000000000000017000000160000005800000057000000B4010000B3010000BA010000B9010000C0010000BF0100004303000000000000A4010000A3010000AA010000A9010000B0010000AF0100006C0000006B0000003C0000003B000000000000000000000000000000000000000000000000000000000000000000000000000000180000005A00000059000000B6010000B5010000BC010000BB010000C2010000C10100004503000044030000E2010000E1010000DC010000DB010000D6010000D501000031000000FFFFFFFF1F00000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000003600000035000000D0010000CF010000CA010000C9010000C4010000C30100004603000000000000E4010000E3010000DE010000DD010000D8010000D70100003200000000000000FFFFFFFF0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000FFFFFFFF00000000D2010000D1010000CC010000CB010000C6010000C50100004803000047030000E6010000E5010000E0010000DF010000DA010000D90100003400000033000000200000000000000000000000000000000000000000000000000000000000000000000000000000000000000002000000FFFFFFFF2B000000D4010000D3010000CE010000CD010000C8010000C70100004903000000000000E8010000E7010000EE010000ED010000F4010000F301000062000000610000003E0000003D0000000000000000000000000000000000000000000000000000000000000000000000000000001B0000005C0000005B000000FA010000F901000000020000FF01000006020000050200004B0300004A030000EA010000E9010000F0010000EF010000F6010000F50100006400000063000000400000003F00000000000000000000000000000000000000000000000000000000000000000000001D0000001C0000005E0000005D000000FC010000FB010000020200000102000008020000070200004C03000000000000EC010000EB010000F2010000F1010000F8010000F7010000660000006500000042000000410000001200000000000000000000000000000000000000000000000000000000000000130000001E000000600000005F000000FE010000FD01000004020000030200000A020000090200004E0300004D030000300200002F0200002A0200002902000024020000230200001E0200001D0200004A00000049000000210000000000000000000000000000000000000000000000000000000B00000044000000430000007400000073000000180200001702000012020000110200000C0200000B0200004F0300000000000032020000310200002C0200002B0200002602000025020000200200001F0200004C0000004B000000FFFFFFFF00000000080000000700000024000000230000000C000000FFFFFFFF460000004500000076000000750000001A0200001902000014020000130200000E0200000D020000510300005003000034020000330200002E0200002D020000280200002702000022020000210200004E0000004D000000FFFFFFFF220000000A000000090000001A0000001900000000000000FFFFFFFF480000004700000078000000770000001C0200001B0200001602000015020000100200000F020000520300000000000036020000350200003C0200003B020000420200004102000048020000470200004E0200004D02000054020000530200005A02000059020000600200005F02000066020000650200006C0200006B020000720200007102000078020000770200007E0200007D0200008402000083020000540300005303000038020000370200003E0200003D02000044020000430200004A02000049020000500200004F02000056020000550200005C0200005B020000620200006102000068020000670200006E0200006D02000074020000730200007A02000079020000800200007F020000860200008502000055030000000000003A02000039020000400200003F02000046020000450200004C0200004B020000520200005102000058020000570200005E0200005D02000064020000630200006A02000069020000700200006F02000076020000750200007C0200007B020000820200008102000088020000870200005703000056030000D8020000D7020000D2020000D1020000CC020000CB020000C6020000C5020000C0020000BF020000BA020000B9020000B4020000B3020000AE020000AD020000A8020000A7020000A2020000A10200009C0200009B0200009602000095020000900200008F0200008A020000890200005803000000000000DA020000D9020000D4020000D3020000CE020000CD020000C8020000C7020000C2020000C1020000BC020000BB020000B6020000B5020000B0020000AF020000AA020000A9020000A4020000A30200009E0200009D020000980200009702000092020000910200008C0200008B0200005A03000059030000DC020000DB020000D6020000D5020000D0020000CF020000CA020000C9020000C4020000C3020000BE020000BD020000B8020000B7020000B2020000B1020000AC020000AB020000A6020000A5020000A00200009F0200009A0200009902000094020000930200008E0200008D0200005B03000000000000DE020000DD020000E4020000E3020000EA020000E9020000F0020000EF020000F6020000F5020000FC020000FB020000020300000103000008030000070300000E0300000D03000014030000130300001A03000019030000200300001F03000026030000250300002C0300002B0300005D0300005C030000E0020000DF020000E6020000E5020000EC020000EB020000F2020000F1020000F8020000F7020000FE020000FD02000004030000030300000A03000009030000100300000F03000016030000150300001C0300001B030000220300002103000028030000270300002E0300002D0300005E03000000000000E2020000E1020000E8020000E7020000EE020000ED020000F4020000F3020000FA020000F902000000030000FF02000006030000050300000C0300000B030000120300001103000018030000170300001E0300001D03000024030000230300002A03000029030000300300002F030000600300005F030000");
		}
		if (8u != 0)
		{
			fld_79 = array;
		}
		int[] array2 = new int[144];
		if (6u != 0)
		{
			fld_80 = array2;
		}
		fld_81 = 2;
		fld_83 = 1;
		fld_84 = 1;
		fld_81 = _0002;
		for (int i = 0; i < 144; i++)
		{
			fld_80[i] = 33;
		}
	}

	static T19()
	{
		if (8u != 0)
		{
			fld_77 = "^[\\000-\\377]*$";
		}
		int[,] array = new int[60, 6];
		if (2u != 0)
		{
			__RvaInit.Load(array, "000000000D00000060000000C0000000E000000000000000010000004100000061000000C1000000E100000001000000020000004200000062000000C2000000E200000002000000030000004300000063000000C3000000E300000003000000040000004400000064000000C4000000E400000004000000050000004500000065000000C5000000E500000005000000060000004600000066000000C6000000E600000006000000070000004700000067000000C7000000E700000007000000080000004800000068000000C8000000E800000008000000090000004900000069000000C9000000E9000000090000000A0000004A0000006A000000CA000000EA0000000A0000000B0000004B0000006B000000CB000000EB0000000B0000000C0000004C0000006C000000CC000000EC0000000C0000000D0000004D0000006D000000CD000000ED0000000D0000000E0000004E0000006E000000CE000000EE0000000E0000000F0000004F0000006F000000CF000000EF0000000F000000100000005000000070000000D0000000F000000010000000110000005100000071000000D1000000F100000011000000120000005200000072000000D2000000F200000012000000130000005300000073000000D3000000F300000013000000140000005400000074000000D4000000F400000014000000150000005500000075000000D5000000F500000015000000160000005600000076000000D6000000F600000016000000170000005700000077000000D7000000F700000017000000180000005800000078000000D8000000F800000018000000190000005900000079000000D9000000F9000000190000001A0000005A0000007A000000DA000000FA0000001A0000001B000000FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF1C0000001C0000001C0000001C0000001C000000FFFFFFFF1D0000001D0000001D0000001D0000001D000000FFFFFFFF1E0000001E0000001E0000001E0000001E0000001B0000001F000000FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF20000000200000007B000000DB000000FB0000001C00000021000000FFFFFFFFFFFFFFFFDC000000FC0000001D00000022000000220000007D000000DD000000FD0000001E00000023000000230000007E000000DE000000FE0000001F00000024000000240000007F000000DF000000FF0000009F00000025000000250000003B000000AA000000A1000000A000000026000000260000003C000000AC000000A8000000A200000027000000270000003D000000B1000000AB000000A300000028000000280000003E000000B2000000AF000000A400000029000000290000003F000000B3000000B0000000A50000002A0000002A0000005B000000B5000000B4000000A60000002B0000002B0000005C000000B9000000B7000000A70000002C0000002C0000005D000000BA000000B8000000A90000002D0000002D0000005E000000BC000000BB000000AD0000002E0000002E0000005F000000BD000000BF000000AE0000002F0000002F00000020000000BE0000008A000000B600000030000000300000002C000000800000008B0000009500000031000000310000002E000000810000008C0000009600000032000000320000002F000000820000008D0000009700000033000000330000003A000000830000008E00000098000000340000003400000040000000840000008F0000009900000035000000350000002100000085000000900000009A00000036000000360000007C00000086000000910000009B0000003700000037000000FFFFFFFF87000000920000009C0000003800000038000000FFFFFFFF88000000930000009D0000003900000039000000FFFFFFFF89000000940000009E0000003A0000003A000000FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF3B000000FFFFFFFFFFFFFFFF200000002000000020000000");
		}
		if (3u != 0)
		{
			fld_78 = array;
		}
	}

	public bool mth_163()
	{
		_ = 7;
		if (2 == 0)
		{
		}
		return fld_82;
	}

	public void mth_164(bool p_0)
	{
		bool flag = p_0;
		if (5u != 0)
		{
			fld_82 = flag;
		}
	}

	public int mth_165()
	{
		_ = 7;
		if (4 == 0)
		{
		}
		return fld_83;
	}

	public void mth_166(int p_0)
	{
		if (p_0 < 1 || p_0 > 8)
		{
			if (true)
			{
				fld_83 = 1;
			}
		}
		else if (3u != 0)
		{
			fld_83 = p_0;
		}
	}

	public int mth_167()
	{
		_ = 1;
		if (7 == 0)
		{
		}
		return fld_84;
	}

	public void mth_168(int p_0)
	{
		if (p_0 < 1 || p_0 > 8)
		{
			if (0 == 0)
			{
				fld_84 = 1;
			}
		}
		else if (7u != 0)
		{
			fld_84 = p_0;
		}
	}

	public override bool mth_1251()
	{
		return true;
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_77))
		{
			throw new BarcodeException(11000);
		}
		if (0 == 0)
		{
			base.mth_1226();
		}
		mth_171();
	}

	protected virtual void mth_171()
	{
		if (true)
		{
			mth_172();
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (5u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int i;
		if (3u != 0)
		{
			i = 0;
		}
		for (; i < 144; i++)
		{
			stringBuilder2.Append(mth_179(fld_80[i], 6));
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0401574803 - 0.01732283465 * Math.Sin(Math.PI / 6.0);
		int num4 = 0;
		for (int j = 0; j < 33; j++)
		{
			for (int k = 0; k < 30; k++)
			{
				num4 = fld_79[j, k];
				mth_1233(num, num2, 0.0346456693, 0.0401574803, num4 == -1 || (num4 > 0 && stringBuilder2[num4 - 1] == '1'));
				num += 0.0346456693;
			}
			num = ((j % 2 == 0) ? 0.01732283465 : 0.0);
			num2 += num3;
		}
	}

	private void mth_172()
	{
		string text = (fld_82 ? mth_187(mth_1189()) : mth_1189());
		string text2;
		if (8u != 0)
		{
			text2 = text;
		}
		bool flag = fld_84 > 1;
		if (true)
		{
			fld_85 = flag;
		}
		if (fld_83 > fld_84)
		{
			int num = fld_84;
			if (8u != 0)
			{
				fld_83 = num;
			}
		}
		string s;
		if (8u != 0)
		{
			s = null;
		}
		if (fld_81 == 2 || fld_81 == 3)
		{
			try
			{
				int num2;
				if (5u != 0)
				{
					num2 = 0;
				}
				int num3;
				if (3u != 0)
				{
					num3 = 0;
				}
				string text3 = null;
				if (text2.StartsWith(mth_177()))
				{
					int num4 = text2.IndexOf('\u001d');
					int num5 = text2.IndexOf('\u001d', num4 + 1);
					int num6 = text2.IndexOf('\u001d', num5 + 1);
					int num7 = text2.IndexOf('\u001d', num6 + 1);
					text3 = text2.Substring(9, num5 - 9);
					num2 = int.Parse(text2.Substring(num5 + 1, 3));
					num3 = int.Parse(text2.Substring(num6 + 1, 3));
					s = text2.Substring(0, 9) + text2.Substring(num7 + 1);
				}
				else
				{
					int num8 = text2.IndexOf('\u001d');
					text3 = text2.Substring(0, num8);
					num2 = int.Parse(text2.Substring(num8 + 1, 3));
					num3 = int.Parse(text2.Substring(num8 + 5, 3));
					s = text2.Substring(num8 + 9);
				}
				if (fld_81 == 2)
				{
					mth_173(text3, num2, num3);
				}
				else
				{
					mth_174(text3, num2, num3);
				}
			}
			catch
			{
				throw new BarcodeException(11000);
			}
		}
		if (fld_81 == 4 || fld_81 == 5 || fld_81 == 6)
		{
			fld_80[0] = fld_81;
			s = text2;
			if (fld_85)
			{
				fld_80[1] = 33;
				fld_80[2] = mth_188();
			}
		}
		Encoding encoding = Encoding.GetEncoding(28591);
		mth_184(encoding.GetBytes(s));
		mth_175();
		int p_ = ((fld_81 != 5) ? 40 : 56);
		mth_176(p_);
	}

	private void mth_173(string p_0, int p_1, int p_2)
	{
		string text = mth_179(p_2, 10) + mth_179(p_1, 10) + mth_179(p_0.Length, 6) + mth_179(int.Parse(p_0), 30) + "0010";
		string text2;
		if (uint.MaxValue != 0)
		{
			text2 = text;
		}
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		while (num < 10)
		{
			fld_80[9 - num] = mth_180(text2.Substring(num * 6, 6));
			int num2 = num + 1;
			if (8u != 0)
			{
				num = num2;
			}
		}
	}

	private void mth_174(string p_0, int p_1, int p_2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (6u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		stringBuilder2.Append(mth_179(p_2, 10));
		stringBuilder2.Append(mth_179(p_1, 10));
		string text = p_0.ToUpper().PadRight(6, ' ');
		string text2;
		if (7u != 0)
		{
			text2 = text;
		}
		int i;
		if (2u != 0)
		{
			i = 0;
		}
		for (; i < 6; i++)
		{
			if (T110.mth_452(text2[i]))
			{
				stringBuilder2.Append(mth_179((byte)text2[i] - 64, 6));
			}
			else if (T110.mth_451(text2[i]))
			{
				stringBuilder2.Append(mth_179((byte)text2[i], 6));
			}
			else
			{
				stringBuilder2.Append(mth_179(32, 6));
			}
		}
		stringBuilder2.Append("0011");
		string text3 = stringBuilder2.ToString();
		for (int j = 0; j < 10; j++)
		{
			fld_80[9 - j] = mth_180(text3.Substring(j * 6, 6));
		}
	}

	private void mth_175()
	{
		int[] array = new int[20];
		int[] array2;
		if (5u != 0)
		{
			array2 = array;
		}
		int[] sourceArray = fld_80;
		if (6u != 0)
		{
			Array.Copy(sourceArray, array2, 10);
		}
		int[] array3 = new int[array2.Length + 1];
		int[] p_;
		if (6u != 0)
		{
			p_ = array3;
		}
		Array.Copy(array2, p_, 10);
		T207 t = new T207();
		t.mth_1416(67);
		t.mth_1417(10, 1);
		t.mth_1418(ref p_, 10);
		Array.Copy(p_, 10, fld_80, 10, 10);
	}

	private void mth_176(int p_0)
	{
		int num;
		if (true)
		{
			num = 68;
		}
		if (p_0 == 40)
		{
			if (true)
			{
				num = 84;
			}
		}
		int[] array = new int[num / 2];
		int[] array2;
		if (true)
		{
			array2 = array;
		}
		int[] array3 = new int[num / 2];
		int[] array4;
		if (uint.MaxValue != 0)
		{
			array4 = array3;
		}
		for (int i = 0; i < num; i++)
		{
			if (i % 2 == 0)
			{
				array2[i / 2] = fld_80[i + 20];
			}
			else
			{
				array4[(i - 1) / 2] = fld_80[i + 20];
			}
		}
		int[] p_1 = new int[array2.Length + p_0 / 2 + 1];
		Array.Copy(array2, p_1, array2.Length);
		int[] p_2 = new int[array4.Length + p_0 / 2 + 1];
		Array.Copy(array4, p_2, array4.Length);
		T207 t = new T207();
		t.mth_1416(67);
		t.mth_1417(p_0 / 2, 1);
		t.mth_1418(ref p_1, num / 2);
		t.mth_1418(ref p_2, num / 2);
		int num2 = 20;
		for (int i = 0; i < (num + p_0) / 2; i++)
		{
			fld_80[num2] = p_1[i];
			num2++;
			fld_80[num2] = p_2[i];
			num2++;
		}
	}

	private string mth_177()
	{
		return "[)>\u001e01\u001d";
	}

	private string mth_178(int p_0)
	{
		_ = 2;
		if (5 == 0)
		{
		}
		_ = 7;
		if (4 == 0)
		{
		}
		return mth_179(p_0, 0);
	}

	private string mth_179(int p_0, int p_1)
	{
		_ = 6;
		if (-1 == 0)
		{
		}
		string text = Convert.ToString(p_0, 2);
		_ = 2;
		if (false)
		{
		}
		return text.PadLeft(p_1, '0');
	}

	private int mth_180(string p_0)
	{
		_ = 4;
		if (3 == 0)
		{
		}
		return Convert.ToInt32(p_0, 2);
	}

	private byte mth_181(string p_0)
	{
		_ = 0;
		if (false)
		{
		}
		return Convert.ToByte(p_0, 2);
	}

	private int mth_182(int p_0)
	{
		int length = fld_78.GetLength(0);
		int num;
		if (8u != 0)
		{
			num = length;
		}
		int num2;
		if (2u != 0)
		{
			num2 = 0;
		}
		while (num2 < num)
		{
			if (fld_78[num2, 1] == p_0)
			{
				return 1;
			}
			if (fld_78[num2, 2] == p_0)
			{
				return 2;
			}
			if (fld_78[num2, 3] == p_0)
			{
				return 3;
			}
			if (fld_78[num2, 4] == p_0)
			{
				return 4;
			}
			if (fld_78[num2, 5] == p_0)
			{
				return 5;
			}
			int num3 = num2 + 1;
			if (0 == 0)
			{
				num2 = num3;
			}
		}
		return -1;
	}

	private int mth_183(int p_0, int p_1)
	{
		int length = fld_78.GetLength(0);
		int num;
		if (2u != 0)
		{
			num = length;
		}
		int num2;
		if (6u != 0)
		{
			num2 = 0;
		}
		while (num2 < num)
		{
			if (fld_78[num2, p_1] == p_0)
			{
				return fld_78[num2, 0];
			}
			int num3 = num2 + 1;
			if (8u != 0)
			{
				num2 = num3;
			}
		}
		return -1;
	}

	private void mth_184(byte[] p_0)
	{
		int num;
		if (2u != 0)
		{
			num = 1;
		}
		if (4u != 0)
		{
			int num2 = -1;
		}
		if (3u != 0)
		{
			int num3 = 0;
		}
		if (6u != 0)
		{
			int num4 = 0;
		}
		ArrayList arrayList = new ArrayList();
		ArrayList p_1;
		if (2u != 0)
		{
			p_1 = arrayList;
		}
		if (0 == 0)
		{
			int num5 = 0;
		}
		bool flag;
		if (4u != 0)
		{
			flag = false;
		}
		int num6 = p_0.Length;
		int num7;
		if (2u != 0)
		{
			num7 = num6;
		}
		int num8;
		if (5u != 0)
		{
			num8 = 0;
		}
		while (num8 < num7)
		{
			int num9 = mth_185(p_0, num8);
			int num5;
			if (8u != 0)
			{
				num5 = num9;
			}
			if (num5 >= 9)
			{
				p_1.Add(31);
				mth_186(ref p_1, p_0, num8);
				num8 += 9;
				continue;
			}
			int num3 = p_0[num8];
			int num2;
			int num4;
			if (num5 > 0)
			{
				if (num == 1)
				{
					p_1.Add(mth_183(num3, num));
					num8++;
					continue;
				}
				num2 = 1;
			}
			else
			{
				num4 = mth_183(num3, num);
				if (num4 > -1)
				{
					p_1.Add(num4);
					num8++;
					continue;
				}
				num2 = mth_182(num3);
			}
			num4 = mth_183(num3, num2);
			if (num == num2)
			{
				p_1.Add(num4);
			}
			else
			{
				switch (num)
				{
				case 1:
					switch (num2)
					{
					case 2:
						if (num8 + 1 < num7 && mth_183(p_0[num8 + 1], 2) > -1 && mth_183(p_0[num8 + 1], 1) == -1)
						{
							num = num2;
							p_1.Add(63);
						}
						else
						{
							p_1.Add(59);
							flag = true;
						}
						break;
					case 3:
						p_1.Add(60);
						flag = true;
						break;
					case 4:
						p_1.Add(61);
						flag = true;
						break;
					case 5:
						p_1.Add(62);
						flag = true;
						break;
					}
					break;
				case 2:
					switch (num2)
					{
					case 1:
						if (num8 + 1 < num7 && mth_183(p_0[num8 + 1], 1) > -1 && num8 + 2 < num7 && mth_183(p_0[num8 + 2], 1) > -1 && num8 + 3 < num7 && mth_183(p_0[num8 + 3], 1) > -1)
						{
							num = num2;
							p_1.Add(63);
							break;
						}
						if (num8 + 1 < num7 && mth_183(p_0[num8 + 1], 1) > -1 && num8 + 2 < num7 && mth_183(p_0[num8 + 2], 1) > -1)
						{
							p_1.Add(57);
							p_1.Add(mth_183(num3, num2));
							num8++;
							num3 = p_0[num8];
							p_1.Add(mth_183(num3, num2));
							num8++;
							num3 = p_0[num8];
							p_1.Add(mth_183(num3, num2));
							num8++;
							continue;
						}
						if (num8 + 1 < num7 && mth_183(p_0[num8 + 1], 1) > -1)
						{
							p_1.Add(56);
							p_1.Add(mth_183(num3, num2));
							num8++;
							num3 = p_0[num8];
							p_1.Add(mth_183(num3, num2));
							num8++;
							continue;
						}
						p_1.Add(59);
						flag = true;
						break;
					case 3:
						p_1.Add(60);
						flag = true;
						break;
					case 4:
						p_1.Add(61);
						flag = true;
						break;
					case 5:
						p_1.Add(62);
						flag = true;
						break;
					}
					break;
				case 3:
					switch (num2)
					{
					case 1:
						num = num2;
						p_1.Add(58);
						break;
					case 2:
						num = num2;
						p_1.Add(63);
						break;
					case 4:
						p_1.Add(61);
						flag = true;
						break;
					case 5:
						p_1.Add(62);
						flag = true;
						break;
					}
					break;
				case 4:
					switch (num2)
					{
					case 1:
						num = num2;
						p_1.Add(58);
						break;
					case 2:
						num = num2;
						p_1.Add(63);
						break;
					case 3:
						p_1.Add(60);
						flag = true;
						break;
					case 5:
						p_1.Add(62);
						flag = true;
						break;
					}
					break;
				case 5:
					switch (num2)
					{
					case 1:
						num = num2;
						p_1.Add(58);
						break;
					case 2:
						num = num2;
						p_1.Add(63);
						break;
					case 3:
						p_1.Add(60);
						flag = true;
						break;
					case 4:
						p_1.Add(61);
						flag = true;
						break;
					}
					break;
				}
				if (flag)
				{
					p_1.Add(mth_183(num3, num2));
					flag = false;
				}
				else
				{
					p_1.Add(mth_183(num3, num));
				}
			}
			num8++;
		}
		int[] array = (int[])p_1.ToArray(typeof(int));
		int num10 = (fld_85 ? 2 : 0);
		if (fld_81 == 2 || fld_81 == 3)
		{
			if (array.Length + num10 > 84)
			{
				throw new BarcodeException(15000);
			}
		}
		else if (fld_81 == 4 || fld_81 == 6)
		{
			if (array.Length + num10 > 93)
			{
				throw new BarcodeException(15000);
			}
		}
		else if (array.Length + num10 > 77)
		{
			throw new BarcodeException(15000);
		}
		if (fld_81 == 2 || fld_81 == 3)
		{
			if (fld_85)
			{
				fld_80[20] = 33;
				fld_80[21] = mth_188();
			}
			Array.Copy(array, 0, fld_80, 20 + num10, array.Length);
		}
		if (fld_81 == 4 || fld_81 == 6 || fld_81 == 5)
		{
			if (array.Length < 9 - num10)
			{
				Array.Copy(array, 0, fld_80, 1 + num10, array.Length);
			}
			else
			{
				Array.Copy(array, 0, fld_80, 1 + num10, 9 - num10);
			}
			if (array.Length > 9 - num10)
			{
				Array.Copy(array, 9 - num10, fld_80, 20 + num10, array.Length - 9 + num10);
			}
		}
	}

	private int mth_185(byte[] p_0, int p_1)
	{
		int num = p_0.Length;
		int num2;
		if (4u != 0)
		{
			num2 = num;
		}
		if (p_1 >= num2)
		{
			return 0;
		}
		int num3;
		if (4u != 0)
		{
			num3 = 0;
		}
		int i;
		if (uint.MaxValue != 0)
		{
			i = p_1;
		}
		for (; i < num2 && p_0[i] >= 48 && p_0[i] <= 57; i++)
		{
			num3++;
		}
		return num3;
	}

	private void mth_186(ref ArrayList p_0, byte[] p_1, int p_2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (2u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int i = default;
		if (0 == 0)
		{
			i = p_2;
		}
		for (; i < p_2 + 9; i++)
		{
			int num = p_1[i] - 48;
			int num2;
			if (uint.MaxValue != 0)
			{
				num2 = num;
			}
			stringBuilder2.Append(num2.ToString());
		}
		string text = mth_179(int.Parse(stringBuilder2.ToString()), 30);
		for (int j = 0; j < 5; j++)
		{
			p_0.Add(mth_180(text.Substring(j * 6, 6)));
		}
	}

	private string mth_187(string p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (6u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num;
		if (8u != 0)
		{
			num = 0;
		}
		int length = p_0.Length;
		int num2 = default;
		if (0 == 0)
		{
			num2 = length;
		}
		int num3 = 0;
		while (num < num2)
		{
			if (p_0[num] == '~' && num + 1 < num2 && T110.mth_451(p_0[num + 1]) && num + 2 < num2 && T110.mth_451(p_0[num + 2]) && num + 3 < num2 && T110.mth_451(p_0[num + 3]))
			{
				num3 = int.Parse(p_0.Substring(num + 1, 3));
				stringBuilder2.Append((char)num3);
				num += 4;
			}
			else
			{
				stringBuilder2.Append(p_0[num]);
				num++;
			}
		}
		return stringBuilder2.ToString();
	}

	private int mth_188()
	{
		_ = -1;
		if (3 == 0)
		{
		}
		_ = 0;
		if (4 == 0)
		{
		}
		_ = 2;
		if (2 == 0)
		{
		}
		return mth_180(mth_179(fld_83 - 1, 3) + mth_179(fld_84 - 1, 3));
	}
}
