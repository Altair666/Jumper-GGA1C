using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T101 : T172
{
	private double fld_830;

	private double fld_831;

	private double fld_832;

	private static readonly int[,] fld_833;

	private static readonly int[,] fld_834;

	private AztecCodeFormat fld_835;

	private int fld_836;

	private int fld_837;

	private int[] fld_838;

	private int fld_839;

	private int[,] fld_840;

	private char[] fld_841;

	private char[] fld_842;

	protected Dictionary<int, int> fld_843;

	private Encoding fld_844;

	private string fld_845;

	protected bool fld_846;

	public T101()
	{
		if (3u != 0)
		{
			fld_836 = 23;
		}
		if (8u != 0)
		{
			fld_837 = -1;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (6u != 0)
		{
			fld_843 = dictionary;
		}
		fld_844 = Encoding.GetEncoding("ISO-8859-1");
		fld_845 = "ISO-8859-1";
		fld_832 = 0.02;
		fld_831 = 0.0;
	}

	static T101()
	{
		int[,] array = new int[36, 8];
		if (8u != 0)
		{
			__RvaInit.Load(array, "010000000F0000001100000006000000660000000D0000000C00000006000000010000001300000015000000060000007E000000120000000F0000000800000002000000130000002800000006000000F000000028000000210000001300000002000000170000003000000006000000200100003100000028000000180000000300000017000000330000000800000098010000460000003900000021000000030000001B0000003C00000008000000E0010000540000004400000028000000040000001B0000004C00000008000000600200006E0000005900000035000000040000001F0000005800000008000000C002000080000000680000003E00000005000000250000007800000008000000C0030000B2000000900000005700000006000000290000009C00000008000000E0040000E8000000BB00000072000000070000002D000000C4000000080000002006000026010000EC000000910000000800000031000000F000000008000000800700006A01000023010000B30000000900000035000000E60000000A000000FC080000B10100005C010000D60000000A00000039000000100100000A000000A00A0000040200009E010000000100000B0000003D0000003C0100000A000000580C000059020000E20100002A0100000C000000430000006C0100000A000000380E0000B30200002A020000570100000D00000047000000A00100000A00000040100000190300007C0200008A0100000E0000004B000000D60100000A0000005C12000080030000CE020000BE0100000F0000004F000000100200000A000000A0140000F003000028030000F601000010000000530000004C0200000A000000F816000063040000840300002F02000011000000570000008C0200000A00000078190000DE040000E60300006D020000120000005B000000D00200000A000000201C00006205000050040000AF020000130000005F000000160300000A000000DC1E0000E7050000BA040000F10200001400000065000000600300000A000000C0210000750600002C050000380300001500000069000000AC0300000A000000B824000009070000A205000082030000160000006D000000FC0300000A000000D8270000A40700001E060000D00300001700000071000000980300000C000000202B0000440800009E060000200400001800000075000000E00300000C000000802E0000E9080000220700007204000019000000790000002A0400000C000000F831000094090000AB070000C80400001A0000007D000000780400000C000000A0350000480A00003B080000220500001B00000083000000C80400000C00000060390000020B0000D00800007F0500001C000000870000001A0500000C000000383D0000BF0B000067090000DD0500001D0000008B000000700500000C00000040410000850C0000050A0000400600001E0000008F000000C80500000C00000060450000510D0000A80A0000A60600001F00000093000000220600000C00000098490000200E00004E0B00000E0700002000000097000000800600000C000000004E0000F80E0000FB0B00007A070000");
		}
		if (8u != 0)
		{
			fld_833 = array;
		}
		int[,] array2 = new int[32, 6];
		if (4u != 0)
		{
			__RvaInit.Load(array2, "00000000FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF010000002000000020000000200000000D00000020000000020000004100000061000000010000000A0D00003000000003000000420000006200000002000000202E00003100000004000000430000006300000003000000202C00003200000005000000440000006400000004000000203A0000330000000600000045000000650000000500000021000000340000000700000046000000660000000600000022000000350000000800000047000000670000000700000023000000360000000900000048000000680000000800000024000000370000000A00000049000000690000000900000025000000380000000B0000004A0000006A0000000A00000026000000390000000C0000004B0000006B0000000B000000270000002C0000000D0000004C0000006C0000000C000000280000002E0000000E0000004D0000006D0000000D00000029000000FFFFFFFF0F0000004E0000006E0000001B0000002A000000FFFFFFFF100000004F0000006F0000001C0000002B000000FFFFFFFF1100000050000000700000001D0000002C000000FFFFFFFF1200000051000000710000001E0000002D000000FFFFFFFF1300000052000000720000001F0000002E000000FFFFFFFF140000005300000073000000400000002F000000FFFFFFFF1500000054000000740000005C0000003A000000FFFFFFFF1600000055000000750000005E0000003B000000FFFFFFFF1700000056000000760000005F0000003C000000FFFFFFFF180000005700000077000000600000003D000000FFFFFFFF1900000058000000780000007C0000003E000000FFFFFFFF1A00000059000000790000007E0000003F000000FFFFFFFF1B0000005A0000007A0000007F0000005B000000FFFFFFFF1C000000FFFFFFFFFFFFFFFFFFFFFFFF5D000000FFFFFFFF1D000000FFFFFFFFFFFFFFFFFFFFFFFF7B000000FFFFFFFF1E000000FFFFFFFFFFFFFFFFFFFFFFFF7D000000FFFFFFFF1F000000FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
		}
		fld_834 = array2;
	}

	public override bool mth_1251()
	{
		return true;
	}

	public double mth_307()
	{
		_ = 1;
		if (false)
		{
		}
		return fld_832;
	}

	public void mth_308(double p_0)
	{
		if (3u != 0)
		{
			fld_832 = p_0;
		}
	}

	public int mth_309()
	{
		_ = 7;
		if (-1 == 0)
		{
		}
		return fld_836;
	}

	public void mth_310(int p_0)
	{
		if (p_0 < 5 || p_0 > 95)
		{
			if (7u != 0)
			{
				fld_836 = 23;
			}
		}
		else if (0 == 0)
		{
			fld_836 = p_0;
		}
	}

	public AztecCodeFormat mth_311()
	{
		_ = -1;
		if (4 == 0)
		{
		}
		return fld_835;
	}

	public void mth_312(AztecCodeFormat p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_835 = p_0;
		}
	}

	public int mth_313()
	{
		_ = 0;
		if (4 == 0)
		{
		}
		return fld_837;
	}

	public void mth_314(int p_0)
	{
		if (p_0 < 0 || p_0 > 255)
		{
			if (5u != 0)
			{
				fld_837 = -1;
			}
		}
		else if (3u != 0)
		{
			fld_837 = p_0;
		}
	}

	public string mth_315()
	{
		_ = 8;
		if (3 == 0)
		{
		}
		return fld_845;
	}

	public void mth_316(string p_0)
	{
		if (true)
		{
			fld_845 = p_0;
		}
		try
		{
			Encoding encoding = Encoding.GetEncoding(p_0);
			if (2u != 0)
			{
				fld_844 = encoding;
			}
		}
		catch
		{
			try
			{
				Encoding encoding2 = Encoding.GetEncoding(int.Parse(p_0));
				if (7u != 0)
				{
					fld_844 = encoding2;
				}
			}
			catch
			{
				fld_844 = Encoding.GetEncoding("ISO-8859-1");
			}
		}
	}

	public bool mth_317()
	{
		_ = 0;
		if (7 == 0)
		{
		}
		return fld_846;
	}

	public void mth_318(bool p_0)
	{
		bool flag = p_0;
		if (6u != 0)
		{
			fld_846 = flag;
		}
	}

	protected void mth_319(string p_0)
	{
		if (string.IsNullOrEmpty(p_0) && (fld_837 <= -1 || fld_837 >= 256))
		{
			throw new BarcodeException(10000);
		}
		List<int> list = new List<int>();
		List<int> list2;
		if (true)
		{
			list2 = list;
		}
		int length = p_0.Length;
		int num;
		if (uint.MaxValue != 0)
		{
			num = length;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		for (; i < num; i++)
		{
			if (fld_846 && p_0[i] == '~')
			{
				if (i + 1 < num)
				{
					if (p_0[i + 1] == '1')
					{
						list2.Add(1001);
						int num2 = i + 1;
						if (8u != 0)
						{
							i = num2;
						}
					}
					else if (p_0[i + 1] == '7')
					{
						if (i + 7 >= num || !mth_321(p_0[i + 2]) || !mth_321(p_0[i + 3]) || !mth_321(p_0[i + 4]) || !mth_321(p_0[i + 5]) || !mth_321(p_0[i + 6]) || !mth_321(p_0[i + 7]))
						{
							throw new BarcodeException(14001, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14001]);
						}
						try
						{
							int num3 = int.Parse(p_0.Substring(i + 2, 6));
							int value;
							if (3u != 0)
							{
								value = num3;
							}
							list2.Add(1002);
							fld_843.Add(list2.Count - 1, value);
							int num4 = i + 7;
							if (true)
							{
								i = num4;
							}
						}
						catch
						{
							throw new BarcodeException(14001, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14001]);
						}
					}
					else if (p_0[i + 1] == 'd')
					{
						if (i + 4 >= num || !mth_321(p_0[i + 2]) || !mth_321(p_0[i + 3]) || !mth_321(p_0[i + 4]))
						{
							throw new BarcodeException(14002, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14002]);
						}
						try
						{
							list2.Add(byte.Parse(p_0.Substring(i + 2, 3)));
							int num5 = i + 4;
							if (8u != 0)
							{
								i = num5;
							}
						}
						catch
						{
							throw new BarcodeException(14002, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14002]);
						}
					}
					else if (p_0[i + 1] == 'h')
					{
						if (i + 3 >= num)
						{
							throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
						}
						try
						{
							int num6 = Convert.ToInt32(p_0.Substring(i + 2, 2), 16);
							int num7;
							if (7u != 0)
							{
								num7 = num6;
							}
							if (num7 > 255)
							{
								throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
							}
							list2.Add(num7);
							int num8 = i + 3;
							if (8u != 0)
							{
								i = num8;
							}
						}
						catch
						{
							throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
						}
					}
					else if (p_0[i + 1] == '~')
					{
						list2.Add((byte)p_0[i + 1]);
						int num9 = i + 1;
						if (4u != 0)
						{
							i = num9;
						}
					}
					else
					{
						list2.AddRange(T110.mth_454(fld_844.GetBytes(p_0.Substring(i, 1))));
					}
				}
				else
				{
					list2.AddRange(T110.mth_454(fld_844.GetBytes(p_0.Substring(i, 1))));
				}
			}
			else
			{
				list2.AddRange(T110.mth_454(fld_844.GetBytes(p_0.Substring(i, 1))));
			}
		}
		fld_838 = list2.ToArray();
	}

	protected bool mth_320(string p_0)
	{
		_ = 8;
		if (6 == 0)
		{
		}
		if (p_0 != null)
		{
			_ = 7;
			if (8 == 0)
			{
			}
			if (p_0.Length != 0)
			{
				_ = 0;
				if (false)
				{
				}
				return mth_321(p_0[0]);
			}
		}
		return false;
	}

	protected bool mth_321(char p_0)
	{
		_ = 6;
		if (-1 == 0)
		{
		}
		char c = p_0;
		_ = 6;
		if (4 == 0)
		{
		}
		return mth_322((byte)c);
	}

	protected bool mth_322(byte p_0)
	{
		byte b = p_0;
		_ = 0;
		if (5 == 0)
		{
		}
		if (b >= 48)
		{
			byte b2 = p_0;
			_ = 8;
			if (7 == 0)
			{
			}
			return b2 <= 57;
		}
		return false;
	}

	private void mth_323()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			string p_ = mth_1189();
			if (8u != 0)
			{
				mth_319(p_);
			}
			string text = mth_337(fld_838);
			string text2;
			if (3u != 0)
			{
				text2 = text;
			}
			int num = (int)Math.Ceiling((double)(text2.Length * 100) / (double)(100 - fld_836));
			int num2;
			if (true)
			{
				num2 = num;
			}
			int num3 = (int)Math.Ceiling(300.0 / (double)(100 - fld_836));
			int num4;
			if (uint.MaxValue != 0)
			{
				num4 = num3;
			}
			if (fld_835 == AztecCodeFormat.fld_1447)
			{
				if (5u != 0)
				{
					fld_839 = 0;
				}
			}
			else
			{
				AztecCodeFormat num5 = fld_835 - 1;
				if (4u != 0)
				{
					fld_839 = (int)num5;
				}
			}
			if (fld_833[fld_839, 4] < num2 + num4 * fld_833[fld_839, 3])
			{
				if (fld_835 == AztecCodeFormat.fld_1447)
				{
					int num6 = mth_332(fld_839, num2, num4);
					if (uint.MaxValue != 0)
					{
						fld_839 = num6;
					}
				}
				else if (6u != 0)
				{
					fld_839 = -1;
				}
			}
			if (fld_839 == -1)
			{
				throw new BarcodeException(15000);
			}
			int num7 = fld_833[fld_839, 3];
			int[] array = mth_334(num7, text2);
			int num8 = array.Length;
			int num9 = fld_833[fld_839, 2] - num8;
			if (num9 < 0)
			{
				num9 = 0;
			}
			int[] p_2 = new int[num8 + num9 + 1];
			Array.Copy(array, p_2, num8);
			int p_3 = mth_330(num7);
			if (num9 > 0)
			{
				T207 t = new T207();
				t.mth_1416(p_3);
				t.mth_1417(num9, 1);
				t.mth_1418(ref p_2, num8);
			}
			int p_4 = fld_833[fld_839, 1];
			int p_5 = fld_833[fld_839, 0];
			string p_6 = mth_343(p_5, num8, mth_331());
			mth_324(p_4, num7, mth_331(), p_6, p_2);
			mth_1225().Add("AztecCodeFormat", (AztecCodeFormat)(fld_839 + 1));
		}
		else if (fld_837 > -1 && fld_837 < 256)
		{
			T207 t2 = new T207();
			t2.mth_1416(19);
			string text3 = mth_342(fld_837, 8, p_2: true);
			int[] p_7 = new int[8]
			{
				Convert.ToInt32(text3.Substring(0, 4), 2),
				Convert.ToInt32(text3.Substring(4, 4), 2),
				0,
				0,
				0,
				0,
				0,
				0
			};
			t2.mth_1417(5, 1);
			t2.mth_1418(ref p_7, 2);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 7; i++)
			{
				stringBuilder.Append(mth_342(p_7[i] ^ 0xA, 4, p_2: true));
			}
			int num10 = 11;
			fld_840 = new int[num10, num10];
			mth_325(num10, p_1: true);
			mth_326(num10, p_1: true);
			mth_328(stringBuilder.ToString(), num10, p_2: true);
		}
	}

	private void mth_324(int p_0, int p_1, bool p_2, string p_3, int[] p_4)
	{
		int[,] array = new int[p_0, p_0];
		if (7u != 0)
		{
			fld_840 = array;
		}
		bool p_5 = p_2;
		if (4u != 0)
		{
			mth_325(p_0, p_5);
		}
		bool p_6 = p_2;
		if (8u != 0)
		{
			mth_326(p_0, p_6);
		}
		mth_327(p_0, p_2);
		mth_328(p_3, p_0, p_2);
		mth_329(p_4, p_1, p_0, p_2);
	}

	private void mth_325(int p_0, bool p_1)
	{
		int num;
		if (8u != 0)
		{
			num = 6;
		}
		if (p_1)
		{
			if (2u != 0)
			{
				num = 4;
			}
		}
		int num2 = (p_0 - 1) / 2;
		int num3;
		if (2u != 0)
		{
			num3 = num2;
		}
		int num4 = 0;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				num4 = (Math.Max(Math.Abs(i), Math.Abs(j)) + 1) % 2;
				fld_840[i + num3, j + num3] = num4;
			}
		}
	}

	private void mth_326(int p_0, bool p_1)
	{
		int num;
		if (7u != 0)
		{
			num = 6;
		}
		if (p_1)
		{
			if (3u != 0)
			{
				num = 4;
			}
		}
		int num2 = (p_0 - 1) / 2;
		int num3;
		if (4u != 0)
		{
			num3 = num2;
		}
		fld_840[-num - 1 + num3, -num + num3] = 1;
		fld_840[-num - 1 + num3, -num - 1 + num3] = 1;
		fld_840[-num + num3, -num - 1 + num3] = 1;
		fld_840[num + 1 + num3, -num - 1 + num3] = 1;
		fld_840[num + 1 + num3, num + num3] = 1;
		fld_840[num + 1 + num3, -num + num3] = 1;
	}

	private void mth_327(int p_0, bool p_1)
	{
		if (p_1)
		{
			return;
		}
		int num = (p_0 - 1) / 2;
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = num;
		}
		int num3 = -num2;
		int i;
		if (5u != 0)
		{
			i = num3;
		}
		for (; i <= num2; i++)
		{
			int num4 = -num2;
			int j;
			if (8u != 0)
			{
				j = num4;
			}
			for (; j <= num2; j++)
			{
				if (i % 16 == 0 || j % 16 == 0)
				{
					if ((i + j + 1) % 2 == 0)
					{
						fld_840[i + num2, j + num2] = 2;
					}
					else
					{
						fld_840[i + num2, j + num2] = 3;
					}
				}
			}
		}
	}

	public void mth_328(string p_0, int p_1, bool p_2)
	{
		int num = (p_1 - 1) / 2;
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = num;
		}
		int num3;
		if (3u != 0)
		{
			num3 = 6;
		}
		if (p_2)
		{
			if (0 == 0)
			{
				num3 = 4;
			}
		}
		int num4 = p_0.Length / 4;
		int num5;
		if (8u != 0)
		{
			num5 = num4;
		}
		int num6 = num2 - (num3 - 1);
		int num7;
		if (4u != 0)
		{
			num7 = num6;
		}
		int num8 = num2 - (num3 + 1);
		int num9;
		if (2u != 0)
		{
			num9 = num8;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		for (; i < num5; i++)
		{
			if (!p_2 && (fld_840[num7 + i, num9] == 2 || fld_840[num7 + i, num9] == 3))
			{
				int num10 = num7 + 1;
				if (8u != 0)
				{
					num7 = num10;
				}
			}
			fld_840[num7 + i, num9] = mth_333(p_0[i]);
		}
		num7 = num2 + num3 + 1;
		num9 = num2 - (num3 - 1);
		for (int j = 0; j < num5; j++)
		{
			if (!p_2 && (fld_840[num7, num9 + j] == 2 || fld_840[num7, num9 + j] == 3))
			{
				num9++;
			}
			fld_840[num7, num9 + j] = mth_333(p_0[num5 + j]);
		}
		num9 = num2 + num3 + 1;
		num7 = num2 + (num3 - 1);
		for (int k = 0; k < num5; k++)
		{
			if (!p_2 && (fld_840[num7 - k, num9] == 2 || fld_840[num7 - k, num9] == 3))
			{
				num7--;
			}
			fld_840[num7 - k, num9] = mth_333(p_0[num5 * 2 + k]);
		}
		num9 = num2 + (num3 - 1);
		num7 = num2 - (num3 + 1);
		for (int l = 0; l < num5; l++)
		{
			if (!p_2 && (fld_840[num7, num9 - l] == 2 || fld_840[num7, num9 - l] == 3))
			{
				num9--;
			}
			fld_840[num7, num9 - l] = mth_333(p_0[num5 * 3 + l]);
		}
	}

	private void mth_329(int[] p_0, int p_1, int p_2, bool p_3)
	{
		int num = (p_2 - 1) / 2;
		int num2;
		if (2u != 0)
		{
			num2 = num;
		}
		int num3;
		if (6u != 0)
		{
			num3 = 6;
		}
		if (p_3)
		{
			if (3u != 0)
			{
				num3 = 4;
			}
		}
		if (3u != 0)
		{
			mth_335(p_1, p_0);
		}
		if (fld_841 == null || fld_842 == null)
		{
			return;
		}
		int num4;
		if (uint.MaxValue != 0)
		{
			num4 = 0;
		}
		int num5;
		if (4u != 0)
		{
			num5 = 1;
		}
		int num6;
		if (true)
		{
			num6 = 0;
		}
		int num7 = num2 - (num3 + 1);
		if (8u != 0)
		{
			num6 = num7;
		}
		if (uint.MaxValue != 0)
		{
			int num8 = 0;
		}
		if (6u != 0)
		{
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		while (num4 < fld_841.Length)
		{
			if (!p_3 && num5 > 4)
			{
				num11 = (fld_833[num5 + 3, 1] - 1) / 32;
			}
			int num8 = num2 - (num3 + 3) - (num5 - 1) * 2 - num11;
			num10 = ((!p_3 && (fld_840[num6, num8 + 1] == 2 || fld_840[num6, num8 + 1] == 3)) ? 1 : 0);
			if (num6 < 0 || num8 < 0)
			{
				break;
			}
			int num9 = num2 + num3 + 1 + num5 * 2 + num11;
			int num12 = num8;
			for (int i = num6; i <= num9; i++)
			{
				if (p_3 || (fld_840[i, num8] != 2 && fld_840[i, num8] != 3))
				{
					fld_840[i, num8] = mth_333(fld_841[num4]);
					fld_840[i, num8 + 1 + num10] = mth_333(fld_842[num4]);
					num4++;
				}
			}
			for (int j = num12 + 2 + num10; j <= num9; j++)
			{
				if (p_3 || (fld_840[num9, j] != 2 && fld_840[num9, j] != 3))
				{
					if (num4 >= fld_841.Length)
					{
						break;
					}
					fld_840[num9 - 1 - num10, j] = mth_333(fld_842[num4]);
					fld_840[num9, j] = mth_333(fld_841[num4]);
					num4++;
				}
			}
			for (int num13 = num9 - 2 - num10; num13 >= num12; num13--)
			{
				if (p_3 || (fld_840[num13, num9] != 2 && fld_840[num13, num9] != 3))
				{
					if (num4 >= fld_841.Length)
					{
						break;
					}
					fld_840[num13, num9] = mth_333(fld_841[num4]);
					fld_840[num13, num9 - 1 - num10] = mth_333(fld_842[num4]);
					num4++;
				}
			}
			for (int num14 = num9 - 2 - num10; num14 >= num12; num14--)
			{
				if (p_3 || (fld_840[num12, num14] != 2 && fld_840[num12, num14] != 3))
				{
					if (num4 >= fld_841.Length)
					{
						break;
					}
					fld_840[num12, num14] = mth_333(fld_841[num4]);
					fld_840[num12 + 1 + num10, num14] = mth_333(fld_842[num4]);
					num4++;
				}
			}
			num5++;
			num6 -= 2;
			if (fld_840[num6, 0] == 2 || fld_840[num6, 0] == 3 || fld_840[num6 + 1, 0] == 2 || fld_840[num6 + 1, 0] == 3)
			{
				num6--;
			}
		}
	}

	private int mth_330(int p_0)
	{
		int result;
		if (2u != 0)
		{
			result = 67;
		}
		switch (p_0)
		{
		case 8:
			if (8u != 0)
			{
				result = 301;
			}
			break;
		case 10:
			if (7u != 0)
			{
				result = 1033;
			}
			break;
		case 12:
			result = 4201;
			break;
		}
		return result;
	}

	private bool mth_331()
	{
		_ = 2;
		if (3 == 0)
		{
		}
		if (fld_839 != 0)
		{
			_ = -1;
			if (2 == 0)
			{
			}
			if (fld_839 != 2)
			{
				_ = 3;
				if (false)
				{
				}
				if (fld_839 != 4)
				{
					return fld_839 == 6;
				}
			}
		}
		return true;
	}

	private int mth_332(int p_0, int p_1, int p_2)
	{
		int num;
		if (7u != 0)
		{
			num = p_0;
		}
		while (num < 36)
		{
			if (fld_833[num, 4] >= p_1 + p_2 * fld_833[num, 3])
			{
				return num;
			}
			int num2 = num + 1;
			if (6u != 0)
			{
				num = num2;
			}
		}
		throw new BarcodeException(15000);
	}

	private int mth_333(char p_0)
	{
		char c = p_0;
		_ = 6;
		if (2 == 0)
		{
		}
		if (c == '1')
		{
			return 1;
		}
		return 0;
	}

	private int[] mth_334(int p_0, string p_1)
	{
		int num = p_0 - 1;
		int num2;
		if (2u != 0)
		{
			num2 = num;
		}
		string text = new string('0', num2);
		string text2;
		if (3u != 0)
		{
			text2 = text;
		}
		string text3 = new string('1', num2);
		string text4;
		if (3u != 0)
		{
			text4 = text3;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (5u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		string empty = string.Empty;
		if (4u != 0)
		{
			string text5 = empty;
		}
		int num3 = 0;
		while (num3 < p_1.Length)
		{
			string text5;
			if (num3 + num2 < p_1.Length)
			{
				text5 = p_1.Substring(num3, num2);
				stringBuilder2.Append(text5);
				if (text5 == text2)
				{
					stringBuilder2.Append('1');
					num3 += num2;
				}
				else if (text5 == text4)
				{
					stringBuilder2.Append('0');
					num3 += num2;
				}
				else
				{
					stringBuilder2.Append(p_1[num3 + num2]);
					num3 += p_0;
				}
				continue;
			}
			text5 = p_1.Substring(num3);
			bool flag = true;
			for (int i = 0; i < text5.Length; i++)
			{
				if (text5[i] == '0')
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				stringBuilder2.Append(text5.PadRight(p_0 - 1, '1'));
				stringBuilder2.Append('0');
			}
			else
			{
				stringBuilder2.Append(text5.PadRight(p_0, '1'));
			}
			break;
		}
		string text6 = stringBuilder2.ToString();
		int num4 = text6.Length / p_0;
		int[] array = new int[num4];
		num4 = 0;
		for (int j = 0; j < text6.Length; j += p_0)
		{
			array[num4] = Convert.ToInt32(text6.Substring(j, p_0), 2);
			num4++;
		}
		return array;
	}

	private void mth_335(int p_0, int[] p_1)
	{
		if (2u != 0)
		{
			Array.Reverse(p_1);
		}
		int num = (p_1.Length - 1) * (p_0 / 2);
		int num2;
		if (2u != 0)
		{
			num2 = num;
		}
		char[] array = new char[num2];
		if (5u != 0)
		{
			fld_841 = array;
		}
		fld_842 = new char[num2];
		char[] p_2 = null;
		char[] p_3 = null;
		int num3 = 0;
		for (int i = 1; i < p_1.Length; i++)
		{
			mth_336(mth_342(p_1[i], p_0, p_2: true), out p_2, out p_3);
			if (p_2 != null && p_3 != null)
			{
				for (int j = 0; j < p_0 / 2; j++)
				{
					fld_841[num3] = p_2[j];
					fld_842[num3] = p_3[j];
					num3++;
				}
			}
		}
	}

	private void mth_336(string p_0, out char[] p_1, out char[] p_2)
	{
		p_1 = null;
		p_2 = null;
		if (p_0 != null && p_0.Length > 0)
		{
			int num = p_0.Length / 2;
			int num2;
			if (7u != 0)
			{
				num2 = num;
			}
			p_1 = new char[num2];
			p_2 = new char[num2];
			int num3 = num2 - 1;
			int num4;
			if (true)
			{
				num4 = num3;
			}
			int i;
			if (3u != 0)
			{
				i = 0;
			}
			for (; i < p_0.Length; i += 2)
			{
				p_1[num4] = p_0[i];
				p_2[num4] = p_0[i + 1];
				num4--;
			}
		}
	}

	private string mth_337(int[] p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (3u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num;
		if (3u != 0)
		{
			num = 1;
		}
		if (4u != 0)
		{
			int num2 = -1;
		}
		if (7u != 0)
		{
			int num3 = 0;
		}
		if (true)
		{
			int num4 = 0;
		}
		if (5u != 0)
		{
			List<int> list = null;
		}
		bool flag;
		if (3u != 0)
		{
			flag = false;
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		for (; i < p_0.Length; i++)
		{
			int num5 = p_0[i];
			int num3;
			if (2u != 0)
			{
				num3 = num5;
			}
			int num6 = mth_340(num3, num);
			int num4;
			if (7u != 0)
			{
				num4 = num6;
			}
			if (num4 >= 0)
			{
				stringBuilder2.Append(mth_342(num4, mth_338(num), p_2: true));
				continue;
			}
			int num2 = ((num3 != 1001 && num3 != 1002) ? mth_339(num3) : 4);
			if (num2 == -1)
			{
				switch (num)
				{
				case 4:
					stringBuilder2.Append(mth_342(31, 5, p_2: true));
					break;
				case 5:
					stringBuilder2.Append(mth_342(14, 4, p_2: true));
					break;
				}
				List<int> list = new List<int>();
				list.Add(p_0[i]);
				if (i + 1 < p_0.Length)
				{
					for (int j = i + 1; j < p_0.Length; j++)
					{
						num3 = p_0[j];
						if (num3 == 1001 || num3 == 1002)
						{
							break;
						}
						num2 = mth_339(num3);
						if (num2 != -1)
						{
							break;
						}
						list.Add(p_0[j]);
						i++;
					}
				}
				stringBuilder2.Append(mth_341(list.ToArray()));
				if (num == 4 || num == 5)
				{
					num = 1;
				}
				continue;
			}
			num4 = mth_340(num3, num2);
			mth_338(num);
			switch (num)
			{
			case 1:
				switch (num2)
				{
				case 2:
					stringBuilder2.Append(mth_342(28, 5, p_2: true));
					num = num2;
					break;
				case 3:
					stringBuilder2.Append(mth_342(29, 5, p_2: true));
					num = num2;
					break;
				case 4:
					stringBuilder2.Append(mth_342(0, 5, p_2: true));
					flag = true;
					break;
				case 5:
					stringBuilder2.Append(mth_342(30, 5, p_2: true));
					num = num2;
					break;
				}
				break;
			case 2:
				switch (num2)
				{
				case 1:
					stringBuilder2.Append(mth_342(28, 5, p_2: true));
					flag = true;
					break;
				case 3:
					stringBuilder2.Append(mth_342(29, 5, p_2: true));
					num = num2;
					break;
				case 4:
					stringBuilder2.Append(mth_342(0, 5, p_2: true));
					flag = true;
					break;
				case 5:
					stringBuilder2.Append(mth_342(30, 5, p_2: true));
					num = num2;
					break;
				}
				break;
			case 3:
				switch (num2)
				{
				case 1:
					stringBuilder2.Append(mth_342(29, 5, p_2: true));
					num = num2;
					break;
				case 2:
					stringBuilder2.Append(mth_342(28, 5, p_2: true));
					num = num2;
					break;
				case 4:
					stringBuilder2.Append(mth_342(30, 5, p_2: true));
					num = num2;
					break;
				case 5:
					stringBuilder2.Append(mth_342(29, 5, p_2: true));
					stringBuilder2.Append(mth_342(30, 5, p_2: true));
					num = num2;
					break;
				}
				break;
			case 4:
				switch (num2)
				{
				case 1:
					stringBuilder2.Append(mth_342(31, 5, p_2: true));
					num = num2;
					break;
				case 2:
					stringBuilder2.Append(mth_342(31, 5, p_2: true));
					stringBuilder2.Append(mth_342(28, 5, p_2: true));
					num = num2;
					break;
				case 3:
					stringBuilder2.Append(mth_342(31, 5, p_2: true));
					stringBuilder2.Append(mth_342(29, 5, p_2: true));
					num = num2;
					break;
				case 5:
					stringBuilder2.Append(mth_342(31, 5, p_2: true));
					stringBuilder2.Append(mth_342(30, 5, p_2: true));
					num = num2;
					break;
				}
				break;
			case 5:
				switch (num2)
				{
				case 1:
					stringBuilder2.Append(mth_342(14, 4, p_2: true));
					num = num2;
					break;
				case 2:
					stringBuilder2.Append(mth_342(14, 4, p_2: true));
					stringBuilder2.Append(mth_342(28, 5, p_2: true));
					num = num2;
					break;
				case 3:
					stringBuilder2.Append(mth_342(14, 4, p_2: true));
					stringBuilder2.Append(mth_342(29, 5, p_2: true));
					num = num2;
					break;
				case 4:
					stringBuilder2.Append(mth_342(0, 4, p_2: true));
					flag = true;
					break;
				}
				break;
			}
			if (flag)
			{
				if (num3 == 1001 && num2 == 4)
				{
					stringBuilder2.Append("00000000");
				}
				else if (num3 == 1002 && num2 == 4)
				{
					stringBuilder2.Append("00000");
					stringBuilder2.Append(mth_342(mth_344(fld_843[i]), 3, p_2: true));
					string text = fld_843[i].ToString();
					for (int k = 0; k < text.Length; k++)
					{
						stringBuilder2.Append(mth_342(text[k] - 48 + 2, 4, p_2: true));
					}
				}
				else
				{
					stringBuilder2.Append(mth_342(num4, mth_338(num2), p_2: true));
				}
				flag = false;
			}
			else
			{
				stringBuilder2.Append(mth_342(num4, mth_338(num), p_2: true));
			}
		}
		return stringBuilder2.ToString();
	}

	private int mth_338(int p_0)
	{
		_ = 3;
		if (5 == 0)
		{
		}
		if (p_0 == 5)
		{
			return 4;
		}
		return 5;
	}

	private int mth_339(int p_0)
	{
		int num;
		if (4u != 0)
		{
			num = 0;
		}
		while (num <= 31)
		{
			if (fld_834[num, 1] == p_0)
			{
				return 1;
			}
			if (fld_834[num, 2] == p_0)
			{
				return 2;
			}
			if (fld_834[num, 3] == p_0)
			{
				return 3;
			}
			if (fld_834[num, 4] == p_0)
			{
				return 4;
			}
			if (fld_834[num, 5] == p_0)
			{
				return 5;
			}
			int num2 = num + 1;
			if (7u != 0)
			{
				num = num2;
			}
		}
		return -1;
	}

	private int mth_340(int p_0, int p_1)
	{
		int num;
		if (true)
		{
			num = 0;
		}
		while (num <= 31)
		{
			if (fld_834[num, p_1] == p_0)
			{
				return fld_834[num, 0];
			}
			int num2 = num + 1;
			if (5u != 0)
			{
				num = num2;
			}
		}
		return -1;
	}

	private string mth_341(int[] p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (4u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		stringBuilder2.Append(mth_342(31, 5, p_2: true));
		int num = p_0.Length;
		int num2;
		if (2u != 0)
		{
			num2 = num;
		}
		if (num2 <= 31)
		{
			stringBuilder2.Append(mth_342(num2, 5, p_2: true));
		}
		else
		{
			stringBuilder2.Append(mth_342(0, 5, p_2: true));
			stringBuilder2.Append(mth_342(num2 - 31, 11, p_2: true));
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		for (; i < num2; i++)
		{
			stringBuilder2.Append(mth_342(p_0[i], 8, p_2: true));
		}
		return stringBuilder2.ToString();
	}

	private string mth_342(int p_0, int p_1, bool p_2)
	{
		bool flag = p_2;
		_ = 6;
		if (false)
		{
		}
		if (flag)
		{
			_ = 3;
			if (7 == 0)
			{
			}
			string text = Convert.ToString(p_0, 2);
			_ = 7;
			if (4 == 0)
			{
			}
			return text.PadLeft(p_1, '0');
		}
		return Convert.ToString(p_0, 2);
	}

	private string mth_343(int p_0, int p_1, bool p_2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (5u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		if (3u != 0)
		{
			int[] array = null;
		}
		T207 t = new T207();
		T207 t2;
		if (uint.MaxValue != 0)
		{
			t2 = t;
		}
		t2.mth_1416(19);
		if (p_2)
		{
			if (fld_837 > -1 && fld_837 < 256)
			{
				string text = mth_342(fld_837, 8, p_2: true);
				string text2;
				if (8u != 0)
				{
					text2 = text;
				}
				int[] array2 = new int[8];
				int[] array;
				if (4u != 0)
				{
					array = array2;
				}
				array[0] = Convert.ToInt32(text2.Substring(0, 4), 2);
				array[1] = Convert.ToInt32(text2.Substring(4, 4), 2);
				t2.mth_1417(5, 1);
				t2.mth_1418(ref array, 2);
				int num;
				if (8u != 0)
				{
					num = 0;
				}
				while (num < 7)
				{
					stringBuilder2.Append(mth_342(array[num] ^ 0xA, 4, p_2: true));
					int num2 = num + 1;
					if (6u != 0)
					{
						num = num2;
					}
				}
			}
			else
			{
				string text3 = mth_342(p_0 - 1, 2, p_2: true) + mth_342(p_1 - 1, 6, p_2: true);
				int[] array = new int[8]
				{
					Convert.ToInt32(text3.Substring(0, 4), 2),
					Convert.ToInt32(text3.Substring(4, 4), 2),
					0,
					0,
					0,
					0,
					0,
					0
				};
				t2.mth_1417(5, 1);
				t2.mth_1418(ref array, 2);
				for (int i = 0; i < 7; i++)
				{
					stringBuilder2.Append(mth_342(array[i], 4, p_2: true));
				}
			}
		}
		else
		{
			string text4 = mth_342(p_0 - 1, 5, p_2: true) + mth_342(p_1 - 1, 11, p_2: true);
			int[] array = new int[11]
			{
				Convert.ToInt32(text4.Substring(0, 4), 2),
				Convert.ToInt32(text4.Substring(4, 4), 2),
				Convert.ToInt32(text4.Substring(8, 4), 2),
				Convert.ToInt32(text4.Substring(12, 4), 2),
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
			t2.mth_1417(6, 1);
			t2.mth_1418(ref array, 4);
			for (int j = 0; j < 10; j++)
			{
				stringBuilder2.Append(mth_342(array[j], 4, p_2: true));
			}
		}
		return stringBuilder2.ToString();
	}

	private int mth_344(int p_0)
	{
		_ = 0;
		if (5 == 0)
		{
		}
		if (p_0 <= 9)
		{
			return 1;
		}
		_ = 1;
		if (7 == 0)
		{
		}
		if (p_0 <= 99)
		{
			return 2;
		}
		_ = 2;
		if (7 == 0)
		{
		}
		if (p_0 <= 999)
		{
			return 3;
		}
		if (p_0 <= 9999)
		{
			return 4;
		}
		if (p_0 <= 99999)
		{
			return 5;
		}
		return 6;
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (4u != 0)
		{
			base.mth_1226();
		}
		mth_346();
	}

	protected virtual void mth_346()
	{
		double num;
		if (2u != 0)
		{
			num = 0.0;
		}
		double num2 = default;
		if (0 == 0)
		{
			num2 = 0.0;
		}
		if (true)
		{
			mth_323();
		}
		if (fld_840 == null)
		{
			return;
		}
		if (4u != 0)
		{
			int num3 = 0;
		}
		int length = fld_840.GetLength(0);
		int num4 = default;
		if (0 == 0)
		{
			num4 = length;
		}
		int length2 = fld_840.GetLength(1);
		int num5;
		if (2u != 0)
		{
			num5 = length2;
		}
		if (mth_1221() == 0.0)
		{
			int i;
			if (7u != 0)
			{
				i = 0;
			}
			for (; i < num4; i++)
			{
				int j;
				if (3u != 0)
				{
					j = 0;
				}
				for (; j < num5; j++)
				{
					int num6 = fld_840[j, i];
					int num3;
					if (uint.MaxValue != 0)
					{
						num3 = num6;
					}
					if (num3 == 1 || num3 == 3)
					{
						double p_ = num + fld_832 * (double)j;
						double p_2 = num2 + fld_832 * (double)i;
						double p_3 = fld_832;
						if (uint.MaxValue != 0)
						{
							mth_1232(p_, p_2, p_3);
						}
					}
					fld_831 = num + fld_832 * (double)j;
				}
				fld_830 += fld_832;
			}
			return;
		}
		num2 += mth_1221();
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		for (int k = 0; k < num4; k++)
		{
			for (int l = 0; l < num5; l++)
			{
				int num3 = fld_840[l, k];
				if (num3 == 1 || num3 == 3)
				{
					num7 = ((k > 0) ? fld_840[l, k - 1] : 0);
					num8 = ((l < num5 - 1) ? fld_840[l + 1, k] : 0);
					num9 = ((k > 0 && l < num5 - 1) ? fld_840[l + 1, k - 1] : 0);
					if (num7 == 0 && num8 == 0)
					{
						fld_1299.mth_485().Add(new T152(num + fld_832 * (double)l, num2 + fld_832 * (double)k - mth_1221(), fld_832 + mth_1221(), fld_832 + mth_1221()));
					}
					else if (num7 == 0 && num8 != 0)
					{
						fld_1299.mth_485().Add(new T152(num + fld_832 * (double)l, num2 + fld_832 * (double)k - mth_1221(), fld_832, fld_832 + mth_1221()));
					}
					else if (num7 != 0 && num8 == 0)
					{
						fld_1299.mth_485().Add(new T152(num + fld_832 * (double)l, num2 + fld_832 * (double)k, fld_832 + mth_1221(), fld_832));
					}
					else if (num9 == 0)
					{
						fld_1299.mth_485().Add(new T152(num + fld_832 * (double)l, num2 + fld_832 * (double)k, fld_832 + mth_1221(), fld_832));
						fld_1299.mth_485().Add(new T152(num + fld_832 * (double)l + fld_832 + mth_1221(), num2 + fld_832 * (double)k - mth_1221(), Math.Abs(mth_1221()), fld_832 + mth_1221()));
					}
					else
					{
						fld_1299.mth_485().Add(new T152(num + fld_832 * (double)l, num2 + fld_832 * (double)k, fld_832, fld_832));
					}
				}
				fld_831 = num + fld_832 * (double)l;
			}
			fld_830 += fld_832;
		}
	}
}
