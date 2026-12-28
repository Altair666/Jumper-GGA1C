using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T105 : T172
{
	private static readonly short[,] fld_860;

	private int fld_861;

	private Dictionary<int, long> fld_862;

	private int fld_863;

	private DataMatrixEncoding fld_864;

	private bool fld_865;

	private int fld_866;

	private int fld_867;

	private string fld_868;

	private List<int> fld_869;

	internal int[] fld_870;

	private Dictionary<int, bool> fld_871;

	private int fld_872;

	private int fld_873;

	private int fld_874;

	private int fld_875;

	private int[] fld_876;

	private int[,] fld_877;

	private int[] fld_878;

	private int fld_879;

	private double fld_880;

	private double fld_881;

	private double fld_882;

	private static string fld_883;

	private Encoding fld_884;

	private string fld_885;

	public bool fld_886;

	public T105()
	{
		if (2u != 0)
		{
			fld_861 = 1;
		}
		Dictionary<int, long> dictionary = new Dictionary<int, long>();
		if (0 == 0)
		{
			fld_862 = dictionary;
		}
		if (true)
		{
			fld_863 = -1;
		}
		fld_866 = -1;
		fld_867 = -1;
		fld_868 = "001001";
		fld_869 = new List<int>();
		fld_871 = new Dictionary<int, bool>();
		fld_884 = Encoding.GetEncoding("ISO-8859-1");
		fld_885 = "ISO-8859-1";
		fld_882 = 1.0 / 48.0;
		fld_881 = 0.0;
	}

	static T105()
	{
		short[,] array = new short[42, 13];
		if (6u != 0)
		{
			__RvaInit.Load(array, "0A000A00080008000100080008000300050003000500010000000C000C000A000A0001000A000A0005000700050007000100000008001200060010000100060010000500070005000700010000000E000E000C000C0001000C000C0008000A0008000A00010000000800200006000E00020006001C000A000B000A000B0001000000100010000E000E0001000E000E000C000C000C000C00010000000C001A000A00180001000A00180010000E0010000E0001000000120012001000100001001000100012000E0012000E000100000014001400120012000100120012001600120016001200010000000C0024000A00100002000A00200016001200160012000100000016001600140014000100140014001E0014001E00140001000000100024000E00100002000E00200020001800200018000100000018001800160016000100160016002400180024001800010000001A001A00180018000100180018002C001C002C001C0001000000100030000E00160002000E002C0031001C0031001C0001000000200020000E000E0004001C001C003E0024003E00240001000000240024001000100004002000200056002A0056002A000100000028002800120012000400240024007200300072003000010000002C002C0014001400040028002800900038009000380001000000300030001600160004002C002C00AE004400AE004400010000003400340018001800040030003000CC00540066002A0002000000400040000E000E00100038003800180170008C003800020000004800480010001000100040004000700190005C002400040000005000500012001200100048004800C801C000720030000400000058005800140014001000500050004002E00090003800040000006000600016001600100058005800B8021001AE004400040000006800680018001800100060006000300350018800380006000000780078001200120024006C006C001A049801AF0044000600000084008400140014002400780078001805F001A3003E0008000000900090001600160024008400840016066C029C003E000A0000000800300006001600020006002C0012000F0012000F00010001000800400006000E000400060038001800120018001200010001000C0040000A000E0004000A0038002B001B002B001B00010001001800200016000E00020016001C0031001C0031001C00010001001A00200018000E00020018001C003400200034002000010001001800240016001000020016002000370021003700210001000100100040000E000E0004000E0038003E0024003E002400010001001A002800180012000200180024004600260046002600010001001800300016001600020016002C005000290050002900010001001A00300018001600020018002C005A002A005A002A00010001001800400016000E000400160038006C002E006C002E00010001001A00400018000E00040018003800760032007600320001000100");
		}
		if (3u != 0)
		{
			fld_860 = array;
		}
		if (5u != 0)
		{
			fld_883 = "^[\\x00-\\xff]*$";
		}
	}

	public double mth_361()
	{
		_ = -1;
		if (8 == 0)
		{
		}
		return fld_882;
	}

	public void mth_362(double p_0)
	{
		if (4u != 0)
		{
			fld_882 = p_0;
		}
	}

	public DataMatrixFormat mth_363()
	{
		_ = 4;
		if (8 == 0)
		{
		}
		if (fld_863 == -1)
		{
			return DataMatrixFormat.fld_1708;
		}
		_ = -1;
		if (7 == 0)
		{
		}
		if (fld_863 == -2)
		{
			return DataMatrixFormat.fld_1709;
		}
		_ = 0;
		if (2 == 0)
		{
		}
		return (DataMatrixFormat)(fld_863 + 2);
	}

	public void mth_364(DataMatrixFormat p_0)
	{
		switch (p_0)
		{
		case DataMatrixFormat.fld_1708:
			if (7u != 0)
			{
				fld_863 = -1;
			}
			return;
		case DataMatrixFormat.fld_1709:
			if (3u != 0)
			{
				fld_863 = -2;
			}
			return;
		}
		DataMatrixFormat num = p_0 - 2;
		if (true)
		{
			fld_863 = (int)num;
		}
	}

	public DataMatrixEncoding mth_365()
	{
		_ = 3;
		if (-1 == 0)
		{
		}
		return fld_864;
	}

	public void mth_366(DataMatrixEncoding p_0)
	{
		if (5u != 0)
		{
			fld_864 = p_0;
		}
	}

	public bool mth_367()
	{
		_ = 3;
		if (5 == 0)
		{
		}
		return fld_865;
	}

	public void mth_368(bool p_0)
	{
		bool flag = p_0;
		if (true)
		{
			fld_865 = flag;
		}
	}

	public int mth_369()
	{
		_ = 2;
		if (1 == 0)
		{
		}
		return fld_866;
	}

	public void mth_370(int p_0)
	{
		if (3u != 0)
		{
			fld_866 = p_0;
		}
	}

	public int mth_371()
	{
		_ = 0;
		if (6 == 0)
		{
		}
		return fld_867;
	}

	public void mth_372(int p_0)
	{
		if (4u != 0)
		{
			fld_867 = p_0;
		}
	}

	public string mth_373()
	{
		_ = 4;
		if (2 == 0)
		{
		}
		return fld_868;
	}

	public void mth_374(string p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_868 = p_0;
		}
	}

	public string mth_375()
	{
		_ = 0;
		if (-1 == 0)
		{
		}
		return fld_885;
	}

	public void mth_376(string p_0)
	{
		if (5u != 0)
		{
			fld_885 = p_0;
		}
		try
		{
			Encoding encoding = Encoding.GetEncoding(p_0);
			if (4u != 0)
			{
				fld_884 = encoding;
			}
		}
		catch
		{
			try
			{
				Encoding encoding2 = Encoding.GetEncoding(int.Parse(p_0));
				if (5u != 0)
				{
					fld_884 = encoding2;
				}
			}
			catch
			{
				fld_884 = Encoding.GetEncoding("ISO-8859-1");
			}
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_883))
		{
			throw new BarcodeException(11000);
		}
		if (true)
		{
			base.mth_1226();
		}
		mth_378();
	}

	protected virtual void mth_378()
	{
		if (5u != 0)
		{
			mth_380();
		}
		double num;
		if (uint.MaxValue != 0)
		{
			num = 0.0;
		}
		double num2 = fld_880;
		double num3 = default;
		if (0 == 0)
		{
			num3 = num2;
		}
		if (mth_1221() == 0.0)
		{
			int num4;
			if (7u != 0)
			{
				num4 = 0;
			}
			while (num4 < fld_875)
			{
				int num5;
				if (true)
				{
					num5 = 0;
				}
				while (num5 < fld_874)
				{
					if (fld_877[num4, num5] != 0)
					{
						double p_ = num + fld_882 * (double)num5;
						double p_2 = num3 + fld_882 * (double)num4;
						double p_3 = fld_882;
						if (4u != 0)
						{
							mth_1232(p_, p_2, p_3);
						}
						double num6 = num + fld_882 * (double)num5;
						if (4u != 0)
						{
							fld_881 = num6;
						}
					}
					int num7 = num5 + 1;
					if (7u != 0)
					{
						num5 = num7;
					}
				}
				double num8 = fld_880 + fld_882;
				if (6u != 0)
				{
					fld_880 = num8;
				}
				int num9 = num4 + 1;
				if (7u != 0)
				{
					num4 = num9;
				}
			}
			return;
		}
		num3 += mth_1221();
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		for (int num4 = 0; num4 < fld_875; num4++)
		{
			for (int num5 = 0; num5 < fld_874; num5++)
			{
				if (fld_877[num4, num5] != 0)
				{
					num10 = ((num4 > 0) ? fld_877[num4 - 1, num5] : 0);
					num11 = ((num5 < fld_874 - 1) ? fld_877[num4, num5 + 1] : 0);
					num12 = ((num4 > 0 && num5 < fld_874 - 1) ? fld_877[num4 - 1, num5 + 1] : 0);
					if (num10 == 0 && num11 == 0)
					{
						fld_1299.mth_485().Add(new T152(num + fld_882 * (double)num5, num3 + fld_882 * (double)num4 - mth_1221(), fld_882 + mth_1221(), fld_882 + mth_1221()));
					}
					else if (num10 == 0 && num11 != 0)
					{
						fld_1299.mth_485().Add(new T152(num + fld_882 * (double)num5, num3 + fld_882 * (double)num4 - mth_1221(), fld_882, fld_882 + mth_1221()));
					}
					else if (num10 != 0 && num11 == 0)
					{
						fld_1299.mth_485().Add(new T152(num + fld_882 * (double)num5, num3 + fld_882 * (double)num4, fld_882 + mth_1221(), fld_882));
					}
					else if (num12 == 0)
					{
						fld_1299.mth_485().Add(new T152(num + fld_882 * (double)num5, num3 + fld_882 * (double)num4, fld_882 + mth_1221(), fld_882));
						fld_1299.mth_485().Add(new T152(num + fld_882 * (double)num5 + fld_882 + mth_1221(), num3 + fld_882 * (double)num4 - mth_1221(), Math.Abs(mth_1221()), fld_882 + mth_1221()));
					}
					else
					{
						fld_1299.mth_485().Add(new T152(num + fld_882 * (double)num5, num3 + fld_882 * (double)num4, fld_882, fld_882));
					}
					fld_881 = num + fld_882 * (double)num5;
				}
			}
			fld_880 += fld_882;
		}
	}

	private void mth_379(string p_0)
	{
		if (string.IsNullOrEmpty(p_0))
		{
			throw new BarcodeException(10000);
		}
		List<int> list = new List<int>();
		List<int> list2;
		if (uint.MaxValue != 0)
		{
			list2 = list;
		}
		int length = p_0.Length;
		int num;
		if (5u != 0)
		{
			num = length;
		}
		int i;
		if (5u != 0)
		{
			i = 0;
		}
		int num5 = default;
		for (; i < num; i++)
		{
			if (fld_865 && p_0[i] == '~')
			{
				if (i + 1 < num)
				{
					if (p_0[i + 1] == '1')
					{
						list2.Add(1001);
						int num2 = i + 1;
						if (uint.MaxValue != 0)
						{
							i = num2;
						}
					}
					else if (p_0[i + 1] == 'd')
					{
						if (i + 4 >= num || !mth_386(p_0[i + 2]) || !mth_386(p_0[i + 3]) || !mth_386(p_0[i + 4]))
						{
							throw new BarcodeException(14002, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14002]);
						}
						try
						{
							list2.Add(byte.Parse(p_0.Substring(i + 2, 3)));
							int num3 = i + 4;
							if (7u != 0)
							{
								i = num3;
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
							int num4 = Convert.ToInt32(p_0.Substring(i + 2, 2), 16);
							if (0 == 0)
							{
								num5 = num4;
							}
							if (num5 > 255)
							{
								throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
							}
							list2.Add(num5);
							int num6 = i + 3;
							if (6u != 0)
							{
								i = num6;
							}
						}
						catch
						{
							throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
						}
					}
					else if (p_0[i + 1] == '3')
					{
						if (list2.Count != 0 || fld_867 > 1)
						{
							throw new BarcodeException(14004, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14004]);
						}
						list2.Add(234);
						int num7 = i + 1;
						if (3u != 0)
						{
							i = num7;
						}
					}
					else if (p_0[i + 1] == '5' || p_0[i + 1] == '6')
					{
						if (list2.Count != 0 || fld_867 > 1)
						{
							throw new BarcodeException(14005, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14005]);
						}
						list2.Add((p_0[i + 1] == '5') ? 236 : 237);
						int num8 = i + 1;
						if (true)
						{
							i = num8;
						}
					}
					else if (p_0[i + 1] == '~')
					{
						list2.Add((byte)p_0[i + 1]);
						int num9 = i + 1;
						if (2u != 0)
						{
							i = num9;
						}
					}
					else if (p_0[i + 1] == '7')
					{
						if (i + 7 >= num || !mth_386(p_0[i + 2]) || !mth_386(p_0[i + 3]) || !mth_386(p_0[i + 4]) || !mth_386(p_0[i + 5]) || !mth_386(p_0[i + 6]) || !mth_386(p_0[i + 7]))
						{
							throw new BarcodeException(14001, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14001]);
						}
						try
						{
							long value = long.Parse(p_0.Substring(i + 2, 6));
							list2.Add(1002);
							fld_862.Add(list2.Count - 1, value);
							i += 7;
						}
						catch
						{
							throw new BarcodeException(14001, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14001]);
						}
					}
					else
					{
						list2.AddRange(T110.mth_454(fld_884.GetBytes(p_0.Substring(i, 1))));
					}
				}
				else
				{
					list2.AddRange(T110.mth_454(fld_884.GetBytes(p_0.Substring(i, 1))));
				}
			}
			else
			{
				list2.AddRange(T110.mth_454(fld_884.GetBytes(p_0.Substring(i, 1))));
			}
		}
		fld_878 = list2.ToArray();
	}

	private void mth_380()
	{
		if (mth_363() == DataMatrixFormat.fld_1709)
		{
			if (6u != 0)
			{
				fld_886 = true;
			}
		}
		string p_ = mth_1189();
		if (2u != 0)
		{
			mth_379(p_);
		}
		if (fld_878 == null)
		{
			throw new BarcodeException(10000);
		}
		if (fld_867 > 1)
		{
			string text = mth_389(fld_866 - 1, 4, p_2: true);
			string text2;
			if (2u != 0)
			{
				text2 = text;
			}
			string text3 = mth_389(17 - fld_867, 4, p_2: true);
			string text4;
			if (4u != 0)
			{
				text4 = text3;
			}
			fld_869.Add(Convert.ToInt32(text2 + text4, 2));
			string text5 = fld_868.PadLeft(6, '0');
			int num = int.Parse(text5.Substring(0, 3));
			int num2;
			if (true)
			{
				num2 = num;
			}
			int num3 = int.Parse(text5.Substring(3, 3));
			int num4;
			if (3u != 0)
			{
				num4 = num3;
			}
			if (num2 < 1 || num2 > 254 || num4 < 1 || num4 > 254)
			{
				throw new BarcodeException(20000);
			}
			fld_869.Add(num2);
			fld_869.Add(num4);
		}
		if (fld_878[0] == 236 || fld_878[0] == 237 || fld_878[0] == 234)
		{
			if (fld_878[0] == 236)
			{
				fld_869.Add(236);
			}
			else if (fld_878[0] == 237)
			{
				fld_869.Add(237);
			}
			else
			{
				fld_869.Add(234);
			}
			int num5 = fld_879 + 1;
			if (true)
			{
				fld_879 = num5;
			}
		}
		if (fld_878[0] == 1001 || (fld_878.Length > 1 && fld_878[1] == 1001))
		{
			fld_869.Add(232);
			int num6 = fld_879 + 1;
			if (4u != 0)
			{
				fld_879 = num6;
			}
		}
		if (true)
		{
			mth_382();
		}
		if (fld_869.Count == 0)
		{
			throw new BarcodeException(15000);
		}
		if (fld_863 == -1 || fld_863 == -2)
		{
			int num7 = mth_381(fld_869.Count);
			if (true)
			{
				fld_863 = num7;
			}
		}
		else if (fld_869.Count > fld_860[fld_863, 7])
		{
			fld_863 = -1;
		}
		if (fld_863 == -1)
		{
			throw new BarcodeException(15000);
		}
		mth_1225().Add("DataMatrixFormat", (DataMatrixFormat)(fld_863 + 2));
		int num8 = fld_860[fld_863, 7];
		if (num8 > fld_869.Count)
		{
			fld_869.Add(129);
			if (num8 > fld_869.Count)
			{
				for (int i = fld_869.Count + 1; i <= num8; i++)
				{
					fld_869.Add(mth_383(129, i));
				}
			}
		}
		int num9 = fld_860[fld_863, 8];
		fld_870 = new int[num8 + num9];
		int p_2 = 301;
		if (num9 > 0)
		{
			T207 t = new T207();
			t.mth_1416(p_2);
			int num10 = fld_860[fld_863, 11];
			int num11 = fld_860[fld_863, 9];
			int num12 = fld_860[fld_863, 10];
			int[] array = new int[num9];
			for (int j = 0; j < num10; j++)
			{
				if (num10 == 10 && j >= 8)
				{
					num11 = 155;
				}
				int[] p_3 = new int[num11 + num12 + 1];
				int[] array2 = mth_399(j, num10);
				Array.Copy(array2, p_3, num11);
				t.mth_1417(num12, 1);
				t.mth_1418(ref p_3, num11);
				int num13 = array2.Length;
				int num14 = j;
				if (num10 == 10)
				{
					num14 = ((j > 7) ? (j - 8) : (j + 2));
				}
				for (int k = num14; k < num9; k += num10)
				{
					array[k] = p_3[num13];
					num13++;
				}
			}
			Array.Copy(fld_869.ToArray(), fld_870, fld_869.Count);
			Array.Copy(array, 0, fld_870, fld_869.Count, array.Length);
		}
		fld_873 = fld_860[fld_863, 5];
		fld_872 = fld_860[fld_863, 6];
		fld_876 = new int[fld_873 * fld_872];
		mth_397();
		mth_398();
		fld_875 = fld_860[fld_863, 0];
		fld_874 = fld_860[fld_863, 1];
		fld_877 = new int[fld_875, fld_874];
		int num15 = fld_860[fld_863, 2] + 2;
		int num16 = fld_860[fld_863, 3] + 2;
		int num17 = fld_860[fld_863, 4];
		int l;
		int m;
		for (l = 0; l < fld_875; l++)
		{
			for (m = 0; m < fld_874; m++)
			{
				if ((m % 2 == 0 && l % num16 == 0) || (m == fld_874 - 1 && l % 2 != 0) || m == 0)
				{
					fld_877[l, m] = 1;
				}
				if (num17 > 1)
				{
					if (m % 2 == 0 && m % num16 == 0)
					{
						fld_877[l, m] = 1;
					}
					if (l > 0 && l < fld_875 - 2 && l % num15 == 0)
					{
						fld_877[l - 1, m] = 1;
					}
					if (m > 0 && m % num16 == 0 && l % 2 != 0)
					{
						fld_877[l, m - 1] = 1;
					}
				}
				if (l == fld_875 - 1)
				{
					fld_877[l, m] = 1;
				}
			}
		}
		num15 -= 2;
		num16 -= 2;
		l = 1;
		m = 1;
		for (int n = 0; n < fld_873; n++)
		{
			for (int num18 = 0; num18 < fld_872; num18++)
			{
				int num19 = fld_876[n * fld_872 + num18];
				switch (num19)
				{
				case 0:
					fld_877[l, m] = 0;
					break;
				case 1:
					fld_877[l, m] = 1;
					break;
				default:
					if (fld_871.ContainsKey(num19))
					{
						if (fld_871[num19])
						{
							fld_877[l, m] = 1;
						}
						else
						{
							fld_877[l, m] = 0;
						}
					}
					break;
				}
				m = ((num18 <= 0 || (num18 + 1) % num16 != 0) ? (m + 1) : (m + 3));
			}
			m = 1;
			l = ((n <= 0 || (n + 1) % num15 != 0) ? (l + 1) : (l + 3));
		}
	}

	private int mth_381(int p_0)
	{
		int result;
		if (6u != 0)
		{
			result = -1;
		}
		int length = fld_860.GetLength(0);
		int num = default;
		if (0 == 0)
		{
			num = length;
		}
		int i = default;
		if (0 == 0)
		{
			i = 0;
		}
		if (fld_863 == -1)
		{
			num = 30;
		}
		else if (fld_863 == -2)
		{
			i = 30;
		}
		for (; i < num; i++)
		{
			if (fld_860[i, 7] >= p_0 && (fld_886 || fld_860[i, 0] == fld_860[i, 1]))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private void mth_382()
	{
		int num = fld_878.Length;
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = num;
		}
		int[] array = new int[8];
		int[] array2;
		if (3u != 0)
		{
			array2 = array;
		}
		int[] array3 = new int[8];
		int[] array4;
		if (5u != 0)
		{
			array4 = array3;
		}
		int[] array5 = new int[8];
		int[] array6;
		if (5u != 0)
		{
			array6 = array5;
		}
		int[] array7 = new int[8];
		int[] array8;
		if (5u != 0)
		{
			array8 = array7;
		}
		if (true)
		{
			int[] array9 = null;
		}
		bool flag;
		if (8u != 0)
		{
			flag = false;
		}
		List<bool> list = new List<bool>();
		List<bool> list2;
		if (8u != 0)
		{
			list2 = list;
		}
		int num3 = fld_879;
		int num4;
		if (6u != 0)
		{
			num4 = num3;
		}
		int num5;
		if (2u != 0)
		{
			num5 = 0;
		}
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		if (fld_862.Count > 0)
		{
			fld_864 = DataMatrixEncoding.fld_1701;
		}
		if (fld_864 == DataMatrixEncoding.fld_1702)
		{
			fld_861 = 2;
			fld_869.Add(230);
			list2.Add(item: false);
		}
		else if (fld_864 == DataMatrixEncoding.fld_1703)
		{
			fld_861 = 3;
			fld_869.Add(239);
			list2.Add(item: false);
		}
		else if (fld_864 == DataMatrixEncoding.fld_1704)
		{
			fld_861 = 4;
			fld_869.Add(231);
			list2.Add(item: false);
		}
		else if (fld_864 == DataMatrixEncoding.fld_1705)
		{
			fld_861 = 5;
			fld_869.Add(238);
			list2.Add(item: false);
		}
		else if (fld_864 == DataMatrixEncoding.fld_1706)
		{
			fld_861 = 6;
			fld_869.Add(240);
			list2.Add(item: false);
		}
		else
		{
			fld_861 = 1;
		}
		int num9 = ((fld_864 == DataMatrixEncoding.fld_1700) ? 1 : (-1));
		bool flag2 = false;
		while (num4 < num2)
		{
			if (fld_861 == 1)
			{
				if (fld_878[num4] == 1002)
				{
					int[] array9 = mth_390(fld_862[num4]);
					fld_869.AddRange(array9);
					num4++;
					for (int i = 0; i < array9.Length; i++)
					{
						list2.Add(item: false);
					}
				}
				else if (mth_387((byte)fld_878[num4]) && num4 + 1 < num2 && mth_387((byte)fld_878[num4 + 1]))
				{
					fld_869.Add(130 + ((fld_878[num4] - 48) * 10 + (fld_878[num4 + 1] - 48)));
					num4 += 2;
					list2.Add(item: false);
				}
				else
				{
					if (fld_864 == DataMatrixEncoding.fld_1700)
					{
						num9 = mth_402(num4);
					}
					if (num9 > -1)
					{
						switch (num9)
						{
						case 2:
							fld_869.Add(230);
							list2.Add(item: false);
							goto default;
						case 3:
							fld_869.Add(239);
							list2.Add(item: false);
							goto default;
						case 4:
							fld_869.Add(231);
							list2.Add(item: false);
							goto default;
						case 5:
							fld_869.Add(238);
							list2.Add(item: false);
							goto default;
						case 6:
							fld_869.Add(240);
							list2.Add(item: false);
							goto default;
						default:
							fld_861 = num9;
							goto IL_03b0;
						case 1:
							break;
						}
					}
					if (fld_878[num4] == 1001)
					{
						fld_869.Add(232);
						list2.Add(item: false);
					}
					else if (fld_878[num4] > 127)
					{
						fld_869.Add(235);
						fld_869.Add(fld_878[num4] - 128 + 1);
						list2.Add(item: false);
						list2.Add(item: false);
					}
					else
					{
						fld_869.Add(fld_878[num4] + 1);
						list2.Add(item: false);
					}
					num4++;
				}
			}
			goto IL_03b0;
			IL_03b0:
			if (fld_861 == 2)
			{
				if (num5 == 0 && fld_864 == DataMatrixEncoding.fld_1700 && !flag2)
				{
					num9 = mth_402(num4);
				}
				if (num9 > -1 && num9 != 2)
				{
					fld_869.Add(254);
					num9 = (fld_861 = 1);
					list2.Add(item: false);
				}
				else
				{
					int[] array10 = mth_400(fld_878[num4]);
					if (array10 == null)
					{
						array2[num5] = 1;
						num5++;
						array2[num5] = 30;
						num5++;
						array10 = mth_400(fld_878[num4] - 128);
						array2[num5] = array10[0];
						num5++;
					}
					else
					{
						array2[num5] = array10[0];
						num5++;
					}
					if (array10.Length > 1)
					{
						array2[num5] = array10[1];
						num5++;
					}
					if (num5 >= 3)
					{
						int num10 = 1600 * array2[0] + 40 * array2[1] + array2[2] + 1;
						fld_869.Add(num10 / 256);
						fld_869.Add(num10 % 256);
						list2.Add(item: false);
						list2.Add(item: false);
						array2[0] = array2[3];
						array2[1] = array2[4];
						array2[2] = array2[5];
						array2[3] = array2[6];
						array2[4] = array2[7];
						array2[5] = 0;
						array2[6] = 0;
						array2[7] = 0;
						num5 -= 3;
						flag2 = false;
					}
					if (num4 + 1 == num2 && num5 >= 3)
					{
						int num11 = 1600 * array2[0] + 40 * array2[1] + array2[2] + 1;
						fld_869.Add(num11 / 256);
						fld_869.Add(num11 % 256);
						list2.Add(item: false);
						list2.Add(item: false);
						array2[0] = array2[3];
						array2[1] = array2[4];
						array2[2] = array2[5];
						array2[3] = array2[6];
						array2[4] = array2[7];
						array2[5] = 0;
						array2[6] = 0;
						array2[7] = 0;
						num5 -= 3;
						flag2 = false;
					}
					num4++;
				}
			}
			if (fld_861 == 3)
			{
				if (num6 == 0 && fld_864 == DataMatrixEncoding.fld_1700 && !flag2)
				{
					num9 = mth_402(num4);
				}
				if (fld_878[num4] == 1002)
				{
					num9 = 1;
				}
				if (num9 > -1 && num9 != 3)
				{
					fld_869.Add(254);
					num9 = (fld_861 = 1);
					list2.Add(item: false);
				}
				else
				{
					int[] array11 = mth_401(fld_878[num4]);
					if (array11 == null)
					{
						array4[num6] = 1;
						num6++;
						array4[num6] = 30;
						num6++;
						array11 = mth_401(fld_878[num4] - 128);
						array4[num6] = array11[0];
						num6++;
					}
					else
					{
						array4[num6] = array11[0];
						num6++;
					}
					if (array11.Length > 1)
					{
						array4[num6] = array11[1];
						num6++;
					}
					if (num6 >= 3)
					{
						int num12 = 1600 * array4[0] + 40 * array4[1] + array4[2] + 1;
						fld_869.Add(num12 / 256);
						fld_869.Add(num12 % 256);
						list2.Add(item: false);
						list2.Add(item: false);
						array4[0] = array4[3];
						array4[1] = array4[4];
						array4[2] = array4[5];
						array4[3] = array4[6];
						array4[4] = array4[7];
						array4[5] = 0;
						array4[6] = 0;
						array4[7] = 0;
						num6 -= 3;
						flag2 = false;
					}
					if (num4 + 1 == num2 && num6 >= 3)
					{
						int num13 = 1600 * array4[0] + 40 * array4[1] + array4[2] + 1;
						fld_869.Add(num13 / 256);
						fld_869.Add(num13 % 256);
						list2.Add(item: false);
						list2.Add(item: false);
						array4[0] = array4[3];
						array4[1] = array4[4];
						array4[2] = array4[5];
						array4[3] = array4[6];
						array4[4] = array4[7];
						array4[5] = 0;
						array4[6] = 0;
						array4[7] = 0;
						num6 -= 3;
						flag2 = false;
					}
					num4++;
				}
			}
			if (fld_861 == 5)
			{
				int num14 = 0;
				if (num7 == 0 && fld_864 == DataMatrixEncoding.fld_1700 && !flag2)
				{
					num9 = mth_402(num4);
				}
				if (num9 > -1 && num9 != 5)
				{
					fld_869.Add(254);
					num9 = (fld_861 = 1);
					list2.Add(item: false);
				}
				else
				{
					if (fld_878[num4] == 13)
					{
						num14 = 0;
					}
					else if (fld_878[num4] == 42)
					{
						num14 = 1;
					}
					else if (fld_878[num4] == 62)
					{
						num14 = 2;
					}
					else if (fld_878[num4] == 32)
					{
						num14 = 3;
					}
					else if (fld_878[num4] >= 48 && fld_878[num4] <= 57)
					{
						num14 = fld_878[num4] - 48 + 4;
					}
					else if (fld_878[num4] >= 65 && fld_878[num4] <= 90)
					{
						num14 = fld_878[num4] - 65 + 14;
					}
					array6[num7] = num14;
					num7++;
					if (num7 >= 3)
					{
						int num15 = 1600 * array6[0] + 40 * array6[1] + array6[2] + 1;
						fld_869.Add(num15 / 256);
						fld_869.Add(num15 % 256);
						list2.Add(item: false);
						list2.Add(item: false);
						array6[0] = array6[3];
						array6[1] = array6[4];
						array6[2] = array6[5];
						array6[3] = array6[6];
						array6[4] = array6[7];
						array6[5] = 0;
						array6[6] = 0;
						array6[7] = 0;
						num7 -= 3;
						flag2 = false;
					}
					if (num4 + 1 == num2 && num7 >= 3)
					{
						int num16 = 1600 * array6[0] + 40 * array6[1] + array6[2] + 1;
						fld_869.Add(num16 / 256);
						fld_869.Add(num16 % 256);
						list2.Add(item: false);
						list2.Add(item: false);
						array6[0] = array6[3];
						array6[1] = array6[4];
						array6[2] = array6[5];
						array6[3] = array6[6];
						array6[4] = array6[7];
						array6[5] = 0;
						array6[6] = 0;
						array6[7] = 0;
						num7 -= 3;
						flag2 = false;
					}
					num4++;
				}
			}
			if (fld_861 == 6)
			{
				int num17 = 0;
				if (num8 == 3 && fld_864 == DataMatrixEncoding.fld_1700 && !flag2)
				{
					num9 = mth_402(num4);
				}
				if (num9 > -1 && num9 != 6)
				{
					array8[num8] = 31;
					num8++;
					num9 = (fld_861 = 1);
				}
				else
				{
					if (fld_878[num4] >= 64 && fld_878[num4] <= 94)
					{
						num17 = fld_878[num4] - 64;
					}
					else if (fld_878[num4] >= 32 && fld_878[num4] <= 63)
					{
						num17 = fld_878[num4];
					}
					array8[num8] = num17;
					num8++;
					num4++;
				}
				if (num8 >= 4)
				{
					fld_869.Add((byte)((array8[0] << 2) + ((array8[1] & 0x30) >> 4)));
					fld_869.Add((byte)(((array8[1] & 0xF) << 4) + ((array8[2] & 0x3C) >> 2)));
					fld_869.Add((byte)(((array8[2] & 3) << 6) + array8[3]));
					list2.Add(item: false);
					list2.Add(item: false);
					list2.Add(item: false);
					array8[0] = array8[4];
					array8[1] = array8[5];
					array8[2] = array8[6];
					array8[3] = array8[7];
					array8[4] = 0;
					array8[5] = 0;
					array8[6] = 0;
					array8[7] = 0;
					num8 -= 4;
					flag2 = false;
				}
				if (num4 + 1 == num2 && num8 >= 4)
				{
					fld_869.Add((byte)((array8[0] << 2) + ((array8[1] & 0x30) >> 4)));
					fld_869.Add((byte)(((array8[1] & 0xF) << 4) + ((array8[2] & 0x3C) >> 2)));
					fld_869.Add((byte)(((array8[2] & 3) << 6) + array8[3]));
					list2.Add(item: false);
					list2.Add(item: false);
					list2.Add(item: false);
					array8[0] = array8[4];
					array8[1] = array8[5];
					array8[2] = array8[6];
					array8[3] = array8[7];
					array8[4] = 0;
					array8[5] = 0;
					array8[6] = 0;
					array8[7] = 0;
					num8 -= 4;
					flag2 = false;
				}
			}
			if (fld_861 == 4)
			{
				if (fld_864 == DataMatrixEncoding.fld_1700 && !flag2)
				{
					num9 = mth_402(num4);
				}
				if ((num9 > -1 && num9 == 4) || fld_864 == DataMatrixEncoding.fld_1704)
				{
					flag = true;
					fld_869.Add(fld_878[num4]);
					num4++;
					list2.Add(item: true);
				}
				else
				{
					num9 = (fld_861 = 1);
					flag2 = false;
				}
			}
			if (list2.Count > 1558)
			{
				throw new BarcodeException(15000);
			}
		}
		if (flag)
		{
			int num18 = list2.Count;
			for (int j = 0; j < num18; j++)
			{
				if (list2[j] && (j == 0 || (j != 0 && !list2[j - 1])))
				{
					int k;
					for (k = 0; k + j < num18 && list2[k + j]; k++)
					{
					}
					if (k <= 249)
					{
						fld_869.Insert(j, k);
						list2.Insert(j, item: true);
						num18++;
					}
					else
					{
						fld_869.Insert(j, k / 250 + 249);
						fld_869.Insert(j + 1, k % 250);
						list2.Insert(j, item: true);
						list2.Insert(j + 1, item: true);
						num18 += 2;
					}
				}
			}
			for (int j = 0; j < num18; j++)
			{
				if (list2[j])
				{
					fld_869[j] = mth_384(fld_869[j], j + 1);
				}
			}
		}
		int num19 = -1;
		if (fld_861 == 2)
		{
			num19 = num5;
		}
		else if (fld_861 == 3)
		{
			num19 = num6;
		}
		else if (fld_861 == 5)
		{
			num19 = num7;
		}
		else if (fld_861 == 6)
		{
			num19 = num8;
		}
		if (fld_861 != 2 && fld_861 != 3 && fld_861 != 5 && fld_861 != 6)
		{
			return;
		}
		int num20 = 0;
		int num21 = fld_863;
		if (num21 == -1 || num21 == -2)
		{
			num21 = mth_381(fld_869.Count);
			if (num21 > -1 && num19 >= 1)
			{
				num21 = mth_381(fld_869.Count + num19);
			}
		}
		else if (fld_869.Count > fld_860[num21, 7])
		{
			num21 = mth_381(fld_869.Count);
			if (num21 > -1 && num19 >= 1)
			{
				num21 = mth_381(fld_869.Count + num19);
			}
		}
		if (num21 == -1)
		{
			throw new BarcodeException(15000);
		}
		num20 = fld_860[num21, 7];
		int num22 = num20 - fld_869.Count;
		if (fld_861 == 2 || fld_861 == 3)
		{
			if (num20 - fld_869.Count == 0 && num19 == 0)
			{
				return;
			}
			if (num20 - fld_869.Count >= 2 && num19 == 2)
			{
				int num23 = 1600 * array2[0] + 40 * array2[1] + 1;
				if (fld_861 == 3)
				{
					num23 = 1600 * array4[0] + 40 * array4[1] + 1;
				}
				fld_869.Add(num23 / 256);
				fld_869.Add(num23 % 256);
				if (num20 - fld_869.Count > 0)
				{
					fld_869.Add(254);
				}
			}
			else if (num20 - fld_869.Count >= 2 && num19 == 1)
			{
				fld_869.Add(254);
				fld_869.Add(fld_878[num2 - 1] + 1);
			}
			else if (num20 - fld_869.Count == 1 && num19 == 1)
			{
				fld_869.Add(fld_878[num2 - 1] + 1);
			}
			else
			{
				fld_869.Add(254);
			}
		}
		else if (fld_861 == 5)
		{
			if (num22 == num19)
			{
				if (num19 == 1)
				{
					fld_869.Add((byte)(fld_878[num2 - 1] + 1));
				}
				if (num19 == 2)
				{
					fld_869.Add((byte)(fld_878[num2 - 2] + 1));
					fld_869.Add((byte)(fld_878[num2 - 1] + 1));
				}
			}
			if (num22 > num19)
			{
				fld_869.Add(254);
				if (num19 == 1)
				{
					fld_869.Add((byte)(fld_878[num2 - 1] + 1));
				}
				if (num19 == 2)
				{
					fld_869.Add((byte)(fld_878[num2 - 2] + 1));
					fld_869.Add((byte)(fld_878[num2 - 1] + 1));
				}
			}
		}
		else
		{
			if (fld_861 != 6)
			{
				return;
			}
			if (num22 <= 2)
			{
				if (num19 == 1)
				{
					fld_869.Add((byte)(fld_878[num2 - 1] + 1));
				}
				if (num19 == 2)
				{
					fld_869.Add((byte)(fld_878[num2 - 2] + 1));
					fld_869.Add((byte)(fld_878[num2 - 1] + 1));
				}
				return;
			}
			if (num19 == 0)
			{
				fld_869.Add(124);
			}
			if (num19 == 1)
			{
				fld_869.Add((byte)((array8[0] << 2) + 1));
				fld_869.Add(240);
			}
			if (num19 == 2)
			{
				fld_869.Add((byte)((array8[0] << 2) + ((array8[1] & 0x30) >> 4)));
				fld_869.Add((byte)(((array8[1] & 0xF) << 4) + 7));
				fld_869.Add(192);
			}
			if (num19 == 3)
			{
				fld_869.Add((byte)((array8[0] << 2) + ((array8[1] & 0x30) >> 4)));
				fld_869.Add((byte)(((array8[1] & 0xF) << 4) + ((array8[2] & 0x3C) >> 2)));
				fld_869.Add((byte)(((array8[2] & 3) << 6) + 31));
			}
		}
	}

	private int mth_383(int p_0, int p_1)
	{
		int num = 149 * p_1 % 253 + 1;
		int num2;
		if (5u != 0)
		{
			num2 = num;
		}
		int num3 = p_0 + num2;
		int num4;
		if (uint.MaxValue != 0)
		{
			num4 = num3;
		}
		if (num4 <= 254)
		{
			return num4;
		}
		return num4 - 254;
	}

	private int mth_384(int p_0, int p_1)
	{
		int num = 149 * p_1 % 255 + 1;
		int num2 = default;
		if (0 == 0)
		{
			num2 = num;
		}
		int num3 = p_0 + num2;
		int num4;
		if (3u != 0)
		{
			num4 = num3;
		}
		if (num4 <= 255)
		{
			return num4;
		}
		return num4 - 256;
	}

	private bool mth_385(string p_0)
	{
		_ = 8;
		if (5 == 0)
		{
		}
		if (p_0 != null)
		{
			_ = 7;
			if (false)
			{
			}
			if (p_0.Length != 0)
			{
				_ = 3;
				if (-1 == 0)
				{
				}
				return mth_386(p_0[0]);
			}
		}
		return false;
	}

	private bool mth_386(char p_0)
	{
		_ = 2;
		if (7 == 0)
		{
		}
		char c = p_0;
		_ = 0;
		if (6 == 0)
		{
		}
		return mth_387((byte)c);
	}

	private bool mth_387(byte p_0)
	{
		byte b = p_0;
		_ = 4;
		if (5 == 0)
		{
		}
		if (b >= 48)
		{
			byte b2 = p_0;
			_ = -1;
			if (4 == 0)
			{
			}
			return b2 <= 57;
		}
		return false;
	}

	private bool mth_388(int p_0)
	{
		_ = 7;
		if (3 == 0)
		{
		}
		if (p_0 != 13)
		{
			_ = 2;
			if (4 == 0)
			{
			}
			if (p_0 != 32)
			{
				_ = 7;
				if (false)
				{
				}
				if (p_0 != 42 && p_0 != 62)
				{
					if ((p_0 >= 48 && p_0 <= 57) || (p_0 >= 65 && p_0 <= 90))
					{
						return true;
					}
					return false;
				}
			}
		}
		return true;
	}

	private string mth_389(int p_0, int p_1, bool p_2)
	{
		bool flag = p_2;
		_ = 2;
		if (5 == 0)
		{
		}
		if (flag)
		{
			_ = -1;
			if (-1 == 0)
			{
			}
			string text = Convert.ToString(p_0, 2);
			_ = 7;
			if (1 == 0)
			{
			}
			return text.PadLeft(p_1, '0');
		}
		return Convert.ToString(p_0, 2);
	}

	private int[] mth_390(long p_0)
	{
		_ = 4;
		if (3 == 0)
		{
		}
		if (p_0 >= 0)
		{
			_ = 8;
			if (5 == 0)
			{
			}
			if (p_0 <= 126)
			{
				int[] array = new int[2] { 241, 0 };
				_ = 0;
				if (1 == 0)
				{
				}
				array[1] = (int)p_0 + 1;
				return array;
			}
		}
		if (p_0 >= 127 && p_0 <= 16382)
		{
			return new int[3]
			{
				241,
				((int)p_0 - 127) / 254 + 128,
				((int)p_0 - 127) % 254 + 1
			};
		}
		return new int[4]
		{
			241,
			((int)p_0 - 16383) / 64516 + 192,
			((int)p_0 - 16383) / 254 % 254 + 1,
			((int)p_0 - 16383) % 254 + 1
		};
	}

	private void mth_391(int p_0, int p_1, int p_2, int p_3)
	{
		if (p_0 < 0)
		{
			int num = p_0 + fld_873;
			if (5u != 0)
			{
				p_0 = num;
			}
			int num2 = p_1 + (4 - (fld_873 + 4) % 8);
			if (5u != 0)
			{
				p_1 = num2;
			}
		}
		if (p_1 < 0)
		{
			int num3 = p_1 + fld_872;
			if (2u != 0)
			{
				p_1 = num3;
			}
			p_0 += 4 - (fld_872 + 4) % 8;
		}
		if (p_0 >= fld_873)
		{
			p_0 -= fld_873;
		}
		fld_876[p_0 * fld_872 + p_1] = 10 * p_2 + p_3;
	}

	private void mth_392(int p_0, int p_1, int p_2)
	{
		int p_3 = p_0 - 2;
		int p_4 = p_1 - 2;
		if (0 == 0)
		{
			mth_391(p_3, p_4, p_2, 1);
		}
		int p_5 = p_0 - 2;
		int p_6 = p_1 - 1;
		if (0 == 0)
		{
			mth_391(p_5, p_6, p_2, 2);
		}
		int p_7 = p_0 - 1;
		int p_8 = p_1 - 2;
		if (uint.MaxValue != 0)
		{
			mth_391(p_7, p_8, p_2, 3);
		}
		mth_391(p_0 - 1, p_1 - 1, p_2, 4);
		mth_391(p_0 - 1, p_1, p_2, 5);
		mth_391(p_0, p_1 - 2, p_2, 6);
		mth_391(p_0, p_1 - 1, p_2, 7);
		mth_391(p_0, p_1, p_2, 8);
	}

	private void mth_393(int p_0)
	{
		int p_1 = fld_873 - 1;
		if (true)
		{
			mth_391(p_1, 0, p_0, 1);
		}
		int p_2 = fld_873 - 1;
		if (6u != 0)
		{
			mth_391(p_2, 1, p_0, 2);
		}
		int p_3 = fld_873 - 1;
		if (5u != 0)
		{
			mth_391(p_3, 2, p_0, 3);
		}
		mth_391(0, fld_872 - 2, p_0, 4);
		mth_391(0, fld_872 - 1, p_0, 5);
		mth_391(1, fld_872 - 1, p_0, 6);
		mth_391(2, fld_872 - 1, p_0, 7);
		mth_391(3, fld_872 - 1, p_0, 8);
	}

	private void mth_394(int p_0)
	{
		int p_1 = fld_873 - 3;
		if (true)
		{
			mth_391(p_1, 0, p_0, 1);
		}
		int p_2 = fld_873 - 2;
		if (8u != 0)
		{
			mth_391(p_2, 0, p_0, 2);
		}
		int p_3 = fld_873 - 1;
		if (7u != 0)
		{
			mth_391(p_3, 0, p_0, 3);
		}
		mth_391(0, fld_872 - 4, p_0, 4);
		mth_391(0, fld_872 - 3, p_0, 5);
		mth_391(0, fld_872 - 2, p_0, 6);
		mth_391(0, fld_872 - 1, p_0, 7);
		mth_391(1, fld_872 - 1, p_0, 8);
	}

	private void mth_395(int p_0)
	{
		int p_1 = fld_873 - 3;
		if (7u != 0)
		{
			mth_391(p_1, 0, p_0, 1);
		}
		int p_2 = fld_873 - 2;
		if (5u != 0)
		{
			mth_391(p_2, 0, p_0, 2);
		}
		int p_3 = fld_873 - 1;
		if (uint.MaxValue != 0)
		{
			mth_391(p_3, 0, p_0, 3);
		}
		mth_391(0, fld_872 - 2, p_0, 4);
		mth_391(0, fld_872 - 1, p_0, 5);
		mth_391(1, fld_872 - 1, p_0, 6);
		mth_391(2, fld_872 - 1, p_0, 7);
		mth_391(3, fld_872 - 1, p_0, 8);
	}

	private void mth_396(int p_0)
	{
		int p_1 = fld_873 - 1;
		if (7u != 0)
		{
			mth_391(p_1, 0, p_0, 1);
		}
		int p_2 = fld_873 - 1;
		int p_3 = fld_872 - 1;
		if (2u != 0)
		{
			mth_391(p_2, p_3, p_0, 2);
		}
		int p_4 = fld_872 - 3;
		if (6u != 0)
		{
			mth_391(0, p_4, p_0, 3);
		}
		mth_391(0, fld_872 - 2, p_0, 4);
		mth_391(0, fld_872 - 1, p_0, 5);
		mth_391(1, fld_872 - 3, p_0, 6);
		mth_391(1, fld_872 - 2, p_0, 7);
		mth_391(1, fld_872 - 1, p_0, 8);
	}

	private void mth_397()
	{
		int num;
		if (true)
		{
			num = 1;
		}
		int num2;
		if (6u != 0)
		{
			num2 = 4;
		}
		int num3;
		if (2u != 0)
		{
			num3 = 0;
		}
		do
		{
			if (num2 == fld_873 && num3 == 0)
			{
				int num4 = num;
				int num5 = num4 + 1;
				if (2u != 0)
				{
					num = num5;
				}
				if (0 == 0)
				{
					mth_393(num4);
				}
			}
			if (num2 == fld_873 - 2 && num3 == 0 && fld_872 % 4 != 0)
			{
				int num6 = num;
				int num7 = num6 + 1;
				if (0 == 0)
				{
					num = num7;
				}
				if (2u != 0)
				{
					mth_394(num6);
				}
			}
			if (num2 == fld_873 - 2 && num3 == 0 && fld_872 % 8 == 4)
			{
				mth_395(num++);
			}
			if (num2 == fld_873 + 4 && num3 == 2 && fld_872 % 8 == 0)
			{
				mth_396(num++);
			}
			do
			{
				if (num2 < fld_873 && num3 >= 0 && fld_876[num2 * fld_872 + num3] == 0)
				{
					mth_392(num2, num3, num++);
				}
				num2 -= 2;
				num3 += 2;
			}
			while (num2 >= 0 && num3 < fld_872);
			num2++;
			num3 += 3;
			do
			{
				if (num2 >= 0 && num3 < fld_872 && fld_876[num2 * fld_872 + num3] == 0)
				{
					mth_392(num2, num3, num++);
				}
				num2 += 2;
				num3 -= 2;
			}
			while (num2 < fld_873 && num3 >= 0);
			num2 += 3;
			num3++;
		}
		while (num2 < fld_873 || num3 < fld_872);
		if (fld_876[fld_873 * fld_872 - 1] == 0)
		{
			fld_876[fld_873 * fld_872 - 1] = (fld_876[fld_873 * fld_872 - fld_872 - 2] = 1);
		}
	}

	private void mth_398()
	{
		int num = fld_870.Length;
		int num2;
		if (true)
		{
			num2 = num;
		}
		int i;
		if (true)
		{
			i = 0;
		}
		for (; i < num2; i++)
		{
			string text = mth_389(fld_870[i], 8, p_2: true);
			string text2;
			if (7u != 0)
			{
				text2 = text;
			}
			for (int j = 0; j < 8; j++)
			{
				int key = (i + 1) * 10 + (j + 1);
				fld_871.Add(key, text2[j] == '1');
			}
		}
	}

	private int[] mth_399(int p_0, int p_1)
	{
		List<int> list = new List<int>();
		List<int> list2;
		if (2u != 0)
		{
			list2 = list;
		}
		int num;
		if (4u != 0)
		{
			num = p_0;
		}
		while (num < fld_869.Count)
		{
			list2.Add(fld_869[num]);
			int num2 = num + p_1;
			if (0 == 0)
			{
				num = num2;
			}
		}
		return list2.ToArray();
	}

	private int[] mth_400(int p_0)
	{
		int[] array = new int[1];
		int[] array2;
		if (2u != 0)
		{
			array2 = array;
		}
		switch (p_0)
		{
		case 1001:
		{
			int[] array7 = new int[2];
			if (8u != 0)
			{
				array2 = array7;
			}
			array2[0] = 1;
			array2[1] = 27;
			break;
		}
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
			array2[0] = 4 + (p_0 - 48);
			break;
		default:
			if (p_0 >= 0 && p_0 <= 31)
			{
				int[] array3 = new int[2];
				if (7u != 0)
				{
					array2 = array3;
				}
				array2[0] = 0;
				array2[1] = p_0;
				break;
			}
			if (p_0 >= 33 && p_0 <= 47)
			{
				int[] array4 = new int[2];
				if (4u != 0)
				{
					array2 = array4;
				}
				array2[0] = 1;
				array2[1] = p_0 - 33;
				break;
			}
			if (p_0 >= 58 && p_0 <= 64)
			{
				int[] array5 = new int[2];
				if (5u != 0)
				{
					array2 = array5;
				}
				array2[0] = 1;
				array2[1] = 15 + (p_0 - 58);
				break;
			}
			if (p_0 >= 91 && p_0 <= 95)
			{
				int[] array6 = new int[2];
				if (true)
				{
					array2 = array6;
				}
				array2[0] = 1;
				array2[1] = 22 + (p_0 - 91);
				break;
			}
			switch (p_0)
			{
			case 96:
				array2 = new int[2] { 2, 0 };
				break;
			case 32:
				array2[0] = 3;
				break;
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 76:
			case 77:
			case 78:
			case 79:
			case 80:
			case 81:
			case 82:
			case 83:
			case 84:
			case 85:
			case 86:
			case 87:
			case 88:
			case 89:
			case 90:
				array2[0] = 14 + (p_0 - 65);
				break;
			default:
				if (p_0 >= 97 && p_0 <= 122)
				{
					array2 = new int[2]
					{
						2,
						1 + (p_0 - 97)
					};
				}
				else
				{
					array2 = ((p_0 < 123 || p_0 > 127) ? null : new int[2]
					{
						2,
						27 + (p_0 - 123)
					});
				}
				break;
			}
			break;
		}
		return array2;
	}

	private int[] mth_401(int p_0)
	{
		int[] array = new int[1];
		int[] array2;
		if (3u != 0)
		{
			array2 = array;
		}
		switch (p_0)
		{
		case 1001:
		{
			int[] array7 = new int[2];
			if (5u != 0)
			{
				array2 = array7;
			}
			array2[0] = 1;
			array2[1] = 27;
			break;
		}
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
			array2[0] = 4 + (p_0 - 48);
			break;
		default:
			if (p_0 >= 0 && p_0 <= 31)
			{
				int[] array3 = new int[2];
				if (2u != 0)
				{
					array2 = array3;
				}
				array2[0] = 0;
				array2[1] = p_0;
				break;
			}
			if (p_0 >= 33 && p_0 <= 47)
			{
				int[] array4 = new int[2];
				if (8u != 0)
				{
					array2 = array4;
				}
				array2[0] = 1;
				array2[1] = p_0 - 33;
				break;
			}
			if (p_0 >= 58 && p_0 <= 64)
			{
				int[] array5 = new int[2];
				if (0 == 0)
				{
					array2 = array5;
				}
				array2[0] = 1;
				array2[1] = 15 + (p_0 - 58);
				break;
			}
			if (p_0 >= 91 && p_0 <= 95)
			{
				int[] array6 = new int[2];
				if (7u != 0)
				{
					array2 = array6;
				}
				array2[0] = 1;
				array2[1] = 22 + (p_0 - 91);
				break;
			}
			switch (p_0)
			{
			case 96:
				array2 = new int[2] { 2, 0 };
				break;
			case 32:
				array2[0] = 3;
				break;
			case 97:
			case 98:
			case 99:
			case 100:
			case 101:
			case 102:
			case 103:
			case 104:
			case 105:
			case 106:
			case 107:
			case 108:
			case 109:
			case 110:
			case 111:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
			case 120:
			case 121:
			case 122:
				array2[0] = 14 + (p_0 - 97);
				break;
			default:
				if (p_0 >= 65 && p_0 <= 90)
				{
					array2 = new int[2]
					{
						2,
						1 + (p_0 - 65)
					};
				}
				else
				{
					array2 = ((p_0 < 123 || p_0 > 127) ? null : new int[2]
					{
						2,
						27 + (p_0 - 123)
					});
				}
				break;
			}
			break;
		}
		return array2;
	}

	private int mth_402(int p_0)
	{
		int num;
		if (2u != 0)
		{
			num = 0;
		}
		float num2;
		if (8u != 0)
		{
			num2 = 1f / 24f;
		}
		float num3;
		float num4 = default;
		float num5;
		float num6;
		float num7 = default;
		float num8;
		if (fld_861 == 1)
		{
			if (6u != 0)
			{
				num3 = 0f;
			}
			if (6u != 0)
			{
				num4 = 1f;
			}
			if (true)
			{
				num5 = 1f;
			}
			if (3u != 0)
			{
				num6 = 1f;
			}
			if (0 == 0)
			{
				num7 = 1f;
			}
			if (6u != 0)
			{
				num8 = 1.25f;
			}
		}
		else
		{
			if (4u != 0)
			{
				num3 = 1f;
			}
			if (0 == 0)
			{
				num4 = 2f;
			}
			num5 = 2f;
			num6 = 2f;
			num7 = 2f;
			num8 = 2.25f;
		}
		switch (fld_861)
		{
		case 2:
			num4 = 0f;
			break;
		case 3:
			num5 = 0f;
			break;
		case 5:
			num6 = 0f;
			break;
		case 6:
			num7 = 0f;
			break;
		case 4:
			num8 = 0f;
			break;
		}
		int num9 = p_0;
		int num10 = fld_878.Length;
		do
		{
			if (num9 == num10)
			{
				num3 = (float)Math.Ceiling(num3);
				num8 = (float)Math.Ceiling(num8);
				num7 = (float)Math.Ceiling(num7);
				num5 = (float)Math.Ceiling(num5);
				num6 = (float)Math.Ceiling(num6);
				num4 = (float)Math.Ceiling(num4);
				float num11 = num4;
				num = 2;
				if (num6 < num11 - num2)
				{
					num11 = num6;
					num = 5;
				}
				if (num5 < num11 - num2)
				{
					num11 = num5;
					num = 3;
				}
				if (num7 < num11 - num2)
				{
					num11 = num7;
					num = 6;
				}
				if (num8 < num11 - num2)
				{
					num11 = num8;
					num = 4;
				}
				if (num3 <= num11 + num2)
				{
					num = 1;
				}
			}
			else
			{
				if (mth_387((byte)fld_878[num9]))
				{
					num3 += 0.5f;
				}
				else
				{
					num3 = ((fld_878[num9] <= 127) ? ((float)Math.Ceiling(num3) + 1f) : ((float)Math.Ceiling(num3) + 2f));
				}
				if (fld_878[num9] == 32 || mth_387((byte)fld_878[num9]) || (fld_878[num9] >= 65 && fld_878[num9] <= 90))
				{
					num4 += 2f / 3f;
				}
				else
				{
					num4 = ((fld_878[num9] <= 127) ? (num4 + 1.3333334f) : (num4 + 2.6666667f));
				}
				if (fld_878[num9] == 32 || mth_387((byte)fld_878[num9]) || (fld_878[num9] >= 97 && fld_878[num9] <= 122))
				{
					num5 += 2f / 3f;
				}
				else
				{
					num5 = ((fld_878[num9] <= 127) ? (num5 + 1.3333334f) : (num5 + 2.6666667f));
				}
				if (mth_388(fld_878[num9]))
				{
					num6 += 2f / 3f;
				}
				else
				{
					num6 = ((fld_878[num9] <= 127) ? (num6 + 3.3333333f) : (num6 + 4.3333335f));
				}
				if (fld_878[num9] >= 32 && fld_878[num9] <= 94)
				{
					num7 += 0.75f;
				}
				else
				{
					num7 = ((fld_878[num9] <= 127) ? (num7 + 13f) : (num7 + 17f));
				}
				if (fld_878[num9] == 1001)
				{
					num7 += 13f;
				}
				num8 = ((fld_878[num9] != 1001 && fld_878[num9] != 1002) ? (num8 + 1f) : (num8 + 4f));
			}
			if (num9 > p_0 + 3)
			{
				if (num4 + 1f < num3 - num2 && num4 + 1f < num8 - num2 && num4 + 1f < num7 - num2 && num4 + 1f < num5 - num2)
				{
					if (num4 < num6 - num2)
					{
						num = 2;
					}
					if (num4 >= num6 - num2 && num4 <= num6 + num2)
					{
						num = ((!mth_403(num9)) ? 2 : 5);
					}
				}
				if (num6 + 1f < num3 - num2 && num6 + 1f < num8 - num2 && num6 + 1f < num7 - num2 && num6 + 1f < num5 - num2 && num6 + 1f < num4 - num2)
				{
					num = 5;
				}
				if (num5 + 1f < num3 - num2 && num5 + 1f < num8 - num2 && num5 + 1f < num7 - num2 && num5 + 1f < num6 - num2 && num5 + 1f < num4 - num2)
				{
					num = 3;
				}
				if (num7 + 1f < num3 - num2 && num7 + 1f < num8 - num2 && num7 + 1f < num5 - num2 && num7 + 1f < num6 - num2 && num7 + 1f < num4 - num2)
				{
					num = 6;
				}
				if (num8 + 1f <= num3 + num2 || (num8 + 1f < num7 - num2 && num8 + 1f < num5 - num2 && num8 + 1f < num6 - num2 && num8 + 1f < num4 - num2))
				{
					num = 4;
				}
				if (num3 + 1f <= num8 + num2 && num3 + 1f <= num7 + num2 && num3 + 1f <= num5 + num2 && num3 + 1f <= num6 + num2 && num3 + 1f <= num4 + num2)
				{
					num = 1;
				}
			}
			num9++;
		}
		while (num == 0);
		return num;
	}

	private bool mth_403(int p_0)
	{
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		int num2;
		if (true)
		{
			num2 = 0;
		}
		bool result;
		if (2u != 0)
		{
			result = false;
		}
		int num3 = fld_878.Length;
		for (int i = p_0; i < num3; i++)
		{
			if (num == 0 && !mth_388(fld_878[i]))
			{
				num = i;
			}
			if (num2 == 0 && (fld_878[i] == 13 || fld_878[i] == 42 || fld_878[i] == 62))
			{
				num2 = i;
			}
		}
		if (num != 0 && num2 != 0 && num2 < num)
		{
			result = true;
		}
		return result;
	}

	private int mth_404(double p_0)
	{
		_ = 1;
		if (8 == 0)
		{
		}
		return (int)Math.Ceiling(p_0);
	}

	internal static bool mth_405(string p_0)
	{
		try
		{
			int num = int.Parse(p_0.Substring(0, 3));
			int num2;
			if (uint.MaxValue != 0)
			{
				num2 = num;
			}
			int num3 = int.Parse(p_0.Substring(3, 3));
			int num4;
			if (5u != 0)
			{
				num4 = num3;
			}
			bool result = num2 >= 1 && num2 <= 254 && num4 >= 1 && num4 <= 254;
			if (5u != 0)
			{
				return result;
			}
		}
		catch
		{
			return false;
		}
		bool result2;
		return result2;
	}

	public override bool mth_1251()
	{
		return true;
	}
}
