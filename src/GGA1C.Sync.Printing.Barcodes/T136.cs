using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal abstract class T136 : T172
{
	protected int fld_1003;

	protected Dictionary<int, int> fld_1004;

	protected int fld_1005;

	protected List<int> fld_1006;

	protected int[] fld_1007;

	protected int fld_1008;

	protected int fld_1009;

	protected int[] fld_1010;

	protected int[] fld_1011;

	protected int fld_1012;

	protected bool fld_1013;

	protected Encoding fld_1014;

	protected Encoding fld_1015;

	protected string fld_1016;

	protected double fld_1017;

	protected QRCodeEncoding fld_1018;

	protected QRCodeErrorCorrectionLevel fld_1019;

	protected bool fld_1020;

	protected T136()
	{
		if (2u != 0)
		{
			fld_1003 = -1;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (uint.MaxValue != 0)
		{
			fld_1004 = dictionary;
		}
		if (uint.MaxValue != 0)
		{
			fld_1005 = -1;
		}
		fld_1006 = new List<int>();
		fld_1014 = Encoding.GetEncoding("Shift_JIS");
		fld_1015 = Encoding.GetEncoding("ISO-8859-1");
		fld_1016 = "ISO-8859-1";
		fld_1017 = 0.02;
		fld_1019 = QRCodeErrorCorrectionLevel.fld_2010;
	}

	public string mth_587()
	{
		_ = 0;
		if (4 == 0)
		{
		}
		return fld_1016;
	}

	public void mth_588(string p_0)
	{
		if (3u != 0)
		{
			fld_1016 = p_0;
		}
		try
		{
			Encoding encoding = Encoding.GetEncoding(p_0);
			if (2u != 0)
			{
				fld_1015 = encoding;
			}
		}
		catch
		{
			try
			{
				Encoding encoding2 = Encoding.GetEncoding(int.Parse(p_0));
				if (6u != 0)
				{
					fld_1015 = encoding2;
				}
			}
			catch
			{
				fld_1015 = Encoding.GetEncoding("ISO-8859-1");
			}
		}
	}

	public double mth_589()
	{
		_ = 0;
		if (-1 == 0)
		{
		}
		return fld_1017;
	}

	public void mth_590(double p_0)
	{
		if (6u != 0)
		{
			fld_1017 = p_0;
		}
	}

	public QRCodeEncoding mth_591()
	{
		_ = -1;
		if (2 == 0)
		{
		}
		return fld_1018;
	}

	public void mth_592(QRCodeEncoding p_0)
	{
		if (3u != 0)
		{
			fld_1018 = p_0;
		}
	}

	public QRCodeErrorCorrectionLevel mth_593()
	{
		_ = 1;
		if (8 == 0)
		{
		}
		return fld_1019;
	}

	public void mth_594(QRCodeErrorCorrectionLevel p_0)
	{
		if (3u != 0)
		{
			fld_1019 = p_0;
		}
	}

	public bool mth_595()
	{
		_ = -1;
		if (2 == 0)
		{
		}
		return fld_1020;
	}

	public void mth_596(bool p_0)
	{
		bool flag = p_0;
		if (8u != 0)
		{
			fld_1020 = flag;
		}
	}

	public override bool mth_1251()
	{
		return true;
	}

	protected void mth_598(string p_0)
	{
		if (string.IsNullOrEmpty(p_0))
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2;
		if (2u != 0)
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
		if (2u != 0)
		{
			i = 0;
		}
		for (; i < num; i++)
		{
			if (fld_1020 && p_0[i] == '~')
			{
				if (i + 1 < num)
				{
					if (p_0[i + 1] == '1')
					{
						if (!fld_1013)
						{
							list2.Add(1001);
						}
						int num2 = i + 1;
						if (uint.MaxValue != 0)
						{
							i = num2;
						}
					}
					else if (p_0[i + 1] == 'd')
					{
						if (i + 4 >= num || !mth_600(p_0[i + 2]) || !mth_600(p_0[i + 3]) || !mth_600(p_0[i + 4]))
						{
							throw new BarcodeException(14002, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14002]);
						}
						try
						{
							list2.Add(byte.Parse(p_0.Substring(i + 2, 3)));
							int num3 = i + 4;
							if (uint.MaxValue != 0)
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
							int num5;
							if (7u != 0)
							{
								num5 = num4;
							}
							if (num5 > 255)
							{
								throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
							}
							list2.Add(num5);
							int num6 = i + 3;
							if (3u != 0)
							{
								i = num6;
							}
						}
						catch
						{
							throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
						}
					}
					else
					{
						if (p_0[i + 1] == 'k' || p_0[i + 1] == 'K')
						{
							if (i + 5 >= num)
							{
								throw new BarcodeException(14006, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14006]);
							}
							try
							{
								int num7 = Convert.ToInt32(p_0.Substring(i + 2, 4), 16);
								int num8;
								if (2u != 0)
								{
									num8 = num7;
								}
								if (mth_602(num8))
								{
									list2.Add(num8);
									int num9 = i + 5;
									if (uint.MaxValue != 0)
									{
										i = num9;
									}
									continue;
								}
								throw new BarcodeException(14006, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14006]);
							}
							catch
							{
								throw new BarcodeException(14006, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14006]);
							}
						}
						if (p_0[i + 1] == '~')
						{
							list2.Add((byte)p_0[i + 1]);
							int num10 = i + 1;
							if (4u != 0)
							{
								i = num10;
							}
						}
						else if (p_0[i + 1] == '7')
						{
							if (i + 7 >= num || !mth_600(p_0[i + 2]) || !mth_600(p_0[i + 3]) || !mth_600(p_0[i + 4]) || !mth_600(p_0[i + 5]) || !mth_600(p_0[i + 6]) || !mth_600(p_0[i + 7]))
							{
								throw new BarcodeException(14001, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14001]);
							}
							try
							{
								if (!fld_1013)
								{
									int value = int.Parse(p_0.Substring(i + 2, 6));
									list2.Add(1002);
									fld_1004.Add(list2.Count - 1, value);
								}
								i += 7;
							}
							catch
							{
								throw new BarcodeException(14001, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14001]);
							}
						}
						else
						{
							list2.AddRange(T110.mth_454(fld_1015.GetBytes(p_0.Substring(i, 1))));
						}
					}
				}
				else
				{
					list2.AddRange(T110.mth_454(fld_1015.GetBytes(p_0.Substring(i, 1))));
				}
			}
			else
			{
				list2.AddRange(T110.mth_454(fld_1015.GetBytes(p_0.Substring(i, 1))));
			}
		}
		fld_1011 = list2.ToArray();
	}

	protected bool mth_599(string p_0)
	{
		_ = 6;
		if (2 == 0)
		{
		}
		if (p_0 != null)
		{
			_ = 2;
			if (4 == 0)
			{
			}
			if (p_0.Length != 0)
			{
				_ = 6;
				if (false)
				{
				}
				return mth_600(p_0[0]);
			}
		}
		return false;
	}

	protected bool mth_600(char p_0)
	{
		_ = 3;
		if (7 == 0)
		{
		}
		char c = p_0;
		_ = 6;
		if (4 == 0)
		{
		}
		return mth_601((byte)c);
	}

	protected bool mth_601(byte p_0)
	{
		byte b = p_0;
		_ = 3;
		if (-1 == 0)
		{
		}
		if (b >= 48)
		{
			byte b2 = p_0;
			_ = 5;
			if (7 == 0)
			{
			}
			return b2 <= 57;
		}
		return false;
	}

	protected bool mth_602(int p_0)
	{
		_ = 3;
		if (false)
		{
		}
		if (p_0 >= 33088)
		{
			_ = 3;
			if (4 == 0)
			{
			}
			if (p_0 <= 40956)
			{
				return true;
			}
		}
		_ = -1;
		if (false)
		{
		}
		if (p_0 >= 57408)
		{
			return p_0 <= 60351;
		}
		return false;
	}

	protected bool mth_603(char p_0)
	{
		_ = 8;
		if (3 == 0)
		{
		}
		char p_1 = p_0;
		_ = 3;
		if (-1 == 0)
		{
		}
		return mth_604(p_1);
	}

	protected bool mth_604(int p_0)
	{
		_ = 0;
		if (2 == 0)
		{
		}
		if (p_0 >= 48)
		{
			_ = -1;
			if (1 == 0)
			{
			}
			return p_0 <= 57;
		}
		return false;
	}

	protected bool mth_605(char p_0)
	{
		_ = 4;
		if (8 == 0)
		{
		}
		char p_1 = p_0;
		_ = 1;
		if (1 == 0)
		{
		}
		return mth_606(p_1);
	}

	protected bool mth_606(int p_0)
	{
		_ = 1;
		if (6 == 0)
		{
		}
		if (p_0 >= 48)
		{
			_ = 7;
			if (8 == 0)
			{
			}
			if (p_0 <= 57)
			{
				goto IL_0068;
			}
		}
		_ = 0;
		if (1 == 0)
		{
		}
		if ((p_0 < 65 || p_0 > 90) && p_0 != 32 && p_0 != 36 && p_0 != 37 && p_0 != 42 && p_0 != 43 && p_0 != 45 && p_0 != 46 && p_0 != 47 && p_0 != 58)
		{
			return p_0 == 1001;
		}
		goto IL_0068;
		IL_0068:
		return true;
	}

	protected int mth_607(char p_0)
	{
		_ = 3;
		if (8 == 0)
		{
		}
		char p_1 = p_0;
		_ = 2;
		if (8 == 0)
		{
		}
		return mth_608(p_1);
	}

	protected int mth_608(int p_0)
	{
		_ = 7;
		if (false)
		{
		}
		if (p_0 >= 48)
		{
			_ = 4;
			if (7 == 0)
			{
			}
			if (p_0 <= 57)
			{
				_ = 1;
				if (4 == 0)
				{
				}
				return p_0 - 48;
			}
		}
		if (p_0 >= 65 && p_0 <= 90)
		{
			return p_0 - 55;
		}
		switch (p_0)
		{
		case 32:
			return 36;
		case 36:
			return 37;
		case 37:
		case 1001:
			return 38;
		case 42:
			return 39;
		case 43:
			return 40;
		case 45:
			return 41;
		case 46:
			return 42;
		case 47:
			return 43;
		case 58:
			return 44;
		default:
			return -1;
		}
	}

	protected bool mth_609(int p_0)
	{
		_ = 8;
		if (7 == 0)
		{
		}
		if (p_0 >= 48)
		{
			_ = 2;
			if (4 == 0)
			{
			}
			return p_0 <= 57;
		}
		return false;
	}

	protected bool mth_610(int p_0)
	{
		_ = 6;
		if (2 == 0)
		{
		}
		if (p_0 != 32)
		{
			_ = 2;
			if (3 == 0)
			{
			}
			if (p_0 != 36)
			{
				_ = -1;
				if (false)
				{
				}
				if (p_0 != 37)
				{
					switch (p_0)
					{
					default:
						if (p_0 != 58)
						{
							if (p_0 >= 65)
							{
								return p_0 <= 90;
							}
							return false;
						}
						break;
					case 42:
					case 43:
					case 45:
					case 46:
					case 47:
						break;
					}
				}
			}
		}
		return true;
	}

	protected bool mth_611(int p_0)
	{
		_ = 1;
		if (3 == 0)
		{
		}
		if (p_0 >= 0)
		{
			_ = 8;
			if (1 == 0)
			{
			}
			if (p_0 <= 31)
			{
				goto IL_005d;
			}
		}
		_ = 4;
		if (-1 == 0)
		{
		}
		if ((p_0 < 33 || p_0 > 35) && (p_0 < 38 || p_0 > 41))
		{
			switch (p_0)
			{
			default:
				if (p_0 >= 91)
				{
					return p_0 <= 255;
				}
				return false;
			case 44:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
				break;
			}
		}
		goto IL_005d;
		IL_005d:
		return true;
	}

	protected string mth_612(int p_0)
	{
		_ = 3;
		if (5 == 0)
		{
		}
		_ = 0;
		if (7 == 0)
		{
		}
		return mth_613(p_0, 0);
	}

	protected string mth_613(int p_0, int p_1)
	{
		_ = 6;
		if (3 == 0)
		{
		}
		string text = Convert.ToString(p_0, 2);
		_ = -1;
		if (1 == 0)
		{
		}
		return text.PadLeft(p_1, '0');
	}

	protected int mth_614(string p_0)
	{
		_ = 7;
		if (3 == 0)
		{
		}
		return Convert.ToInt32(p_0, 2);
	}

	protected byte mth_615(string p_0)
	{
		_ = 6;
		if (false)
		{
		}
		return Convert.ToByte(p_0, 2);
	}

	protected int mth_616(char p_0)
	{
		char c = p_0;
		_ = 0;
		if (3 == 0)
		{
		}
		if (c != '1')
		{
			return 0;
		}
		return 1;
	}

	protected bool mth_617(int p_0)
	{
		_ = 7;
		if (-1 == 0)
		{
		}
		if (p_0 != 3)
		{
			_ = 3;
			if (3 == 0)
			{
			}
			if (p_0 != 17)
			{
				_ = 5;
				if (false)
				{
				}
				if (p_0 != 1 && p_0 != 129 && p_0 != 65 && p_0 != 5)
				{
					return p_0 == 33;
				}
			}
		}
		return true;
	}

	protected int mth_618(int p_0)
	{
		_ = -1;
		if (3 == 0)
		{
		}
		if (fld_1013)
		{
			_ = -1;
			if (7 == 0)
			{
			}
			return 11 + 2 * (p_0 - 1);
		}
		_ = 1;
		if (5 == 0)
		{
		}
		return 21 + 4 * (p_0 - 1);
	}

	protected void mth_619(ref int[] p_0, int p_1, int p_2, int p_3)
	{
		int[] array = new int[49];
		if (7u != 0)
		{
			__RvaInit.Load(array, "01000000010000000100000001000000010000000100000001000000010000000000000000000000000000000000000000000000010000000100000000000000010000000100000001000000000000000100000001000000000000000100000001000000010000000000000001000000010000000000000001000000010000000100000000000000010000000100000000000000000000000000000000000000000000000100000001000000010000000100000001000000010000000100000001000000");
		}
		int[] array2 = default;
		if (0 == 0)
		{
			array2 = array;
		}
		int i;
		if (2u != 0)
		{
			i = 0;
		}
		for (; i < 7; i++)
		{
			for (int j = 0; j < 7; j++)
			{
				if (array2[i + 7 * j] == 1)
				{
					p_0[(j + p_3) * p_1 + (i + p_2)] = 3;
				}
				else
				{
					p_0[(j + p_3) * p_1 + (i + p_2)] = 2;
				}
			}
		}
	}
}
