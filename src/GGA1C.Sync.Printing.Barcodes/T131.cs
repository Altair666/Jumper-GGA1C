using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T131 : T107
{
	private Hashtable fld_967;

	private Hashtable fld_968;

	private static string fld_969;

	internal short fld_970;

	private string fld_971;

	public T131()
	{
		string empty = string.Empty;
		if (2u != 0)
		{
			fld_971 = empty;
		}
		if (8u != 0)
		{
			mth_556();
		}
	}

	static T131()
	{
		if (4u != 0)
		{
			fld_969 = "^\\d{1,}$";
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
		if (5u != 0)
		{
			array2 = array;
		}
		string p_ = array2[0];
		if (5u != 0)
		{
			base.mth_1190(p_);
		}
		string obj = ((array2.Length > 1) ? array2[1] : string.Empty);
		if (6u != 0)
		{
			fld_971 = obj;
		}
		if (T172.mth_1250(mth_1189(), fld_969))
		{
			if (mth_1189().Length < 7 || mth_1189().Length > 8)
			{
				throw new BarcodeException(11000);
			}
			if (mth_1189().Length == 7)
			{
				mth_1204(p_0: true);
			}
			else if (!mth_554(mth_1189()))
			{
				throw new BarcodeException(11000);
			}
			if (fld_971.Length > 0)
			{
				if (mth_433())
				{
					T11.mth_115(fld_971);
				}
				else if (!T11.mth_83(fld_971))
				{
					throw new BarcodeException(11001);
				}
			}
			else
			{
				fld_970 = 0;
			}
			base.mth_1226();
			mth_555();
			return;
		}
		throw new BarcodeException(11000);
	}

	public bool mth_554(string p_0)
	{
		if (p_0.Length == 8)
		{
			int num = T107.mth_435(p_0.Substring(0, 7));
			int num2;
			if (8u != 0)
			{
				num2 = num;
			}
			return char.Parse(num2.ToString(CultureInfo.InvariantCulture)) == p_0[7];
		}
		throw new BarcodeException(11000);
	}

	protected virtual void mth_555()
	{
		double num = mth_1193() / 13.0;
		double num2;
		if (6u != 0)
		{
			num2 = num;
		}
		double num3 = mth_1221();
		double num4;
		if (uint.MaxValue != 0)
		{
			num4 = num3;
		}
		if (mth_1189().Length == 7)
		{
			string text = mth_1189();
			int num5 = T107.mth_435(mth_1189());
			int num6 = default;
			if (0 == 0)
			{
				num6 = num5;
			}
			mth_1190(text + num6.ToString(CultureInfo.InvariantCulture));
		}
		if (mth_1209())
		{
			if (6u != 0)
			{
				mth_1240(p_0: true);
			}
			if (uint.MaxValue != 0)
			{
				mth_1229("nnn", "bwb");
			}
			if (uint.MaxValue != 0)
			{
				mth_1240(p_0: false);
			}
		}
		else if (0 == 0)
		{
			mth_1229("nnn", "bwb");
		}
		mth_1224().mth_492(mth_1213());
		string empty = string.Empty;
		if (7u != 0)
		{
			string text2 = empty;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		for (; i < 8; i++)
		{
			if (i <= 3)
			{
				if (T107.mth_431(mth_1189()[i]) && mth_429())
				{
					double p_ = num4 - num2;
					if (0 == 0)
					{
						mth_1222(p_);
					}
				}
				else if (T107.mth_432(mth_1189()[i]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				string text2 = (string)fld_967[mth_1189()[i]];
				mth_1229(text2, "wbwb");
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
				string text2 = (string)fld_968[mth_1189()[i]];
				mth_1229(text2, "bwbw");
			}
			mth_1222(num4);
			if (i == 3)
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
		if (fld_970 <= 0)
		{
			return;
		}
		T172 t = null;
		if (fld_970 == 1)
		{
			try
			{
				t = new T174();
				((T174)t).fld_1311 = 3;
				t.mth_1190(fld_971);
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
				fld_970 = 2;
			}
		}
		if (fld_970 == 2)
		{
			t = new T198();
			((T198)t).fld_1400 = 3;
			t.mth_1190(fld_971);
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

	private void mth_556()
	{
		Hashtable hashtable = new Hashtable();
		if (7u != 0)
		{
			fld_967 = hashtable;
		}
		fld_967.Add('0', "3211");
		fld_967.Add('1', "2221");
		fld_967.Add('2', "2122");
		fld_967.Add('3', "1411");
		fld_967.Add('4', "1132");
		fld_967.Add('5', "1231");
		fld_967.Add('6', "1114");
		fld_967.Add('7', "1312");
		fld_967.Add('8', "1213");
		fld_967.Add('9', "3112");
		Hashtable hashtable2 = new Hashtable();
		if (3u != 0)
		{
			fld_968 = hashtable2;
		}
		fld_968.Add('0', "3211");
		fld_968.Add('1', "2221");
		fld_968.Add('2', "2122");
		fld_968.Add('3', "1411");
		fld_968.Add('4', "1132");
		fld_968.Add('5', "1231");
		fld_968.Add('6', "1114");
		fld_968.Add('7', "1312");
		fld_968.Add('8', "1213");
		fld_968.Add('9', "3112");
	}

	public override bool mth_1251()
	{
		_ = 8;
		if (1 == 0)
		{
		}
		return fld_970 > 0;
	}
}
