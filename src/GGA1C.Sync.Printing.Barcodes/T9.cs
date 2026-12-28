using System;
using System.Collections.Generic;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T9 : T172
{
	private Encoding fld_19;

	private bool fld_20;

	private List<int> fld_21;

	internal int[] fld_22;

	private Dictionary<int, bool> fld_23;

	private int fld_24;

	private int fld_25;

	private bool[,] fld_26;

	private int[] fld_27;

	private double fld_28;

	private double fld_29;

	private double fld_30;

	private static string fld_31;

	private int fld_32;

	private int fld_33;

	private double fld_34;

	private double fld_35;

	private string fld_36;

	private bool fld_37;

	private int fld_38;

	private int fld_39;

	private int[] fld_40;

	private bool fld_41;

	public T9()
	{
		Encoding encoding = Encoding.GetEncoding("ISO-8859-1");
		if (uint.MaxValue != 0)
		{
			fld_19 = encoding;
		}
		List<int> list = new List<int>();
		if (7u != 0)
		{
			fld_21 = list;
		}
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (4u != 0)
		{
			fld_23 = dictionary;
		}
		fld_36 = "3:2";
		fld_38 = 113;
		fld_39 = 3;
		fld_40 = new int[113]
		{
			341, 171, 173, 181, 213, 342, 346, 362, 426, 174,
			182, 186, 214, 218, 234, 299, 301, 309, 331, 333,
			339, 345, 357, 361, 405, 421, 425, 87, 91, 93,
			107, 109, 117, 151, 155, 157, 167, 179, 185, 203,
			205, 211, 217, 229, 233, 302, 310, 314, 334, 348,
			358, 364, 370, 372, 406, 410, 422, 428, 434, 436,
			458, 466, 468, 94, 110, 118, 122, 158, 188, 206,
			220, 230, 236, 242, 244, 279, 283, 285, 295, 307,
			313, 327, 355, 369, 395, 397, 403, 409, 419, 433,
			453, 457, 465, 47, 55, 59, 61, 79, 103, 115,
			121, 143, 199, 227, 241, 286, 316, 376, 398, 412,
			440, 454, 460
		};
		fld_41 = true;
		fld_30 = 1.0 / 48.0;
		fld_29 = 0.0;
	}

	static T9()
	{
		if (true)
		{
			fld_31 = "^[\\x00-\\xff]*$";
		}
	}

	public double mth_29()
	{
		_ = 6;
		if (3 == 0)
		{
		}
		return fld_30;
	}

	public void mth_30(double p_0)
	{
		if (true)
		{
			fld_30 = p_0;
		}
	}

	public bool mth_31()
	{
		_ = 1;
		if (4 == 0)
		{
		}
		return fld_20;
	}

	public void mth_32(bool p_0)
	{
		bool flag = p_0;
		if (5u != 0)
		{
			fld_20 = flag;
		}
	}

	public int mth_33()
	{
		_ = 4;
		if (8 == 0)
		{
		}
		return fld_32;
	}

	public void mth_34(int p_0)
	{
		int num = ((p_0 >= 0) ? p_0 : 0);
		if (5u != 0)
		{
			fld_32 = num;
		}
	}

	public int mth_35()
	{
		_ = 8;
		if (4 == 0)
		{
		}
		return fld_33;
	}

	public void mth_36(int p_0)
	{
		int num = ((p_0 >= 0) ? p_0 : 0);
		if (4u != 0)
		{
			fld_33 = num;
		}
	}

	public string mth_37()
	{
		_ = 1;
		if (1 == 0)
		{
		}
		return fld_36;
	}

	public void mth_38(string p_0)
	{
		if (3u != 0)
		{
			fld_36 = p_0;
		}
	}

	public bool mth_39()
	{
		_ = 5;
		if (1 == 0)
		{
		}
		return fld_37;
	}

	public void mth_40(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_37 = flag;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_31))
		{
			throw new BarcodeException(11000);
		}
		if (!string.IsNullOrEmpty(fld_36))
		{
			int num = fld_36.IndexOf(':');
			int num2;
			if (true)
			{
				num2 = num;
			}
			if (num2 <= 0)
			{
				throw new BarcodeException(17000, "The DotCode Aspect Ratio is not valid. It must be in the form of W:H where W and H are integers e.g. 3:2");
			}
			try
			{
				double num3 = double.Parse(fld_36.Substring(0, num2));
				if (4u != 0)
				{
					fld_34 = num3;
				}
				double num4 = double.Parse(fld_36.Substring(num2 + 1));
				if (4u != 0)
				{
					fld_35 = num4;
				}
				if (fld_34 > 20.0)
				{
					throw new BarcodeException(17000, "The DotCode Aspect Ratio for Width is not valid. It must be in the range 1 to 20");
				}
				if (fld_35 > 20.0)
				{
					throw new BarcodeException(17000, "The DotCode Aspect Ratio for Height is not valid. It must be in the range 1 to 20");
				}
			}
			catch
			{
				throw new BarcodeException(17000, "The DotCode Aspect Ratio is not valid. It must be in the form of W:H where W and H are integers e.g. 3:2");
			}
		}
		if (fld_33 > 0 && fld_33 < 5)
		{
			throw new BarcodeException(17000, "The DotCode Rows must be greater than or equal to 5");
		}
		if (fld_32 > 0 && fld_32 < 5)
		{
			throw new BarcodeException(17000, "The DotCode Columns must be greater than or equal to 5");
		}
		if (fld_32 > 0 && fld_33 > 0 && ((fld_32 % 2 == 0 && fld_33 % 2 == 0) || (fld_32 % 2 != 0 && fld_33 % 2 != 0)))
		{
			throw new BarcodeException(17000, "For DotCode barcode, the sum of Columns plus Rows must be an odd number i.e. if Columns is odd, then Rows must be even; or vice versa");
		}
		if (2u != 0)
		{
			base.mth_1226();
		}
		mth_42();
	}

	protected virtual void mth_42()
	{
		if (7u != 0)
		{
			fld_41 = true;
		}
		if (mth_39())
		{
			string p_ = mth_1189();
			if (3u != 0)
			{
				T11.mth_115(p_);
			}
		}
		else if (mth_31() && mth_1189().StartsWith("~1"))
		{
			if (6u != 0)
			{
				fld_41 = false;
			}
			string p_2 = mth_1189().Substring(2);
			if (3u != 0)
			{
				base.mth_1190(p_2);
			}
			if (string.IsNullOrEmpty(base.mth_1189()))
			{
				throw new BarcodeException(10000);
			}
		}
		else
		{
			try
			{
				string p_3 = mth_1189();
				if (true)
				{
					T11.mth_115(p_3);
				}
			}
			catch
			{
				if (4u != 0)
				{
					fld_41 = false;
				}
			}
		}
		if (fld_41)
		{
			if (mth_1201() && string.IsNullOrEmpty(mth_1185()))
			{
				string p_4 = T11.mth_80(mth_1189());
				if (3u != 0)
				{
					mth_1186(p_4);
				}
			}
			mth_32(p_0: true);
			string text = T11.mth_75(mth_1189());
			mth_1190(text.Replace('È'.ToString(), "~1"));
		}
		else if (mth_1201() && string.IsNullOrEmpty(mth_1185()))
		{
			mth_1186(mth_1189());
		}
		mth_44();
		double num = 0.0;
		double num2 = fld_28;
		if (mth_1221() == 0.0)
		{
			for (int i = 0; i < fld_25; i++)
			{
				for (int j = 0; j < fld_24; j++)
				{
					if (fld_26[i, j])
					{
						mth_1232(num + fld_30 * (double)j, num2 + fld_30 * (double)i, fld_30);
						fld_29 = num + fld_30 * (double)j;
					}
				}
				fld_28 += fld_30;
			}
			return;
		}
		num2 += mth_1221();
		for (int i = 0; i < fld_25; i++)
		{
			for (int j = 0; j < fld_24; j++)
			{
				if (fld_26[i, j])
				{
					fld_1299.mth_485().Add(new T152(num + fld_30 * (double)j, num2 + fld_30 * (double)i, fld_30, fld_30));
					fld_29 = num + fld_30 * (double)j;
				}
			}
			fld_28 += fld_30;
		}
	}

	private void mth_43(string p_0)
	{
		if (string.IsNullOrEmpty(p_0))
		{
			throw new BarcodeException(10000);
		}
		List<int> list = new List<int>();
		List<int> list2;
		if (3u != 0)
		{
			list2 = list;
		}
		int length = p_0.Length;
		int num;
		if (true)
		{
			num = length;
		}
		int i;
		if (5u != 0)
		{
			i = 0;
		}
		for (; i < num; i++)
		{
			if (fld_20 && p_0[i] == '~')
			{
				if (i + 1 < num)
				{
					if (p_0[i + 1] == '1')
					{
						list2.Add(107);
						int num2 = i + 1;
						if (7u != 0)
						{
							i = num2;
						}
					}
					else if (p_0[i + 1] == '3')
					{
						list2.Add(109);
						int num3 = i + 1;
						if (2u != 0)
						{
							i = num3;
						}
					}
					else if (p_0[i + 1] == 'd')
					{
						if (i + 4 >= num || !mth_67(p_0[i + 2]) || !mth_67(p_0[i + 3]) || !mth_67(p_0[i + 4]))
						{
							throw new BarcodeException(14002, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14002]);
						}
						try
						{
							list2.Add(byte.Parse(p_0.Substring(i + 2, 3)));
							int num4 = i + 4;
							if (4u != 0)
							{
								i = num4;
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
							int num5 = Convert.ToInt32(p_0.Substring(i + 2, 2), 16);
							int num6;
							if (3u != 0)
							{
								num6 = num5;
							}
							if (num6 > 255)
							{
								throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
							}
							list2.Add(num6);
							i += 3;
						}
						catch
						{
							throw new BarcodeException(14003, BarcodeException.prp_1505[14000] + " " + BarcodeException.prp_1505[14003]);
						}
					}
					else if (p_0[i + 1] == '~')
					{
						list2.Add((byte)p_0[i + 1]);
						i++;
					}
				}
				else
				{
					list2.AddRange(T110.mth_454(fld_19.GetBytes(p_0.Substring(i, 1))));
				}
			}
			else
			{
				list2.AddRange(T110.mth_454(fld_19.GetBytes(p_0.Substring(i, 1))));
			}
		}
		fld_27 = list2.ToArray();
	}

	private void mth_44()
	{
		string p_ = mth_1189();
		if (2u != 0)
		{
			mth_43(p_);
		}
		if (fld_27 == null)
		{
			throw new BarcodeException(10000);
		}
		int num = fld_27.Length;
		int num2;
		if (2u != 0)
		{
			num2 = num;
		}
		int num3;
		if (uint.MaxValue != 0)
		{
			num3 = 5;
		}
		int num4;
		if (2u != 0)
		{
			num4 = 5;
		}
		int[] array = new int[4];
		int[] array2;
		if (true)
		{
			array2 = array;
		}
		int num5;
		if (6u != 0)
		{
			num5 = 0;
		}
		byte[] array3 = new byte[num2 * 3];
		byte[] array4;
		if (5u != 0)
		{
			array4 = array3;
		}
		int num6 = mth_62(ref fld_27, num2, array4, num5);
		int num7;
		if (8u != 0)
		{
			num7 = num6;
		}
		int num8 = 3 + num7 / 2;
		int num9;
		if (2u != 0)
		{
			num9 = num8;
		}
		int num10 = 9 * (num7 + 3 + num7 / 2) + 2;
		int num11 = default;
		if (0 == 0)
		{
			num11 = num10;
		}
		int num12 = num11 * 2;
		if ((fld_34 > 0.0 && fld_35 > 0.0) || (fld_32 == 0 && fld_33 == 0))
		{
			if (!(fld_34 > 0.0) || !(fld_35 > 0.0))
			{
				fld_34 = 3.0;
				fld_35 = 2.0;
			}
			float num13 = (float)Math.Sqrt((double)num12 * (fld_35 / fld_34));
			float num14 = (float)Math.Sqrt((double)num12 * (fld_34 / fld_35));
			num3 = (int)num13;
			num4 = (int)num14;
			if ((num4 + num3) % 2 == 1)
			{
				if (num4 * num3 < num12)
				{
					num4++;
					num3++;
				}
			}
			else if (num13 * (float)num4 < num14 * (float)num3)
			{
				num4++;
				if (num4 * num3 < num12)
				{
					num4--;
					num3++;
					if (num4 * num3 < num12)
					{
						num4 += 2;
					}
				}
			}
			else
			{
				num3++;
				if (num4 * num3 < num12)
				{
					num4++;
					num3--;
					if (num4 * num3 < num12)
					{
						num3 += 2;
					}
				}
			}
		}
		else if (fld_33 == 0 && fld_32 != 0)
		{
			num4 = fld_32;
			num3 = (num12 + (num4 - 1)) / num4;
			if ((num4 + num3) % 2 == 0)
			{
				num3++;
			}
			if (num3 < 5)
			{
				throw new BarcodeException(17000, "The specified DotCode Columns is too big.");
			}
		}
		else if (fld_33 != 0 && fld_32 == 0)
		{
			num3 = fld_33;
			num4 = (num12 + (num3 - 1)) / num3;
			if ((num4 + num3) % 2 == 0)
			{
				num4++;
			}
			if (num4 < 5)
			{
				throw new BarcodeException(17000, "The specified DotCode Rows is too big.");
			}
		}
		else if (fld_33 > 0 && fld_32 > 0)
		{
			if (fld_33 * fld_32 < num12)
			{
				throw new BarcodeException(17000, "The specified number of Columns and Rows is not sufficient to hold the data to encode.");
			}
			num3 = fld_33;
			num4 = fld_32;
		}
		if (num3 > 200 || num4 > 200)
		{
			throw new BarcodeException(15000);
		}
		mth_1225().Add("DotCodeColumns", num4);
		mth_1225().Add("DotCodeRows", num3);
		int num15 = num3 * num4 / 2;
		int num16 = num15 - num11;
		int num17 = 1;
		while (num16 >= 9)
		{
			if (num16 < 18 && num7 % 2 == 0)
			{
				num16 -= 9;
			}
			else
			{
				if (num16 < 18)
				{
					break;
				}
				num16 = ((num7 % 2 != 0) ? (num16 - 18) : (num16 - 9));
			}
			if (num17 == 1 && num5 == 1)
			{
				array4[num7] = 109;
			}
			else
			{
				array4[num7] = 106;
			}
			num7++;
			num17 = 0;
		}
		num9 = 3 + num7 / 2;
		byte[] p_2 = new byte[num7 + 1 + num9];
		List<byte> p_3 = new List<byte>();
		List<byte> p_4 = new List<byte>();
		for (int i = 0; i < 4; i++)
		{
			switch (i)
			{
			case 0:
			{
				p_2[0] = 0;
				for (int j = 0; j < num7; j++)
				{
					p_2[j + 1] = array4[j];
				}
				break;
			}
			case 1:
			{
				int num18 = 0;
				p_2[0] = 1;
				for (int j = 0; j < num7; j++)
				{
					p_2[j + 1] = (byte)((num18 + array4[j]) % 113);
					num18 += 3;
				}
				break;
			}
			case 2:
			{
				int num18 = 0;
				p_2[0] = 2;
				for (int j = 0; j < num7; j++)
				{
					p_2[j + 1] = (byte)((num18 + array4[j]) % 113);
					num18 += 7;
				}
				break;
			}
			case 3:
			{
				int num18 = 0;
				p_2[0] = 3;
				for (int j = 0; j < num7; j++)
				{
					p_2[j + 1] = (byte)((num18 + array4[j]) % 113);
					num18 += 17;
				}
				break;
			}
			}
			mth_51(num7 + 1, num9, ref p_2);
			p_3.Clear();
			for (int k = mth_63(p_2, num7 + num9 + 1, ref p_3); k < num15; k++)
			{
				p_3.Add(1);
			}
			p_4.Clear();
			p_4.AddRange(new byte[num3 * num4]);
			mth_65(ref p_3, num4, num3, ref p_4);
			array2[i] = mth_48(p_4.ToArray(), num3, num4);
		}
		int num19 = array2[0];
		int num20 = 0;
		for (int i = 1; i < 4; i++)
		{
			if (array2[i] > num19)
			{
				num19 = array2[i];
				num20 = i;
			}
		}
		switch (num20)
		{
		case 0:
		{
			p_2[0] = 0;
			for (int j = 0; j < num7; j++)
			{
				p_2[j + 1] = array4[j];
			}
			goto default;
		}
		case 1:
		{
			int num18 = 0;
			p_2[0] = 1;
			for (int j = 0; j < num7; j++)
			{
				p_2[j + 1] = (byte)((num18 + array4[j]) % 113);
				num18 += 3;
			}
			goto default;
		}
		case 2:
		{
			int num18 = 0;
			p_2[0] = 2;
			for (int j = 0; j < num7; j++)
			{
				p_2[j + 1] = (byte)((num18 + array4[j]) % 113);
				num18 += 7;
			}
			goto default;
		}
		default:
		{
			mth_51(num7 + 1, num9, ref p_2);
			p_3.Clear();
			for (int k = mth_63(p_2, num7 + num9 + 1, ref p_3); k < num15; k++)
			{
				p_3.Add(1);
			}
			p_4.Clear();
			p_4.AddRange(new byte[num3 * num4]);
			mth_65(ref p_3, num4, num3, ref p_4);
			break;
		}
		case 3:
			break;
		}
		fld_24 = num4;
		fld_25 = num3;
		fld_26 = new bool[fld_25, fld_24];
		for (int l = 0; l < num3; l++)
		{
			for (int j = 0; j < num4; j++)
			{
				if (p_4[l * num4 + j] == 1)
				{
					fld_26[l, j] = true;
				}
			}
		}
	}

	private int mth_45(byte[] p_0, int p_1, int p_2, int p_3, int p_4)
	{
		int result;
		if (7u != 0)
		{
			result = 0;
		}
		if (p_3 >= 0 && p_3 < p_2 && p_4 >= 0 && p_4 < p_1 && p_0[p_4 * p_2 + p_3] == 1)
		{
			if (2u != 0)
			{
				result = 1;
			}
		}
		return result;
	}

	private int mth_46(byte[] p_0, int p_1, int p_2, int p_3)
	{
		int num = p_3 & 1;
		int num2 = default;
		if (0 == 0)
		{
			num2 = num;
		}
		while (num2 < p_1)
		{
			if (mth_45(p_0, p_1, p_2, p_3, num2) == 1)
			{
				return 0;
			}
			int num3 = num2 + 2;
			if (4u != 0)
			{
				num2 = num3;
			}
		}
		return 1;
	}

	private int mth_47(byte[] p_0, int p_1, int p_2, int p_3)
	{
		int num = p_3 & 1;
		int num2;
		if (7u != 0)
		{
			num2 = num;
		}
		while (num2 < p_2)
		{
			if (mth_45(p_0, p_1, p_2, num2, p_3) == 1)
			{
				return 0;
			}
			int num3 = num2 + 2;
			if (6u != 0)
			{
				num2 = num3;
			}
		}
		return 1;
	}

	private int mth_48(byte[] p_0, int p_1, int p_2)
	{
		int num;
		if (true)
		{
			num = 0;
		}
		int num2;
		if (8u != 0)
		{
			num2 = 0;
		}
		int j;
		int num3;
		int i;
		if ((p_1 & 1) != 0)
		{
			if (p_1 < 12)
			{
				if (uint.MaxValue != 0)
				{
					i = 1;
				}
				if (5u != 0)
				{
					num3 = 0;
				}
				for (; i < p_2 - 1; i++)
				{
					if (mth_46(p_0, p_1, p_2, i) == 0)
					{
						if (true)
						{
							num3 = 0;
						}
						if (num != 0)
						{
							int num4 = num2 + num;
							if (7u != 0)
							{
								num2 = num4;
							}
							if (0 == 0)
							{
								num = 0;
							}
						}
						continue;
					}
					int num5 = num3 + 1;
					if (0 == 0)
					{
						num3 = num5;
					}
					if (num3 == 1)
					{
						if (6u != 0)
						{
							num = p_1;
						}
						continue;
					}
					int num6 = num * p_1;
					if (3u != 0)
					{
						num = num6;
					}
				}
			}
		}
		else if (p_2 < 12)
		{
			j = 1;
			num3 = 0;
			for (; j < p_1 - 1; j++)
			{
				if (mth_47(p_0, p_1, p_2, j) == 0)
				{
					num3 = 0;
					if (num != 0)
					{
						num2 += num;
						num = 0;
					}
				}
				else
				{
					num3++;
					num = ((num3 != 1) ? (num * p_2) : p_2);
				}
			}
		}
		num2 += num;
		i = (num3 = 0);
		int num8;
		int num7 = (num8 = -1);
		for (; i < p_2; i += 2)
		{
			if (mth_45(p_0, p_1, p_2, i, 0) != 0)
			{
				if (num7 < 0)
				{
					num7 = i;
				}
				num8 = i;
				num3++;
			}
		}
		int num9 = num3 + num8 - num7;
		num9 *= p_1;
		i = p_2 & 1;
		num3 = 0;
		num7 = (num8 = -1);
		for (; i < p_2; i += 2)
		{
			if (mth_45(p_0, p_1, p_2, i, p_1 - 1) != 0)
			{
				if (num7 < 0)
				{
					num7 = i;
				}
				num8 = i;
				num3++;
			}
		}
		num3 += num8 - num7;
		num3 *= p_1;
		if (num3 < num9)
		{
			num9 = num3;
		}
		j = (num3 = 0);
		num7 = (num8 = -1);
		for (; j < p_1; j += 2)
		{
			if (mth_45(p_0, p_1, p_2, 0, j) != 0)
			{
				if (num7 < 0)
				{
					num7 = j;
				}
				num8 = j;
				num3++;
			}
		}
		num3 += num8 - num7;
		num3 *= p_2;
		if (num3 < num9)
		{
			num9 = num3;
		}
		j = p_1 & 1;
		num3 = 0;
		num7 = (num8 = -1);
		for (; j < p_1; j += 2)
		{
			if (mth_45(p_0, p_1, p_2, p_2 - 1, j) != 0)
			{
				if (num7 < 0)
				{
					num7 = j;
				}
				num8 = j;
				num3++;
			}
		}
		num3 += num8 - num7;
		num3 *= p_2;
		if (num3 < num9)
		{
			num9 = num3;
		}
		j = 0;
		num3 = 0;
		for (; j < p_1; j++)
		{
			for (i = j & 1; i < p_2; i += 2)
			{
				if (mth_45(p_0, p_1, p_2, i - 1, j - 1) == 0 && mth_45(p_0, p_1, p_2, i + 1, j - 1) == 0 && mth_45(p_0, p_1, p_2, i - 1, j + 1) == 0 && mth_45(p_0, p_1, p_2, i + 1, j + 1) == 0 && (mth_45(p_0, p_1, p_2, i, j) == 0 || (mth_45(p_0, p_1, p_2, i - 2, j) == 0 && mth_45(p_0, p_1, p_2, i, j - 2) == 0 && mth_45(p_0, p_1, p_2, i + 2, j) == 0 && mth_45(p_0, p_1, p_2, i, j + 2) == 0)))
				{
					num3++;
				}
			}
		}
		return num9 - num3 * num3 - num2;
	}

	private int mth_49(byte[] p_0, int p_1, int p_2, int p_3, int p_4)
	{
		int result;
		if (4u != 0)
		{
			result = 0;
		}
		if (p_3 >= 0 && p_3 < p_2 && p_4 >= 0 && p_4 < p_1 && p_0[p_4 * p_2 + p_3] == 1)
		{
			if (6u != 0)
			{
				result = 1;
			}
		}
		return result;
	}

	private int mth_50(byte[] p_0, int p_1, int p_2)
	{
		int num;
		if (8u != 0)
		{
			num = 0;
		}
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = -1;
		}
		int num3;
		if (uint.MaxValue != 0)
		{
			num3 = -1;
		}
		int num4;
		if (2u != 0)
		{
			num4 = 0;
		}
		while (num4 < p_2)
		{
			if (mth_49(p_0, p_1, p_2, num4, 0) == 1)
			{
				if (num2 < 0)
				{
					int num5 = num4;
					if (5u != 0)
					{
						num2 = num5;
					}
				}
				int num6 = num4;
				if (4u != 0)
				{
					num3 = num6;
				}
				int num7 = num + 1;
				if (7u != 0)
				{
					num = num7;
				}
			}
			int num8 = num4 + 2;
			if (4u != 0)
			{
				num4 = num8;
			}
		}
		int num9 = num + num3 - num2;
		int num10;
		if (7u != 0)
		{
			num10 = num9;
		}
		int num11 = num10 * p_1;
		if (2u != 0)
		{
			num10 = num11;
		}
		num = 0;
		num2 = -1;
		for (num4 = p_2 & 1; num4 < p_2; num4 += 2)
		{
			if (mth_49(p_0, p_1, p_2, num4, p_1 - 1) == 1)
			{
				if (num2 < 0)
				{
					num2 = num4;
				}
				num3 = num4;
				num++;
			}
		}
		num += num3 - num2;
		num *= p_1;
		if (num < num10)
		{
			num10 = num;
		}
		num = 0;
		num2 = -1;
		for (int i = 0; i < p_1; i += 2)
		{
			if (mth_49(p_0, p_1, p_2, 0, i) == 1)
			{
				if (num2 < 0)
				{
					num2 = i;
				}
				num3 = i;
				num++;
			}
		}
		num += num3 - num2;
		num *= p_2;
		if (num < num10)
		{
			num10 = num;
		}
		num = 0;
		num2 = -1;
		for (int i = p_1 & 1; i < p_1; i += 2)
		{
			if (mth_49(p_0, p_1, p_2, p_2 - 1, i) == 1)
			{
				if (num2 < 0)
				{
					num2 = i;
				}
				num3 = i;
				num++;
			}
		}
		num += num3 - num2;
		num *= p_2;
		if (num < num10)
		{
			num10 = num;
		}
		num = 0;
		for (int i = 0; i < p_1; i++)
		{
			for (num4 = i & 1; num4 < p_2; num4 += 2)
			{
				if (mth_49(p_0, p_1, p_2, num4 - 1, i - 1) != 1 && mth_49(p_0, p_1, p_2, num4 + 1, i - 1) != 1 && mth_49(p_0, p_1, p_2, num4 - 1, i + 1) != 1 && mth_49(p_0, p_1, p_2, num4 + 1, i + 1) != 1 && (mth_49(p_0, p_1, p_2, num4, i) != 1 || (mth_49(p_0, p_1, p_2, num4 - 2, i) != 1 && mth_49(p_0, p_1, p_2, num4, i - 2) != 1 && mth_49(p_0, p_1, p_2, num4 + 2, i) != 1 && mth_49(p_0, p_1, p_2, num4, i + 2) != 1)))
				{
					num++;
				}
			}
		}
		return num10 - num * num;
	}

	private void mth_51(int p_0, int p_1, ref byte[] p_2)
	{
		int[] array = new int[fld_38];
		int[] array2 = default;
		if (0 == 0)
		{
			array2 = array;
		}
		int[] array3 = new int[fld_38];
		int[] array4;
		if (2u != 0)
		{
			array4 = array3;
		}
		array2[0] = 1;
		int num;
		if (7u != 0)
		{
			num = 1;
		}
		while (num <= p_1 && num < fld_38)
		{
			array2[num] = fld_39 * array2[num - 1] % fld_38;
			int num2 = num + 1;
			if (2u != 0)
			{
				num = num2;
			}
		}
		int num3 = p_0 + p_1;
		int num4;
		if (8u != 0)
		{
			num4 = num3;
		}
		int num5 = (num4 + fld_38 - 2) / (fld_38 - 1);
		int num6;
		if (7u != 0)
		{
			num6 = num5;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		for (; i < num6; i++)
		{
			int num7 = (p_0 - i + num6 - 1) / num6;
			int num8;
			if (2u != 0)
			{
				num8 = num7;
			}
			int num9 = (num4 - i + num6 - 1) / num6;
			int num10;
			if (3u != 0)
			{
				num10 = num9;
			}
			int num11 = num10 - num8;
			for (num = 1; num <= num11; num++)
			{
				array4[num] = 0;
			}
			array4[0] = 1;
			for (num = 1; num <= num11; num++)
			{
				for (int num12 = num11; num12 >= 1; num12--)
				{
					array4[num12] = (fld_38 + array4[num12] - array2[num] * array4[num12 - 1] % fld_38) % fld_38;
				}
			}
			for (num = num8; num < num10; num++)
			{
				p_2[i + num * num6] = 0;
			}
			for (num = 0; num < num8; num++)
			{
				int num13 = (p_2[i + num * num6] + p_2[i + num8 * num6]) % fld_38;
				for (int num12 = 0; num12 < num11 - 1; num12++)
				{
					p_2[i + (num8 + num12) * num6] = (byte)((fld_38 - array4[num12 + 1] * num13 % fld_38 + p_2[i + (num8 + num12 + 1) * num6]) % fld_38);
				}
				p_2[i + (num8 + num11 - 1) * num6] = (byte)((fld_38 - array4[num11] * num13 % fld_38) % fld_38);
			}
			for (num = num8; num < num10; num++)
			{
				p_2[i + num * num6] = (byte)((fld_38 - p_2[i + num * num6]) % fld_38);
			}
		}
	}

	private int mth_52(ref int[] p_0, int p_1, int p_2)
	{
		int result;
		if (5u != 0)
		{
			result = 0;
		}
		if (p_1 < p_2 && p_0[p_1] <= 95)
		{
			if (3u != 0)
			{
				result = 1;
			}
		}
		return result;
	}

	private int mth_53(ref int[] p_0, int p_1, int p_2)
	{
		int result;
		if (2u != 0)
		{
			result = 0;
		}
		if (p_1 < p_2)
		{
			if (p_0[p_1] >= 32)
			{
				if (2u != 0)
				{
					result = 1;
				}
			}
			int num = p_0[p_1];
			int num2;
			if (7u != 0)
			{
				num2 = num;
			}
			switch (num2)
			{
			case 9:
			case 28:
			case 29:
			case 30:
				result = 1;
				break;
			}
			if (p_1 != p_2 - 2 && p_0[p_1] == 13 && p_0[p_1 + 1] == 10)
			{
				result = 1;
			}
		}
		return result;
	}

	private int mth_54(ref int[] p_0, int p_1, int p_2)
	{
		int result;
		if (true)
		{
			result = 0;
		}
		if (p_1 <= p_2 - 2 && p_0[p_1] >= 48 && p_0[p_1] <= 57 && p_0[p_1 + 1] >= 48 && p_0[p_1 + 1] <= 57)
		{
			if (8u != 0)
			{
				result = 1;
			}
		}
		return result;
	}

	private int mth_55(ref int[] p_0, int p_1, int p_2)
	{
		int num;
		if (7u != 0)
		{
			num = p_1;
		}
		while (num < p_2 && p_0[num] >= 48 && p_0[num] <= 57)
		{
			int num2 = num + 1;
			if (5u != 0)
			{
				num = num2;
			}
		}
		return num - p_1;
	}

	private int mth_56(ref int[] p_0, int p_1, int p_2)
	{
		int result;
		if (uint.MaxValue != 0)
		{
			result = 0;
		}
		if (mth_55(ref p_0, p_1, p_2) >= 10 && p_0[p_1] == 49 && p_0[p_1 + 1] == 55 && p_0[p_1 + 8] == 49 && p_0[p_1 + 9] == 48)
		{
			if (6u != 0)
			{
				result = 1;
			}
		}
		return result;
	}

	private int mth_57(ref int[] p_0, int p_1, int p_2)
	{
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		int i;
		if (true)
		{
			i = p_1;
		}
		for (; i < p_2 && mth_54(ref p_0, i, p_2) == 1; i += 2)
		{
			int num2 = num + 1;
			if (uint.MaxValue != 0)
			{
				num = num2;
			}
		}
		return num;
	}

	private int mth_58(ref int[] p_0, int p_1, int p_2)
	{
		int result;
		if (5u != 0)
		{
			result = 0;
		}
		if (mth_55(ref p_0, p_1, p_2) > 0 && mth_57(ref p_0, p_1, p_2) > mth_57(ref p_0, p_1 + 1, p_2))
		{
			int num = mth_57(ref p_0, p_1, p_2);
			if (6u != 0)
			{
				result = num;
			}
		}
		return result;
	}

	private int mth_59(ref int[] p_0, int p_1, int p_2)
	{
		int num;
		if (8u != 0)
		{
			num = 0;
		}
		int i;
		if (5u != 0)
		{
			i = p_1;
		}
		for (; i < p_2 && mth_52(ref p_0, i, p_2) == 1 && mth_58(ref p_0, i, p_2) < 2; i++)
		{
			int num2 = num + 1;
			if (8u != 0)
			{
				num = num2;
			}
		}
		return num;
	}

	private int mth_60(ref int[] p_0, int p_1, int p_2)
	{
		int num;
		if (6u != 0)
		{
			num = 0;
		}
		int i;
		if (2u != 0)
		{
			i = p_1;
		}
		for (; i < p_2 && mth_53(ref p_0, i, p_2) == 1 && mth_58(ref p_0, i, p_2) < 2; i++)
		{
			int num2 = num + 1;
			if (uint.MaxValue != 0)
			{
				num = num2;
			}
		}
		return num;
	}

	private int mth_61(ref int[] p_0, int p_1)
	{
		int result;
		if (true)
		{
			result = 0;
		}
		if (p_0[p_1] >= 128)
		{
			if (true)
			{
				result = 1;
			}
		}
		return result;
	}

	private int mth_62(ref int[] p_0, int p_1, byte[] p_2, int p_3)
	{
		int num;
		if (5u != 0)
		{
			num = 0;
		}
		int[] array = new int[6];
		int[] array2;
		if (7u != 0)
		{
			array2 = array;
		}
		int num2;
		if (2u != 0)
		{
			num2 = 0;
		}
		int num3;
		if (7u != 0)
		{
			num3 = 0;
		}
		int num4;
		if (3u != 0)
		{
			num4 = 0;
		}
		char c;
		if (5u != 0)
		{
			c = 'C';
		}
		int num5;
		if (uint.MaxValue != 0)
		{
			num5 = 0;
		}
		if (p_0[0] == 109)
		{
			p_2[num4] = 109;
			int num6 = num4 + 1;
			if (3u != 0)
			{
				num4 = num6;
			}
		}
		if (!fld_41)
		{
			p_2[num4] = 107;
			int num7 = num4 + 1;
			if (uint.MaxValue != 0)
			{
				num4 = num7;
			}
		}
		do
		{
			int num8;
			if (8u != 0)
			{
				num8 = 0;
			}
			if (num3 == p_1 - 2 && num5 != 0 && num5 != 100)
			{
				num3 += 2;
				num8 = 1;
			}
			if (num3 == p_1 - 1 && num5 == 100)
			{
				num3++;
				num8 = 1;
			}
			if (num8 != 1 && c == 'C' && num4 == 0 && p_1 > 9 && p_0[num3] == 91 && p_0[num3 + 1] == 41 && p_0[num3 + 2] == 62 && p_0[num3 + 3] == 30 && p_0[p_1 - 1] == 4)
			{
				p_2[num4] = 106;
				num4++;
				c = 'B';
				if (p_0[num3 + 6] == 29 && p_0[p_1 - 2] == 30)
				{
					if (p_0[num3 + 4] == 48 && p_0[num3 + 5] == 53)
					{
						p_2[num4] = 97;
						num4++;
						num3 += 7;
						num5 = 97;
						num8 = 1;
					}
					if (p_0[num3 + 4] == 48 && p_0[num3 + 5] == 54)
					{
						p_2[num4] = 98;
						num4++;
						num3 += 7;
						num5 = 98;
						num8 = 1;
					}
					if (p_0[num3 + 4] == 49 && p_0[num3 + 5] == 50)
					{
						p_2[num4] = 99;
						num4++;
						num3 += 7;
						num5 = 99;
						num8 = 1;
					}
				}
				if (num8 != 1)
				{
					p_2[num4] = 100;
					num4++;
					num3 += 4;
					num5 = 100;
					num8 = 1;
				}
			}
			if (num8 != 1 && c == 'C' && mth_56(ref p_0, num3, p_1) == 1)
			{
				p_2[num4] = 100;
				num4++;
				p_2[num4] = (byte)((p_0[num3 + 2] - 48) * 10 + (p_0[num3 + 3] - 48));
				num4++;
				p_2[num4] = (byte)((p_0[num3 + 4] - 48) * 10 + (p_0[num3 + 5] - 48));
				num4++;
				p_2[num4] = (byte)((p_0[num3 + 6] - 48) * 10 + (p_0[num3 + 7] - 48));
				num4++;
				num3 += 10;
				num8 = 1;
			}
			if (num8 != 1 && c == 'C' && (mth_54(ref p_0, num3, p_1) == 1 || (p_0[num3] == 107 && fld_41)))
			{
				if (p_0[num3] == 107)
				{
					p_2[num4] = 107;
					num3++;
				}
				else
				{
					p_2[num4] = (byte)((p_0[num3] - 48) * 10 + (p_0[num3 + 1] - 48));
					num3 += 2;
				}
				num4++;
				num8 = 1;
			}
			if (num8 != 1 && c == 'C' && mth_61(ref p_0, num3) == 1)
			{
				if (mth_55(ref p_0, num3 + 1, p_1) > 0)
				{
					if (p_0[num3] - 128 < 32)
					{
						p_2[num4] = 110;
						num4++;
						p_2[num4] = (byte)(p_0[num3] - 128 + 64);
						num4++;
					}
					else
					{
						p_2[num4] = 111;
						num4++;
						p_2[num4] = (byte)(p_0[num3] - 128 - 32);
						num4++;
					}
					num3++;
				}
				else
				{
					p_2[num4] = 112;
					num4++;
					c = 'X';
				}
				num8 = 1;
			}
			if (num8 != 1 && c == 'C')
			{
				int num9 = mth_59(ref p_0, num3, p_1);
				int num10 = mth_60(ref p_0, num3, p_1);
				if (num9 > num10)
				{
					p_2[num4] = 101;
					num4++;
					c = 'A';
				}
				else if (num10 <= 4)
				{
					p_2[num4] = (byte)(101 + num10);
					num4++;
					for (int i = 0; i < num10; i++)
					{
						p_2[num4] = (byte)(p_0[num3] - 32);
						num4++;
						num3++;
					}
				}
				else
				{
					p_2[num4] = 106;
					num4++;
					c = 'B';
				}
				num8 = 1;
			}
			if (num8 != 1 && c == 'B')
			{
				int num11 = mth_58(ref p_0, num3, p_1);
				if (num11 >= 2)
				{
					if (num11 <= 4)
					{
						p_2[num4] = (byte)(103 + (num11 - 2));
						num4++;
						for (int i = 0; i < num11; i++)
						{
							p_2[num4] = (byte)((p_0[num3] - 48) * 10 + (p_0[num3 + 1] - 48));
							num4++;
							num3 += 2;
						}
					}
					else
					{
						p_2[num4] = 106;
						num4++;
						c = 'C';
					}
					num8 = 1;
				}
			}
			if (num8 != 1 && c == 'B')
			{
				if (p_0[num3] == 107 && fld_41)
				{
					p_2[num4] = 107;
					num4++;
					num3++;
					num8 = 1;
				}
				else if (mth_53(ref p_0, num3, p_1) == 1)
				{
					if (p_0[num3] >= 32 && p_0[num3] <= 127)
					{
						p_2[num4] = (byte)(p_0[num3] - 32);
						num8 = 1;
					}
					else if (p_0[num3] == 13)
					{
						p_2[num4] = 96;
						num3++;
						num8 = 1;
					}
					else if (num3 != 0)
					{
						switch (p_0[num3])
						{
						case 9:
							p_2[num4] = 97;
							break;
						case 28:
							p_2[num4] = 98;
							break;
						case 29:
							p_2[num4] = 99;
							break;
						case 30:
							p_2[num4] = 100;
							break;
						}
						num8 = 1;
					}
					if (num8 == 1)
					{
						num4++;
						num3++;
					}
				}
			}
			if (num8 != 1 && c == 'B' && mth_61(ref p_0, num3) == 1)
			{
				if (mth_53(ref p_0, num3 + 1, p_1) == 1)
				{
					if (p_0[num3] - 128 < 32)
					{
						p_2[num4] = 110;
						num4++;
						p_2[num4] = (byte)(p_0[num3] - 128 + 64);
						num4++;
					}
					else
					{
						p_2[num4] = 111;
						num4++;
						p_2[num4] = (byte)(p_0[num3] - 128 - 32);
						num4++;
					}
					num3++;
				}
				else
				{
					p_2[num4] = 112;
					num4++;
					c = 'X';
				}
				num8 = 1;
			}
			if (num8 != 1 && c == 'B')
			{
				if (mth_59(ref p_0, num3, p_1) == 1)
				{
					p_2[num4] = 101;
					num4++;
					if (p_0[num3] < 32)
					{
						p_2[num4] = (byte)(p_0[num3] + 64);
					}
					else
					{
						p_2[num4] = (byte)(p_0[num3] - 32);
					}
					num4++;
					num3++;
				}
				else
				{
					p_2[num4] = 102;
					num4++;
					c = 'A';
				}
				num8 = 1;
			}
			if (num8 != 1 && c == 'A')
			{
				int num12 = mth_58(ref p_0, num3, p_1);
				if (num12 >= 2)
				{
					if (num12 <= 4)
					{
						p_2[num4] = (byte)(103 + (num12 - 2));
						num4++;
						for (int i = 0; i < num12; i++)
						{
							p_2[num4] = (byte)((p_0[num3] - 48) * 10 + (p_0[num3 + 1] - 48));
							num4++;
							num3 += 2;
						}
					}
					else
					{
						p_2[num4] = 106;
						num4++;
						c = 'C';
					}
					num8 = 1;
				}
			}
			if (num8 != 1 && c == 'A')
			{
				if (p_0[num3] == 107 && fld_41)
				{
					p_2[num4] = 107;
					num4++;
					num3++;
					num8 = 1;
				}
				else if (mth_52(ref p_0, num3, p_1) == 1)
				{
					if (p_0[num3] < 32)
					{
						p_2[num4] = (byte)(p_0[num3] + 64);
					}
					else
					{
						p_2[num4] = (byte)(p_0[num3] - 32);
					}
					num4++;
					num3++;
					num8 = 1;
				}
			}
			if (num8 != 1 && c == 'A' && mth_61(ref p_0, num3) == 1)
			{
				if (mth_52(ref p_0, num3 + 1, p_1) == 1)
				{
					if (p_0[num3] - 128 < 32)
					{
						p_2[num4] = 110;
						num4++;
						p_2[num4] = (byte)(p_0[num3] - 128 + 64);
						num4++;
					}
					else
					{
						p_2[num4] = 111;
						num4++;
						p_2[num4] = (byte)(p_0[num3] - 128 - 32);
						num4++;
					}
					num3++;
				}
				else
				{
					p_2[num4] = 112;
					num4++;
					c = 'X';
				}
				num8 = 1;
			}
			if (num8 != 1 && c == 'A')
			{
				int num13 = mth_60(ref p_0, num3, p_1);
				if (num13 <= 6)
				{
					p_2[num4] = (byte)(95 + num13);
					num4++;
					for (int i = 0; i < num13; i++)
					{
						p_2[num4] = (byte)(p_0[num3] - 32);
						num4++;
						num3++;
					}
				}
				else
				{
					p_2[num4] = 102;
					num4++;
					c = 'B';
				}
				num8 = 1;
			}
			if (num8 != 1 && c == 'X')
			{
				int num14 = mth_58(ref p_0, num3, p_1);
				if (num14 >= 2)
				{
					for (int i = 0; i < num + 1; i++)
					{
						array2[i] = num2 % 103;
						num2 /= 103;
					}
					for (int i = 0; i < num + 1; i++)
					{
						p_2[num4] = (byte)array2[num - i];
						num4++;
					}
					num2 = 0;
					num = 0;
					if (num14 <= 7)
					{
						p_2[num4] = (byte)(101 + num14);
						num4++;
						for (int i = 0; i < num14; i++)
						{
							p_2[num4] = (byte)((p_0[num3] - 48) * 10 + (p_0[num3 + 1] - 48));
							num4++;
							num3 += 2;
						}
					}
					else
					{
						p_2[num4] = 111;
						num4++;
						c = 'C';
					}
					num8 = 1;
				}
			}
			if (num8 != 1 && c == 'X' && (mth_61(ref p_0, num3) == 1 || mth_61(ref p_0, num3 + 1) == 1 || mth_61(ref p_0, num3 + 2) == 1 || mth_61(ref p_0, num3 + 3) == 1))
			{
				num2 *= 259;
				num2 += p_0[num3];
				num++;
				if (num == 5)
				{
					for (int i = 0; i < 6; i++)
					{
						array2[i] = num2 % 103;
						num2 /= 103;
					}
					for (int i = 0; i < 6; i++)
					{
						p_2[num4] = (byte)array2[5 - i];
						num4++;
					}
					num2 = 0;
					num = 0;
				}
				num3++;
				num8 = 1;
			}
			if (num8 != 1 && c == 'X')
			{
				for (int i = 0; i < num + 1; i++)
				{
					array2[i] = num2 % 103;
					num2 /= 103;
				}
				for (int i = 0; i < num + 1; i++)
				{
					p_2[num4] = (byte)array2[num - i];
					num4++;
				}
				num2 = 0;
				num = 0;
				if (mth_59(ref p_0, num3, p_1) > mth_60(ref p_0, num3, p_1))
				{
					p_2[num4] = 109;
					c = 'A';
				}
				else
				{
					p_2[num4] = 110;
					c = 'B';
				}
				num4++;
				num8 = 1;
			}
		}
		while (num3 < p_1);
		return num4;
	}

	private int mth_63(byte[] p_0, int p_1, ref List<byte> p_2)
	{
		int num;
		if (7u != 0)
		{
			num = 256;
		}
		byte b = p_0[0];
		byte b2;
		if (uint.MaxValue != 0)
		{
			b2 = b;
		}
		switch (b2)
		{
		case 0:
			p_2.Add(0);
			p_2.Add(0);
			break;
		case 1:
			p_2.Add(0);
			p_2.Add(1);
			break;
		case 2:
			p_2.Add(1);
			p_2.Add(0);
			break;
		case 3:
			p_2.Add(1);
			p_2.Add(1);
			break;
		}
		int i;
		if (3u != 0)
		{
			i = 1;
		}
		for (; i < p_1; i++)
		{
			for (int j = 0; j < 9; j++)
			{
				if ((fld_40[p_0[i]] & (num >> j)) != 0)
				{
					p_2.Add(1);
				}
				else
				{
					p_2.Add(0);
				}
			}
		}
		return p_2.Count;
	}

	private int mth_64(int p_0, int p_1, int p_2, int p_3)
	{
		int result;
		if (uint.MaxValue != 0)
		{
			result = 0;
		}
		if (p_0 == 0 && p_1 == 0)
		{
			if (8u != 0)
			{
				result = 1;
			}
		}
		if (p_3 % 2 != 0)
		{
			if ((p_0 == p_2 - 2 && p_1 == 0) || (p_0 == p_2 - 1 && p_1 == 1))
			{
				if (8u != 0)
				{
					result = 1;
				}
			}
		}
		else if (p_0 == p_2 - 1 && p_1 == 0)
		{
			result = 1;
		}
		if (p_3 % 2 != 0)
		{
			if (p_0 == 0 && p_1 == p_3 - 1)
			{
				result = 1;
			}
		}
		else if ((p_0 == 0 && p_1 == p_3 - 2) || (p_0 == 1 && p_1 == p_3 - 1))
		{
			result = 1;
		}
		if ((p_0 == p_2 - 2 && p_1 == p_3 - 1) || (p_0 == p_2 - 1 && p_1 == p_3 - 2))
		{
			result = 1;
		}
		return result;
	}

	private void mth_65(ref List<byte> p_0, int p_1, int p_2, ref List<byte> p_3)
	{
		int num;
		if (2u != 0)
		{
			num = 0;
		}
		if (p_2 % 2 != 0)
		{
			int num2;
			if (true)
			{
				num2 = 0;
			}
			while (num2 < p_2)
			{
				int num3;
				if (6u != 0)
				{
					num3 = 0;
				}
				while (num3 < p_1)
				{
					if ((num3 + num2) % 2 == 0)
					{
						if (mth_64(num3, num2, p_1, p_2) == 1)
						{
							p_3[num2 * p_1 + num3] = byte.MaxValue;
						}
						else
						{
							p_3[(p_2 - num2 - 1) * p_1 + num3] = p_0[num];
							int num4 = num + 1;
							if (5u != 0)
							{
								num = num4;
							}
						}
					}
					else
					{
						p_3[(p_2 - num2 - 1) * p_1 + num3] = 254;
					}
					int num5 = num3 + 1;
					if (8u != 0)
					{
						num3 = num5;
					}
				}
				int num6 = num2 + 1;
				if (true)
				{
					num2 = num6;
				}
			}
			p_3[p_1 - 2] = p_0[num];
			int num7 = num + 1;
			if (6u != 0)
			{
				num = num7;
			}
			p_3[p_2 * p_1 - 2] = p_0[num];
			int num8 = num + 1;
			if (0 == 0)
			{
				num = num8;
			}
			p_3[p_1 * 2 - 1] = p_0[num];
			int num9 = num + 1;
			if (8u != 0)
			{
				num = num9;
			}
			p_3[(p_2 - 1) * p_1 - 1] = p_0[num];
			int num10 = num + 1;
			if (true)
			{
				num = num10;
			}
			p_3[0] = p_0[num];
			num++;
			p_3[(p_2 - 1) * p_1] = p_0[num];
			return;
		}
		for (int num3 = 0; num3 < p_1; num3++)
		{
			for (int num2 = 0; num2 < p_2; num2++)
			{
				if ((num3 + num2) % 2 == 0)
				{
					if (mth_64(num3, num2, p_1, p_2) == 1)
					{
						p_3[num2 * p_1 + num3] = byte.MaxValue;
						continue;
					}
					p_3[num2 * p_1 + num3] = p_0[num];
					num++;
				}
				else
				{
					p_3[num2 * p_1 + num3] = 254;
				}
			}
		}
		p_3[(p_2 - 1) * p_1 - 1] = p_0[num];
		num++;
		p_3[(p_2 - 2) * p_1] = p_0[num];
		num++;
		p_3[p_2 * p_1 - 2] = p_0[num];
		num++;
		p_3[(p_2 - 1) * p_1 + 1] = p_0[num];
		num++;
		p_3[p_1 - 1] = p_0[num];
		num++;
		p_3[0] = p_0[num];
	}

	private bool mth_66(string p_0)
	{
		_ = 0;
		if (7 == 0)
		{
		}
		if (p_0 != null)
		{
			_ = 6;
			if (3 == 0)
			{
			}
			if (p_0.Length != 0)
			{
				_ = 5;
				if (8 == 0)
				{
				}
				return mth_67(p_0[0]);
			}
		}
		return false;
	}

	private bool mth_67(char p_0)
	{
		_ = -1;
		if (5 == 0)
		{
		}
		char c = p_0;
		_ = 7;
		if (3 == 0)
		{
		}
		return mth_68((byte)c);
	}

	private bool mth_68(byte p_0)
	{
		byte b = p_0;
		_ = 8;
		if (4 == 0)
		{
		}
		if (b >= 48)
		{
			byte b2 = p_0;
			_ = 8;
			if (4 == 0)
			{
			}
			return b2 <= 57;
		}
		return false;
	}

	public override bool mth_1251()
	{
		return true;
	}
}
