using System.Runtime.CompilerServices;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T133 : T172
{
	private static string fld_972;

	protected internal bool fld_973;

	protected int[] fld_974;

	protected int[] fld_975;

	protected int[] fld_976;

	protected int[] fld_977;

	protected int[] fld_978;

	protected int[] fld_979;

	protected int[] fld_980;

	protected int[] fld_981;

	protected int[] fld_982;

	protected int[] fld_983;

	protected int[] fld_984;

	protected int[] fld_985;

	protected string[] fld_986;

	protected int[,] fld_987;

	protected string fld_988;

	protected string fld_989;

	protected string fld_990;

	protected string fld_991;

	protected string fld_992;

	protected string fld_993;

	protected internal short fld_994;

	protected string fld_995;

	private bool fld_996;

	public T133()
	{
		int[] array = new int[5];
		if (uint.MaxValue != 0)
		{
			__RvaInit.Load(array, "00000000A1000000C1030000DF0700009B0A0000");
		}
		if (8u != 0)
		{
			fld_974 = array;
		}
		int[] array2 = new int[5];
		if (3u != 0)
		{
			__RvaInit.Load(array2, "010000000A00000022000000460000007E000000");
		}
		if (8u != 0)
		{
			fld_975 = array2;
		}
		int[] array3 = new int[5];
		if (7u != 0)
		{
			__RvaInit.Load(array3, "0C0000000A000000080000000600000004000000");
		}
		fld_976 = array3;
		fld_977 = new int[5] { 4, 6, 8, 10, 12 };
		fld_978 = new int[5] { 8, 6, 4, 3, 1 };
		fld_979 = new int[5] { 1, 3, 5, 6, 8 };
		fld_980 = new int[4] { 0, 336, 1036, 1516 };
		fld_981 = new int[4] { 4, 20, 48, 81 };
		fld_982 = new int[4] { 5, 7, 9, 11 };
		fld_983 = new int[4] { 10, 8, 6, 4 };
		fld_984 = new int[4] { 2, 4, 6, 8 };
		fld_985 = new int[4] { 7, 5, 3, 1 };
		fld_986 = new string[9] { "38211", "35511", "33711", "31911", "27411", "25611", "23811", "15711", "13911" };
		fld_987 = new int[4, 8]
		{
			{ 1, 3, 9, 27, 2, 6, 18, 54 },
			{ 4, 12, 36, 29, 8, 24, 72, 58 },
			{ 16, 48, 65, 37, 32, 17, 51, 74 },
			{ 64, 34, 23, 69, 49, 68, 46, 59 }
		};
		fld_988 = string.Empty;
		fld_989 = string.Empty;
		fld_990 = string.Empty;
		fld_991 = string.Empty;
		fld_992 = string.Empty;
		fld_993 = string.Empty;
		fld_995 = string.Empty;
	}

	static T133()
	{
		if (true)
		{
			fld_972 = "^\\d{1,13}$";
		}
	}

	protected virtual short mth_130()
	{
		return 4;
	}

	public override bool mth_1251()
	{
		_ = 3;
		if (7 == 0)
		{
		}
		return fld_994 > 0;
	}

	public bool mth_568()
	{
		_ = 4;
		if (6 == 0)
		{
		}
		return fld_996;
	}

	public void mth_569(bool p_0)
	{
		bool flag = p_0;
		if (6u != 0)
		{
			fld_996 = flag;
		}
	}

	protected virtual int mth_570()
	{
		return 4;
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		string[] array = mth_1189().Split('|');
		string[] array2;
		if (3u != 0)
		{
			array2 = array;
		}
		string p_ = array2[0];
		if (7u != 0)
		{
			base.mth_1190(p_);
		}
		string obj = ((array2.Length > 1) ? array2[1] : string.Empty);
		if (5u != 0)
		{
			fld_995 = obj;
		}
		if (!T172.mth_1250(mth_1189(), fld_972))
		{
			throw new BarcodeException(11000);
		}
		if (fld_995.Length > 0)
		{
			if (mth_568())
			{
				T11.mth_115(fld_995);
			}
			else if (!T11.mth_83(fld_995))
			{
				throw new BarcodeException(11001);
			}
		}
		else
		{
			fld_994 = 0;
		}
		base.mth_1226();
		mth_572();
	}

	protected virtual void mth_572()
	{
		bool flag = fld_994 > 0;
		if (uint.MaxValue != 0)
		{
			fld_973 = flag;
		}
		string text2;
		if (fld_973)
		{
			string text = "1" + mth_1189().PadLeft(13, '0');
			if (6u != 0)
			{
				text2 = text;
			}
		}
		else
		{
			string text3 = mth_1189().PadLeft(13, '0');
			if (2u != 0)
			{
				text2 = text3;
			}
		}
		long num = long.Parse(text2);
		long p_;
		if (8u != 0)
		{
			p_ = num;
		}
		string text4 = mth_132(p_);
		string text5 = default;
		if (0 == 0)
		{
			text5 = text4;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (8u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		bool flag2;
		if (2u != 0)
		{
			flag2 = false;
		}
		int length = text5.Length;
		int num2;
		if (2u != 0)
		{
			num2 = length;
		}
		double p_2 = 0.0 - mth_1193();
		if (4u != 0)
		{
			mth_1214(p_2);
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		for (; i < num2; i++)
		{
			if (mth_1221() == 0.0)
			{
				mth_1229(text5.Substring(i, 1), flag2 ? "b" : "x");
			}
			else
			{
				if (flag2)
				{
					fld_1299.mth_485().Add(new T152(mth_1213(), 0.0, (double)((byte)text5[i] - 48) * mth_1193() + mth_1221(), mth_1191()));
				}
				mth_1214(mth_1213() + (double)((byte)text5[i] - 48) * mth_1193());
			}
			stringBuilder2.Append(flag2 ? "1".PadRight((byte)text5[i] - 48, '1') : "0".PadRight((byte)text5[i] - 48, '0'));
			flag2 = !flag2;
		}
		if (mth_1201())
		{
			int startIndex = 0;
			if (text2.Length == 14)
			{
				startIndex = 1;
			}
			string text6 = text2.Substring(startIndex, 13);
			mth_1186("(01)" + text6 + T172.mth_1242(text6));
		}
		if (fld_994 <= 0)
		{
			return;
		}
		T172 t = null;
		if (fld_994 == 1)
		{
			try
			{
				t = new T174();
				((T174)t).fld_1311 = mth_130();
				t.mth_1190(fld_995);
				t.mth_1194(mth_1193());
				t.mth_1196(mth_1195());
				t.mth_1226();
				if (t.mth_1225().Count > 0)
				{
					foreach (object key in t.mth_1225().Keys)
					{
						mth_1225().Add(key, t.mth_1225()[key]);
					}
				}
			}
			catch
			{
				fld_994 = 2;
			}
		}
		if (fld_994 == 2)
		{
			t = new T198();
			((T198)t).fld_1400 = mth_130();
			t.mth_1190(fld_995);
			t.mth_1194(mth_1193());
			t.mth_1196(mth_1195());
			t.mth_1226();
			if (t.mth_1225().Count > 0)
			{
				foreach (object key2 in t.mth_1225().Keys)
				{
					mth_1225().Add(key2, t.mth_1225()[key2]);
				}
			}
		}
		if (t.mth_1224().mth_485().Count <= 0)
		{
			return;
		}
		T119 t2 = new T119();
		t2.mth_485().AddRange(mth_1224().mth_485());
		mth_1224().mth_485().Clear();
		T123 t3 = t.mth_1224().mth_486();
		T123 t4 = t2.mth_486();
		double num3 = 0.0;
		double num4 = 0.0;
		if (!(t4.mth_512() > t3.mth_512()))
		{
			num3 = ((!(t4.mth_512() < t3.mth_512())) ? mth_1193() : (t3.mth_512() - t4.mth_512() + mth_1193()));
		}
		else
		{
			num4 = t4.mth_512() - t3.mth_512() - mth_1193();
		}
		double num5 = t3.mth_514();
		if (num4 != 0.0)
		{
			for (int j = 0; j < t.mth_1224().mth_485().Count; j++)
			{
				T152 value = t.mth_1224().mth_485()[j];
				value.mth_1009(value.mth_1008() + num4);
				t.mth_1224().mth_485()[j] = value;
			}
		}
		mth_1224().mth_485().AddRange(t.mth_1224().mth_485());
		for (int k = 0; k < t2.mth_485().Count; k++)
		{
			T152 value = t2.mth_485()[k];
			value.mth_1009(value.mth_1008() + num3);
			value.mth_1011(value.mth_1010() + (num5 + mth_1193()));
			t2.mth_485()[k] = value;
		}
		mth_1224().mth_485().AddRange(t2.mth_485());
		double num6 = num3 + 3.0 * mth_1193();
		for (int l = 4; l < stringBuilder2.Length - 4; l++)
		{
			if (mth_130() == 3)
			{
				if (stringBuilder2[l] == '0')
				{
					mth_1224().mth_485().Add(new T152(num6, num5, mth_1193(), mth_1193(), _0006: true));
				}
			}
			else if (mth_130() == 4)
			{
				if (l <= 17 && stringBuilder2[l] == '0')
				{
					mth_1224().mth_485().Add(new T152(num6, num5, mth_1193(), mth_1193(), _0006: true));
				}
				else if (l > 17 && l <= 32)
				{
					if (stringBuilder2[l] == '0' && stringBuilder2[l - 1] == '1')
					{
						flag2 = true;
					}
					if ((stringBuilder2[l] == '0') & flag2)
					{
						mth_1224().mth_485().Add(new T152(num6, num5, mth_1193(), mth_1193(), _0006: true));
					}
					if (stringBuilder2[l] == '0')
					{
						flag2 = !flag2;
					}
				}
				else if (l > 32 && l <= 64 && stringBuilder2[l] == '0')
				{
					mth_1224().mth_485().Add(new T152(num6, num5, mth_1193(), mth_1193(), _0006: true));
				}
				else if (l > 64 && l <= 77)
				{
					if (stringBuilder2[l] == '0' && stringBuilder2[l - 1] == '1')
					{
						flag2 = true;
					}
					if ((stringBuilder2[l] == '0') & flag2)
					{
						mth_1224().mth_485().Add(new T152(num6, num5, mth_1193(), mth_1193(), _0006: true));
					}
					if (stringBuilder2[l] == '0')
					{
						flag2 = !flag2;
					}
				}
				else if (l > 77 && stringBuilder2[l] == '0')
				{
					mth_1224().mth_485().Add(new T152(num6, num5, mth_1193(), mth_1193(), _0006: true));
				}
			}
			num6 += mth_1193();
		}
	}

	protected virtual string mth_132(long p_0)
	{
		long num = p_0 / 4537077;
		long num2 = p_0 % 4537077;
		long num3;
		if (8u != 0)
		{
			num3 = num2;
		}
		int num4 = (int)(num / 1597);
		int num5;
		if (true)
		{
			num5 = num4;
		}
		int num6 = (int)(num % 1597);
		int num7;
		if (8u != 0)
		{
			num7 = num6;
		}
		int num8 = (int)(num3 / 1597);
		int num9;
		if (8u != 0)
		{
			num9 = num8;
		}
		int num10 = (int)(num3 % 1597);
		int num11 = default;
		if (0 == 0)
		{
			num11 = num10;
		}
		int num12 = mth_573(num5);
		int num13;
		if (6u != 0)
		{
			num13 = num12;
		}
		int num14 = mth_574(num7);
		int num15;
		if (7u != 0)
		{
			num15 = num14;
		}
		int num16 = mth_573(num9);
		int num17;
		if (true)
		{
			num17 = num16;
		}
		int num18 = mth_574(num11);
		int num19;
		if (3u != 0)
		{
			num19 = num18;
		}
		if (num13 == -1 || num15 == -1 || num17 == -1 || num19 == -1)
		{
			throw new BarcodeException(11000);
		}
		int p_1 = (num5 - fld_974[num13]) / fld_975[num13];
		int p_2 = (num5 - fld_974[num13]) % fld_975[num13];
		int p_3 = (num9 - fld_974[num17]) / fld_975[num17];
		int p_4 = (num9 - fld_974[num17]) % fld_975[num17];
		int p_5 = (num7 - fld_980[num15]) / fld_981[num15];
		int p_6 = (num7 - fld_980[num15]) % fld_981[num15];
		int p_7 = (num11 - fld_980[num19]) / fld_981[num19];
		int p_8 = (num11 - fld_980[num19]) % fld_981[num19];
		fld_988 = mth_577(1, num13, p_1, p_2);
		fld_989 = mth_577(2, num15, p_6, p_5);
		fld_990 = mth_577(3, num17, p_3, p_4);
		fld_991 = mth_577(4, num19, p_8, p_7);
		int num20 = mth_135(new string[4] { fld_988, fld_989, fld_990, fld_991 });
		if (num20 >= 8)
		{
			num20++;
		}
		if (num20 >= 72)
		{
			num20++;
		}
		int num21 = num20 / 9;
		int num22 = num20 % 9;
		fld_992 = fld_986[num21];
		fld_993 = fld_986[num22];
		StringBuilder stringBuilder = new StringBuilder("11");
		stringBuilder.Append(fld_988);
		stringBuilder.Append(fld_992);
		stringBuilder.Append(T110.mth_450(fld_989));
		stringBuilder.Append(fld_991);
		stringBuilder.Append(T110.mth_450(fld_993));
		stringBuilder.Append(T110.mth_450(fld_990));
		stringBuilder.Append("11");
		return stringBuilder.ToString();
	}

	protected int mth_573(int p_0)
	{
		_ = 2;
		if (5 == 0)
		{
		}
		if (p_0 >= 0)
		{
			_ = -1;
			if (6 == 0)
			{
			}
			if (p_0 <= 160)
			{
				return 0;
			}
		}
		_ = 8;
		if (2 == 0)
		{
		}
		if (p_0 >= 161 && p_0 <= 960)
		{
			return 1;
		}
		if (p_0 >= 961 && p_0 <= 2014)
		{
			return 2;
		}
		if (p_0 >= 2015 && p_0 <= 2714)
		{
			return 3;
		}
		if (p_0 >= 2715 && p_0 <= 2840)
		{
			return 4;
		}
		return -1;
	}

	protected int mth_574(int p_0)
	{
		_ = 5;
		if (1 == 0)
		{
		}
		if (p_0 >= 0)
		{
			_ = 5;
			if (8 == 0)
			{
			}
			if (p_0 <= 335)
			{
				return 0;
			}
		}
		_ = 4;
		if (2 == 0)
		{
		}
		if (p_0 >= 336 && p_0 <= 1035)
		{
			return 1;
		}
		if (p_0 >= 1036 && p_0 <= 1515)
		{
			return 2;
		}
		if (p_0 >= 1516 && p_0 <= 1596)
		{
			return 3;
		}
		return -1;
	}

	protected int mth_575(int p_0, int p_1)
	{
		int num = default;
		int num3;
		if (p_0 - p_1 > p_1)
		{
			if (2u != 0)
			{
				num = p_1;
			}
			int num2 = p_0 - p_1;
			if (3u != 0)
			{
				num3 = num2;
			}
		}
		else
		{
			int num4 = p_0 - p_1;
			if (0 == 0)
			{
				num = num4;
			}
			num3 = p_1;
		}
		int num5 = 1;
		int i = 1;
		for (int num6 = p_0; num6 > num3; num6--)
		{
			num5 *= num6;
			if (i <= num)
			{
				num5 /= i;
				i++;
			}
		}
		for (; i <= num; i++)
		{
			num5 /= i;
		}
		return num5;
	}

	protected int[] mth_576(int p_0, int p_1, int p_2, int p_3)
	{
		int num = mth_570();
		int num2;
		if (true)
		{
			num2 = num;
		}
		int[] array = new int[num2];
		int[] array2;
		if (7u != 0)
		{
			array2 = array;
		}
		int num3;
		if (3u != 0)
		{
			num3 = 0;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		int num4 = default;
		for (; i < num2 - 1; i++)
		{
			if (0 == 0)
			{
				num4 = 1;
			}
			num3 |= 1 << i;
			int num5;
			while (true)
			{
				num5 = mth_575(p_1 - num4 - 1, num2 - i - 2);
				if (p_3 == 0 && num3 == 0 && p_1 - num4 - (num2 - i - 1) >= num2 - i - 1)
				{
					num5 -= mth_575(p_1 - num4 - (num2 - i), num2 - i - 2);
				}
				if (num2 - i - 1 > 1)
				{
					int num6 = 0;
					for (int num7 = p_1 - num4 - (num2 - i - 2); num7 > p_2; num7--)
					{
						num6 += mth_575(p_1 - num4 - num7 - 1, num2 - i - 3);
					}
					num5 -= num6 * (num2 - 1 - i);
				}
				else if (p_1 - num4 > p_2)
				{
					num5--;
				}
				p_0 -= num5;
				if (p_0 < 0)
				{
					break;
				}
				num4++;
				num3 &= ~(1 << i);
			}
			p_0 += num5;
			p_1 -= num4;
			array2[i] = num4;
		}
		array2[i] = p_1;
		return array2;
	}

	protected virtual string mth_577(int p_0, int p_1, int p_2, int p_3)
	{
		int[] array2;
		int[] array4;
		if (p_0 == 1 || p_0 == 3)
		{
			int[] array = mth_576(p_2, fld_976[p_1], fld_978[p_1], 1);
			if (3u != 0)
			{
				array2 = array;
			}
			int[] array3 = mth_576(p_3, fld_977[p_1], fld_979[p_1], 0);
			if (8u != 0)
			{
				array4 = array3;
			}
		}
		else
		{
			int[] array5 = mth_576(p_2, fld_982[p_1], fld_984[p_1], 0);
			if (2u != 0)
			{
				array2 = array5;
			}
			array4 = mth_576(p_3, fld_983[p_1], fld_985[p_1], 1);
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array2.Length; i++)
		{
			stringBuilder.Append(array2[i].ToString());
			stringBuilder.Append(array4[i].ToString());
		}
		return stringBuilder.ToString();
	}

	protected virtual int mth_135(string[] p_0)
	{
		int num;
		if (6u != 0)
		{
			num = 0;
		}
		int i;
		if (8u != 0)
		{
			i = 0;
		}
		for (; i < 4; i++)
		{
			int j;
			if (true)
			{
				j = 0;
			}
			for (; j < 8; j++)
			{
				num += mth_578(p_0[i][j]) * fld_987[i, j];
			}
		}
		return num % 79;
	}

	protected int mth_578(char p_0)
	{
		char c = p_0;
		_ = 3;
		if (6 == 0)
		{
		}
		return c - 48;
	}

	protected string mth_579(string p_0, bool p_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (6u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int length = p_0.Length;
		int num;
		if (uint.MaxValue != 0)
		{
			num = length;
		}
		bool flag = p_1;
		bool flag2;
		if (3u != 0)
		{
			flag2 = flag;
		}
		for (int i = 0; i < num; i++)
		{
			if (flag2)
			{
				stringBuilder2.Append("1".PadRight(mth_578(p_0[i]), '1'));
			}
			else
			{
				stringBuilder2.Append("0".PadRight(mth_578(p_0[i]), '0'));
			}
			flag2 = !flag2;
		}
		return stringBuilder2.ToString();
	}
}
