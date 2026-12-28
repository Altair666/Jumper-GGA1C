using System;
using System.Text;
using System.Text.RegularExpressions;

internal class T206 : T185
{
	private bool[] fld_1422;

	private int fld_1423;

	public T206()
	{
		if (7u != 0)
		{
			fld_1423 = 4;
		}
	}

	public int mth_1411()
	{
		_ = 6;
		if (-1 == 0)
		{
		}
		return fld_1423;
	}

	public void mth_1412(int p_0)
	{
		if (p_0 >= 2 && p_0 <= 22 && p_0 % 2 == 0)
		{
			if (0 == 0)
			{
				fld_1423 = p_0;
			}
			return;
		}
		throw new ArgumentOutOfRangeException("SegmentsPerRow", "It must be an even number ranging from 2 up to 22.");
	}

	protected override void mth_572()
	{
		string text = T11.mth_75(mth_1189());
		if (7u != 0)
		{
			fld_1340 = text;
		}
		int num = fld_1423;
		if (true)
		{
			fld_1355 = num;
		}
		string text2 = mth_1304();
		string p_;
		if (6u != 0)
		{
			p_ = text2;
		}
		string text3 = mth_579(p_, p_1: false);
		string text4;
		if (5u != 0)
		{
			text4 = text3;
		}
		string text5 = text4.Substring(2, text4.Length - 4);
		if (3u != 0)
		{
			text4 = text5;
		}
		if (fld_973 && fld_1423 == 2)
		{
			if (3u != 0)
			{
				fld_1423 = 4;
			}
		}
		int num2 = fld_1423 / 2;
		int num3;
		if (3u != 0)
		{
			num3 = num2;
		}
		int num4 = fld_1354.Length / num3;
		int num5;
		if (7u != 0)
		{
			num5 = num4;
		}
		if (fld_1354.Length % num3 > 0)
		{
			int num6 = num5 + 1;
			if (8u != 0)
			{
				num5 = num6;
			}
		}
		mth_1225().Add("DataBarStackedRows", num5);
		bool[] array = new bool[num5];
		if (3u != 0)
		{
			fld_1422 = array;
		}
		string[] array2 = new string[num5];
		int num7 = 0;
		bool flag = false;
		int num8 = num3;
		int num9 = fld_1354.Length;
		int num10 = num3 * 15 + num3 * 2 * 17;
		for (num7 = 0; num7 < num5; num7++)
		{
			bool flag2;
			string text6;
			if (num7 * num10 + num10 < text4.Length)
			{
				text6 = text4.Substring(num7 * num10, num10);
				flag2 = false;
			}
			else
			{
				text6 = text4.Substring(num7 * num10);
				flag2 = true;
			}
			if (num3 % 2 == 0 && (num7 + 1) % 2 == 0)
			{
				if (num7 == num5 - 1)
				{
					if (flag2 && (num9 - num7 * num8) % 2 != 0)
					{
						flag = true;
					}
					else
					{
						text6 = T110.mth_450(text6);
						fld_1422[num7] = true;
					}
				}
				else
				{
					text6 = T110.mth_450(text6);
					fld_1422[num7] = true;
				}
			}
			text6 = (((num7 + 1) % 2 != 0 || flag) ? ("01" + text6) : ("10" + text6));
			text6 = ((!text6.EndsWith("0")) ? (text6 + "01") : (text6 + "10"));
			if (flag)
			{
				text6 = "0" + text6;
			}
			array2[num7] = text6;
		}
		double num11 = 0.0;
		double num12 = mth_1193();
		double num13 = mth_1221();
		for (num7 = 0; num7 < num5; num7++)
		{
			int length = array2[num7].Length;
			string text7 = mth_1415(array2[num7]);
			mth_1214(0.0 - mth_1193());
			for (int i = 0; i < text7.Length; i++)
			{
				if (text7[i] >= '1')
				{
					fld_1299.mth_485().Add(new T152(mth_1213(), num11, mth_1193() * (double)((byte)text7[i] - 48) + num13, mth_1191()));
					mth_1214(mth_1213() + mth_1193() * (double)((byte)text7[i] - 48));
				}
				else
				{
					mth_1214(mth_1213() + mth_1193());
				}
			}
			num11 += mth_1191();
			if (num7 >= num5 - 1)
			{
				continue;
			}
			string text8 = mth_1414(p_0: true, array2[num7], num7, p_3: false);
			mth_1214(0.0 - mth_1193());
			for (int j = 0; j < length; j++)
			{
				if (num13 == 0.0)
				{
					mth_1228(text8[j] == '1', mth_1193(), num12, num11);
					continue;
				}
				if (text8[j] == '1')
				{
					if (j < length - 1 && text8[j + 1] == '1')
					{
						fld_1299.mth_485().Add(new T152(mth_1213(), num11 - mth_1221(), mth_1193(), mth_1193() + num13));
					}
					else
					{
						fld_1299.mth_485().Add(new T152(mth_1213(), num11 - mth_1221(), mth_1193() + num13, mth_1193() + num13));
					}
				}
				mth_1214(mth_1213() + mth_1193());
			}
			num11 += num12;
			mth_1214(mth_1193() * 4.0 - mth_1193());
			bool flag3 = false;
			StringBuilder stringBuilder = new StringBuilder("00000");
			for (int k = 4; k < length - 4; k++)
			{
				if (num13 == 0.0)
				{
					mth_1228(flag3, mth_1193(), num12, num11);
				}
				else
				{
					if (flag3)
					{
						if (text8[k] == '1')
						{
							fld_1299.mth_485().Add(new T152(mth_1213(), num11, mth_1193() + num13, mth_1193()));
						}
						else
						{
							fld_1299.mth_485().Add(new T152(mth_1213(), num11 - num13, mth_1193() + num13, mth_1193() + num13));
						}
					}
					mth_1214(mth_1213() + mth_1193());
				}
				flag3 = !flag3;
				stringBuilder.Append(flag3 ? "1" : "0");
			}
			stringBuilder.Append("0000");
			num11 += num12;
			string text9 = mth_1414(p_0: false, array2[num7 + 1], num7 + 1, (num7 + 1 == num5 - 1) & flag);
			mth_1214(0.0 - mth_1193());
			for (int l = 0; l < text9.Length; l++)
			{
				if (num13 == 0.0)
				{
					mth_1228(text9[l] == '1', mth_1193(), num12, num11);
					continue;
				}
				if (text9[l] == '1')
				{
					if (stringBuilder[l] == '1')
					{
						if (l < text9.Length - 1 && text9[l + 1] == '1')
						{
							if (stringBuilder[l + 1] == '1')
							{
								fld_1299.mth_485().Add(new T152(mth_1213(), num11, mth_1193(), mth_1193()));
							}
							else
							{
								fld_1299.mth_485().Add(new T152(mth_1213(), num11, mth_1193() + num13, mth_1193()));
								fld_1299.mth_485().Add(new T152(mth_1213() + mth_1193() + num13, num11 - num13, Math.Abs(num13), mth_1193() + num13));
							}
						}
						else
						{
							fld_1299.mth_485().Add(new T152(mth_1213(), num11, mth_1193() + num13, mth_1193()));
						}
					}
					else if (l < text9.Length - 1 && text9[l + 1] == '1')
					{
						fld_1299.mth_485().Add(new T152(mth_1213(), num11 - num13, mth_1193(), mth_1193() + num13));
					}
					else
					{
						fld_1299.mth_485().Add(new T152(mth_1213(), num11 - num13, mth_1193() + num13, mth_1193() + num13));
					}
				}
				mth_1214(mth_1213() + mth_1193());
			}
			num11 += num12;
		}
		if (mth_1201())
		{
			if (Regex.IsMatch(mth_1189(), "[Ê-Í]"))
			{
				mth_1186(T11.mth_81(mth_1189().Replace('È'.ToString(), string.Empty)));
			}
			else
			{
				mth_1186(T11.mth_80(mth_1189()));
			}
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
		string text10 = array2[0];
		bool flag4 = false;
		T119 t2 = new T119();
		t2.mth_485().AddRange(mth_1224().mth_485());
		mth_1224().mth_485().Clear();
		T123 t3 = t.mth_1224().mth_486();
		t2.mth_486();
		double num14 = mth_1193();
		double num15 = t3.mth_514();
		for (num7 = 0; num7 < t.mth_1224().mth_485().Count; num7++)
		{
			T152 value = t.mth_1224().mth_485()[num7];
			value.mth_1009(value.mth_1008() + num14);
			t.mth_1224().mth_485()[num7] = value;
		}
		mth_1224().mth_485().AddRange(t.mth_1224().mth_485());
		for (num7 = 0; num7 < t2.mth_485().Count; num7++)
		{
			T152 value = t2.mth_485()[num7];
			value.mth_1011(value.mth_1010() + (num15 + mth_1193()));
			t2.mth_485()[num7] = value;
		}
		mth_1224().mth_485().AddRange(t2.mth_485());
		double num16 = 3.0 * mth_1193();
		int num17 = -1;
		int num18 = -1;
		for (num7 = 4; num7 < text10.Length - 4; num7++)
		{
			if ((num7 - 19) % 49 == 0)
			{
				num17++;
				num18 = num7;
			}
			if (num7 > 18 && num7 - num18 <= 15)
			{
				if (text10[num7] == '0' && text10[num7 - 1] == '1')
				{
					flag4 = true;
				}
				if ((text10[num7] == '0') & flag4)
				{
					mth_1224().mth_485().Add(new T152(num16, num15, mth_1193(), mth_1193(), _0006: true));
				}
				if (text10[num7] == '0')
				{
					flag4 = !flag4;
				}
			}
			else if (text10[num7] == '0')
			{
				mth_1224().mth_485().Add(new T152(num16, num15, mth_1193(), mth_1193(), _0006: true));
			}
			num16 += mth_1193();
		}
	}

	private string mth_1414(bool p_0, string p_1, int p_2, bool p_3)
	{
		int num = fld_1423 / 2;
		int num2;
		if (4u != 0)
		{
			num2 = num;
		}
		int num3 = p_2 * num2;
		int num4;
		if (5u != 0)
		{
			num4 = num3;
		}
		bool b = fld_1422[p_2];
		bool flag;
		if (5u != 0)
		{
			flag = b;
		}
		string text2;
		if (flag)
		{
			string text = T110.mth_450(p_1);
			if (true)
			{
				text2 = text;
			}
		}
		else
		{
			text2 = p_1;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int length = text2.Length;
		int num5 = ((fld_1354[num4] == 1) ? 19 : 21) + (p_3 ? 1 : 0);
		int num6 = num5 + 12;
		bool flag2 = true;
		for (int i = 0; i < length; i++)
		{
			if (i < num5 || i > num6)
			{
				stringBuilder.Append((text2[i] == '1') ? '0' : '1');
				if (i > num6)
				{
					num5 += 49;
					num4++;
					if (num4 < fld_1354.Length)
					{
						num6 = num5 + 12;
					}
				}
			}
			else if (text2[i] == '1')
			{
				stringBuilder.Append('0');
				flag2 = true;
			}
			else
			{
				stringBuilder.Append(flag2 ? '1' : '0');
				flag2 = !flag2;
			}
		}
		for (int j = 0; j < 4; j++)
		{
			stringBuilder[j] = '0';
			stringBuilder[length - (j + 1)] = '0';
		}
		if (flag)
		{
			return T110.mth_450(stringBuilder.ToString());
		}
		return stringBuilder.ToString();
	}

	private string mth_1415(string p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (6u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num;
		if (2u != 0)
		{
			num = 0;
		}
		int i;
		if (2u != 0)
		{
			i = 0;
		}
		for (; i < p_0.Length; i++)
		{
			if (p_0[i] == '0')
			{
				if (num > 0)
				{
					stringBuilder2.Append(num.ToString());
					num = 0;
				}
				stringBuilder2.Append('0');
			}
			else
			{
				num++;
			}
		}
		if (num > 0)
		{
			stringBuilder2.Append(num.ToString());
		}
		return stringBuilder2.ToString();
	}
}
