using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T160 : T107
{
	private string[] fld_1261;

	private Hashtable fld_1262;

	private Hashtable fld_1263;

	private Hashtable fld_1264;

	private static string fld_1265;

	internal short fld_1266;

	private string fld_1267;

	public T160()
	{
		string empty = string.Empty;
		if (7u != 0)
		{
			fld_1267 = empty;
		}
		if (3u != 0)
		{
			mth_1148();
		}
	}

	static T160()
	{
		if (2u != 0)
		{
			fld_1265 = "^\\d{1,}$";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		string[] array = mth_1189().Split('|');
		string[] array2;
		if (uint.MaxValue != 0)
		{
			array2 = array;
		}
		string p_ = array2[0];
		if (uint.MaxValue != 0)
		{
			base.mth_1190(p_);
		}
		string obj = ((array2.Length > 1) ? array2[1] : string.Empty);
		if (2u != 0)
		{
			fld_1267 = obj;
		}
		if (T172.mth_1250(mth_1189(), fld_1265))
		{
			if (mth_1189().Length < 12 || mth_1189().Length > 13)
			{
				throw new BarcodeException(11000);
			}
			if (mth_1189().Length == 12)
			{
				mth_1204(p_0: true);
			}
			else if (!mth_1146(mth_1189()))
			{
				throw new BarcodeException(11000);
			}
			if (fld_1267.Length > 0)
			{
				if (mth_433())
				{
					T11.mth_115(fld_1267);
				}
				else if (!T11.mth_83(fld_1267))
				{
					throw new BarcodeException(11001);
				}
			}
			else
			{
				fld_1266 = 0;
			}
			base.mth_1226();
			mth_1147();
			return;
		}
		throw new BarcodeException(11000);
	}

	public bool mth_1146(string p_0)
	{
		if (p_0.Length == 13)
		{
			int num = T107.mth_435(p_0.Substring(0, 12));
			int num2 = default;
			if (0 == 0)
			{
				num2 = num;
			}
			return char.Parse(num2.ToString(CultureInfo.InvariantCulture)) == p_0[12];
		}
		throw new BarcodeException(11000);
	}

	protected virtual void mth_1147()
	{
		double num = mth_1193() / 13.0;
		double num2;
		if (4u != 0)
		{
			num2 = num;
		}
		double num3 = mth_1221();
		double num4;
		if (7u != 0)
		{
			num4 = num3;
		}
		if (mth_1189().Length == 12)
		{
			string text = mth_1189();
			int num5 = T107.mth_435(mth_1189());
			int num6;
			if (5u != 0)
			{
				num6 = num5;
			}
			mth_1190(text + num6.ToString(CultureInfo.InvariantCulture));
		}
		if (mth_1209())
		{
			if (uint.MaxValue != 0)
			{
				mth_1240(p_0: true);
			}
			if (0 == 0)
			{
				mth_1229("nnn", "bwb");
			}
			if (7u != 0)
			{
				mth_1240(p_0: false);
			}
		}
		else if (0 == 0)
		{
			mth_1229("nnn", "bwb");
		}
		mth_1224().mth_492(mth_1213());
		string[] array = fld_1261;
		char c = mth_1189()[0];
		char c2;
		if (5u != 0)
		{
			c2 = c;
		}
		string obj = array[int.Parse(c2.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)];
		string text2;
		if (true)
		{
			text2 = obj;
		}
		if (T107.mth_431(mth_1189()[1]) && mth_429())
		{
			double p_ = num4 - num2;
			if (uint.MaxValue != 0)
			{
				mth_1222(p_);
			}
		}
		else if (T107.mth_432(mth_1189()[1]) && mth_429())
		{
			mth_1222(num4 + num2);
		}
		string p_2 = (string)fld_1262[mth_1189()[1]];
		mth_1229(p_2, "wbwb");
		mth_1222(num4);
		for (int i = 2; i < 12; i++)
		{
			if (i <= 6)
			{
				if (text2[i - 2] == 'B')
				{
					if (T107.mth_431(mth_1189()[i]) && mth_429())
					{
						mth_1222(num4 + num2);
					}
					else if (T107.mth_432(mth_1189()[i]) && mth_429())
					{
						mth_1222(num4 - num2);
					}
					p_2 = (string)fld_1263[mth_1189()[i]];
				}
				else
				{
					if (T107.mth_431(mth_1189()[i]) && mth_429())
					{
						mth_1222(num4 - num2);
					}
					else if (T107.mth_432(mth_1189()[i]) && mth_429())
					{
						mth_1222(num4 + num2);
					}
					p_2 = (string)fld_1262[mth_1189()[i]];
				}
				mth_1229(p_2, "wbwb");
			}
			else
			{
				if (T107.mth_431(mth_1189()[i]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				else if (T107.mth_432(mth_1189()[i]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				p_2 = (string)fld_1264[mth_1189()[i]];
				mth_1229(p_2, "bwbw");
			}
			mth_1222(num4);
			if (i == 6)
			{
				mth_1224().mth_494(mth_1213());
				if (mth_1209())
				{
					mth_1240(p_0: true);
					mth_1229("nnnnn", "wbwbw");
					mth_1240(p_0: false);
				}
				else
				{
					mth_1229("nnnnn", "wbwbw");
				}
				mth_1224().mth_496(mth_1213());
			}
		}
		if (T107.mth_431(mth_1189()[12]) && mth_429())
		{
			mth_1222(num4 + num2);
		}
		else if (T107.mth_432(mth_1189()[12]) && mth_429())
		{
			mth_1222(num4 - num2);
		}
		p_2 = (string)fld_1264[mth_1189()[12]];
		mth_1229(p_2, "bwbw");
		mth_1222(num4);
		mth_1224().mth_498(mth_1213());
		if (mth_1209())
		{
			mth_1240(p_0: true);
			mth_1229("nnn", "bwb");
			mth_1240(p_0: false);
		}
		else
		{
			mth_1229("nnn", "bwb");
		}
		mth_1224().mth_500(mth_1213());
		if (mth_419() != Supplement.fld_2061)
		{
			mth_436(mth_425());
		}
		if (mth_1201())
		{
			if (mth_1203() && mth_1199())
			{
				mth_1186((mth_1187() != null) ? (mth_1189() + mth_1187().ToString()) : mth_1189());
			}
			else
			{
				mth_1186(mth_1189());
			}
		}
		if (fld_1266 <= 0)
		{
			return;
		}
		T172 t = null;
		if (fld_1266 == 1)
		{
			try
			{
				t = new T174();
				((T174)t).fld_1311 = 4;
				t.mth_1190(fld_1267);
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
				fld_1266 = 2;
			}
		}
		if (fld_1266 == 2)
		{
			t = new T198();
			((T198)t).fld_1400 = 4;
			t.mth_1190(fld_1267);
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
		if (t.mth_1224().mth_485().Count > 0)
		{
			T119 t2 = new T119();
			t2.mth_485().AddRange(mth_1224().mth_485());
			mth_1224().mth_485().Clear();
			T123 t3 = t.mth_1224().mth_486();
			double num7 = t3.mth_512() - mth_1224().mth_499() - mth_1193();
			double num8 = t3.mth_514();
			mth_1224().mth_485().AddRange(t.mth_1224().mth_485());
			mth_1224().mth_485().Add(new T152(num7, num8, mth_1193(), 2.0 * mth_1193(), _0006: true));
			mth_1224().mth_485().Add(new T152(t3.mth_512() - mth_1193() * 2.0, num8, mth_1193(), 2.0 * mth_1193(), _0006: true));
			num8 += mth_1193() * 2.0;
			mth_1224().mth_485().Add(new T152(num7 - mth_1193(), num8, mth_1193(), 2.0 * mth_1193(), _0006: true));
			mth_1224().mth_485().Add(new T152(t3.mth_512() - mth_1193(), num8, mth_1193(), 2.0 * mth_1193(), _0006: true));
			num8 += mth_1193() * 2.0;
			mth_1224().mth_485().Add(new T152(num7, num8, mth_1193(), 2.0 * mth_1193(), _0006: true));
			mth_1224().mth_485().Add(new T152(t3.mth_512() - mth_1193() * 2.0, num8, mth_1193(), 2.0 * mth_1193(), _0006: true));
			num8 += mth_1193() * 2.0;
			for (int j = 0; j < t2.mth_485().Count; j++)
			{
				T152 value = t2.mth_485()[j];
				value.mth_1009(value.mth_1008() + num7);
				value.mth_1011(value.mth_1010() + num8);
				t2.mth_485()[j] = value;
			}
			mth_1224().mth_485().AddRange(t2.mth_485());
			T119 t4 = mth_1224();
			t4.mth_496(t4.mth_495() + num7);
			T119 t5 = mth_1224();
			t5.mth_494(t5.mth_493() + num7);
			T119 t6 = mth_1224();
			t6.mth_492(t6.mth_491() + num7);
			T119 t7 = mth_1224();
			t7.mth_500(t7.mth_499() + num7);
			T119 t8 = mth_1224();
			t8.mth_498(t8.mth_497() + num7);
			T119 t9 = mth_1224();
			t9.mth_490(t9.mth_489() + num7);
			T119 t10 = mth_1224();
			t10.mth_488(t10.mth_487() + num7);
		}
	}

	private void mth_1148()
	{
		string[] array = new string[10] { "AAAAA", "ABABB", "ABBAB", "ABBBA", "BAABB", "BBAAB", "BBBAA", "BABAB", "BABBA", "BBABA" };
		if (5u != 0)
		{
			fld_1261 = array;
		}
		Hashtable hashtable = new Hashtable();
		if (7u != 0)
		{
			fld_1262 = hashtable;
		}
		fld_1262.Add('0', "3211");
		fld_1262.Add('1', "2221");
		fld_1262.Add('2', "2122");
		fld_1262.Add('3', "1411");
		fld_1262.Add('4', "1132");
		fld_1262.Add('5', "1231");
		fld_1262.Add('6', "1114");
		fld_1262.Add('7', "1312");
		fld_1262.Add('8', "1213");
		fld_1262.Add('9', "3112");
		Hashtable hashtable2 = new Hashtable();
		if (6u != 0)
		{
			fld_1263 = hashtable2;
		}
		fld_1263.Add('0', "1123");
		fld_1263.Add('1', "1222");
		fld_1263.Add('2', "2212");
		fld_1263.Add('3', "1141");
		fld_1263.Add('4', "2311");
		fld_1263.Add('5', "1321");
		fld_1263.Add('6', "4111");
		fld_1263.Add('7', "2131");
		fld_1263.Add('8', "3121");
		fld_1263.Add('9', "2113");
		Hashtable hashtable3 = new Hashtable();
		if (3u != 0)
		{
			fld_1264 = hashtable3;
		}
		fld_1264.Add('0', "3211");
		fld_1264.Add('1', "2221");
		fld_1264.Add('2', "2122");
		fld_1264.Add('3', "1411");
		fld_1264.Add('4', "1132");
		fld_1264.Add('5', "1231");
		fld_1264.Add('6', "1114");
		fld_1264.Add('7', "1312");
		fld_1264.Add('8', "1213");
		fld_1264.Add('9', "3112");
	}

	public override bool mth_1251()
	{
		_ = 7;
		if (4 == 0)
		{
		}
		return fld_1266 > 0;
	}
}
