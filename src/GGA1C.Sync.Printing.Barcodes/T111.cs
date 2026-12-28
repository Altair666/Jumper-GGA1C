using System;
using System.Text;

internal class T111 : T133
{
	public T111()
	{
		_ = 3;
		if (5 == 0)
		{
		}
	}

	protected override short mth_130()
	{
		return 2;
	}

	protected override void mth_572()
	{
		bool flag = fld_994 > 0;
		if (3u != 0)
		{
			fld_973 = flag;
		}
		string text2 = default;
		if (fld_973)
		{
			string text = "1" + mth_1189().PadLeft(13, '0');
			if (0 == 0)
			{
				text2 = text;
			}
		}
		else
		{
			string text3 = mth_1189().PadLeft(13, '0');
			if (6u != 0)
			{
				text2 = text3;
			}
		}
		long num = long.Parse(text2);
		long p_;
		if (true)
		{
			p_ = num;
		}
		string text4 = mth_132(p_);
		string text5;
		if (3u != 0)
		{
			text5 = text4;
		}
		int num2 = text5.Length / 2;
		int num3;
		if (8u != 0)
		{
			num3 = num2;
		}
		string text6 = text5.Substring(0, num3) + "11";
		string text7 = default;
		if (0 == 0)
		{
			text7 = text6;
		}
		string text8 = "11" + text5.Substring(num3);
		string text9;
		if (2u != 0)
		{
			text9 = text8;
		}
		string text10 = mth_579(text5.Substring(0, num3) + "11", p_1: false);
		string text11;
		if (6u != 0)
		{
			text11 = text10;
		}
		string text12 = mth_579("11" + text5.Substring(num3), p_1: true);
		string text13;
		if (4u != 0)
		{
			text13 = text12;
		}
		StringBuilder stringBuilder = new StringBuilder();
		num3 = text11.Length;
		stringBuilder.Append('0');
		for (int i = 1; i < num3; i++)
		{
			if (text11[i] == text13[i])
			{
				stringBuilder.Append((text11[i] == '1') ? '0' : '1');
			}
			else
			{
				stringBuilder.Append((stringBuilder[i - 1] == '1') ? '0' : '1');
			}
		}
		for (int j = 0; j < 4; j++)
		{
			stringBuilder[j] = '0';
			stringBuilder[num3 - (j + 1)] = '0';
		}
		stringBuilder.ToString();
		double num4 = mth_1193();
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag2 = true;
		mth_1214(mth_1193());
		for (int k = 1; k < text7.Length; k++)
		{
			mth_1228(flag2, mth_1193() * (double)((byte)text7[k] - 48), mth_1191(), 0.0);
			stringBuilder2.Append(flag2 ? "1".PadRight((byte)text5[k] - 48, '1') : "0".PadRight((byte)text5[k] - 48, '0'));
			flag2 = !flag2;
		}
		string text14 = mth_458(p_0: true, text11);
		mth_1214(0.0);
		for (int l = 0; l < num3; l++)
		{
			if (mth_1221() == 0.0)
			{
				mth_1228(text14[l] == '1', mth_1193(), num4, mth_1191());
				continue;
			}
			if (text14[l] == '1')
			{
				if (l < num3 - 1 && text14[l + 1] == '1')
				{
					fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() - mth_1221(), mth_1193(), mth_1193() + mth_1221()));
				}
				else
				{
					fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() - mth_1221(), mth_1193() + mth_1221(), mth_1193() + mth_1221()));
				}
			}
			mth_1214(mth_1213() + mth_1193());
		}
		mth_1214(mth_1193() * 4.0);
		flag2 = false;
		StringBuilder stringBuilder3 = new StringBuilder("00000");
		for (int m = 4; m < num3 - 4; m++)
		{
			if (mth_1221() == 0.0)
			{
				mth_1228(flag2, mth_1193(), num4, mth_1191() + num4);
			}
			else
			{
				if (flag2)
				{
					if (text14[m] == '1')
					{
						fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() + num4, mth_1193() + mth_1221(), mth_1193()));
					}
					else
					{
						fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() + num4 - mth_1221(), mth_1193() + mth_1221(), mth_1193() + mth_1221()));
					}
				}
				mth_1214(mth_1213() + mth_1193());
			}
			flag2 = !flag2;
			stringBuilder3.Append(flag2 ? "1" : "0");
		}
		stringBuilder3.Append("0000");
		string text15 = mth_458(p_0: false, text13);
		mth_1214(0.0);
		for (int n = 0; n < num3; n++)
		{
			if (mth_1221() == 0.0)
			{
				mth_1228(text15[n] == '1', mth_1193(), num4, mth_1191() + num4 * 2.0);
				continue;
			}
			if (text15[n] == '1')
			{
				if (stringBuilder3[n] == '1')
				{
					if (n < num3 - 1 && text15[n + 1] == '1')
					{
						if (stringBuilder3[n + 1] == '1')
						{
							fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() + num4 * 2.0, mth_1193(), mth_1193()));
						}
						else
						{
							fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() + num4 * 2.0, mth_1193() + mth_1221(), mth_1193()));
							fld_1299.mth_485().Add(new T152(mth_1213() + mth_1193() + mth_1221(), mth_1191() + num4 * 2.0 - mth_1221(), Math.Abs(mth_1221()), mth_1193() + mth_1221()));
						}
					}
					else
					{
						fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() + num4 * 2.0, mth_1193() + mth_1221(), mth_1193()));
					}
				}
				else if (n < num3 - 1 && text15[n + 1] == '1')
				{
					fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() + num4 * 2.0 - mth_1221(), mth_1193(), mth_1193() + mth_1221()));
				}
				else
				{
					fld_1299.mth_485().Add(new T152(mth_1213(), mth_1191() + num4 * 2.0 - mth_1221(), mth_1193() + mth_1221(), mth_1193() + mth_1221()));
				}
			}
			mth_1214(mth_1213() + mth_1193());
		}
		mth_1214(0.0);
		flag2 = true;
		for (int num5 = 0; num5 < text9.Length; num5++)
		{
			mth_1228(flag2, mth_1193() * (double)((byte)text9[num5] - 48), mth_1191(), num4 * 3.0 + mth_1191());
			flag2 = !flag2;
		}
		if (mth_1201())
		{
			int startIndex = 0;
			if (text2.Length == 14)
			{
				startIndex = 1;
			}
			string text16 = text2.Substring(startIndex, 13);
			mth_1186("(01)" + text16 + T172.mth_1242(text16));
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
		t2.mth_486();
		double num6 = mth_1193();
		double num7 = t3.mth_514();
		for (int num8 = 0; num8 < t.mth_1224().mth_485().Count; num8++)
		{
			T152 value = t.mth_1224().mth_485()[num8];
			value.mth_1009(value.mth_1008() + num6);
			t.mth_1224().mth_485()[num8] = value;
		}
		mth_1224().mth_485().AddRange(t.mth_1224().mth_485());
		for (int num9 = 0; num9 < t2.mth_485().Count; num9++)
		{
			T152 value = t2.mth_485()[num9];
			value.mth_1011(value.mth_1010() + (num7 + mth_1193()));
			t2.mth_485()[num9] = value;
		}
		mth_1224().mth_485().AddRange(t2.mth_485());
		double num10 = 5.0 * mth_1193();
		for (int num11 = 4; num11 < stringBuilder2.Length - 4; num11++)
		{
			if (num11 <= 17 && stringBuilder2[num11] == '0')
			{
				mth_1224().mth_485().Add(new T152(num10, num7, mth_1193(), mth_1193(), _0006: true));
			}
			else if (num11 > 17 && num11 <= 32)
			{
				if (stringBuilder2[num11] == '0' && stringBuilder2[num11 - 1] == '1')
				{
					flag2 = true;
				}
				if ((stringBuilder2[num11] == '0') & flag2)
				{
					mth_1224().mth_485().Add(new T152(num10, num7, mth_1193(), mth_1193(), _0006: true));
				}
				if (stringBuilder2[num11] == '0')
				{
					flag2 = !flag2;
				}
			}
			else if (num11 > 32 && stringBuilder2[num11] == '0')
			{
				mth_1224().mth_485().Add(new T152(num10, num7, mth_1193(), mth_1193(), _0006: true));
			}
			num10 += mth_1193();
		}
	}

	private string mth_458(bool p_0, string p_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = default;
		if (0 == 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int length = p_1.Length;
		int num;
		if (uint.MaxValue != 0)
		{
			num = length;
		}
		int num2 = (p_0 ? 18 : 19);
		int num3;
		if (5u != 0)
		{
			num3 = num2;
		}
		int num4 = (p_0 ? 30 : 31);
		bool flag = true;
		for (int i = 0; i < num; i++)
		{
			if (i < num3 || i > num4)
			{
				stringBuilder2.Append((p_1[i] == '1') ? '0' : '1');
			}
			else if (p_1[i] == '1')
			{
				stringBuilder2.Append('0');
				flag = true;
			}
			else
			{
				stringBuilder2.Append(flag ? '1' : '0');
				flag = !flag;
			}
		}
		for (int j = 0; j < 4; j++)
		{
			stringBuilder2[j] = '0';
			stringBuilder2[num - (j + 1)] = '0';
		}
		return stringBuilder2.ToString();
	}
}
