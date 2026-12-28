using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T102 : T107
{
	private string[] fld_847;

	private string[] fld_848;

	private Hashtable fld_849;

	private Hashtable fld_850;

	private string fld_851;

	private UpcE fld_852;

	private static string fld_853;

	internal short fld_854;

	private string fld_855;

	public T102()
	{
		string empty = string.Empty;
		if (true)
		{
			fld_855 = empty;
		}
		if (true)
		{
			mth_352();
		}
		if (5u != 0)
		{
			fld_852 = UpcE.fld_2246;
		}
	}

	static T102()
	{
		if (6u != 0)
		{
			fld_853 = "^\\d{1,}$";
		}
	}

	public UpcE mth_347()
	{
		_ = 2;
		if (7 == 0)
		{
		}
		return fld_852;
	}

	public void mth_348(UpcE p_0)
	{
		if (4u != 0)
		{
			fld_852 = p_0;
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
		if (true)
		{
			array2 = array;
		}
		string p_ = array2[0];
		if (4u != 0)
		{
			base.mth_1190(p_);
		}
		string obj = ((array2.Length > 1) ? array2[1] : string.Empty);
		if (3u != 0)
		{
			fld_855 = obj;
		}
		if (T172.mth_1250(mth_1189(), fld_853))
		{
			if (mth_1189().Length != 6 && (mth_1189().Length < 11 || mth_1189().Length > 12))
			{
				throw new BarcodeException(11000);
			}
			if (mth_1189().Length == 11)
			{
				mth_1204(p_0: true);
			}
			else if (mth_1189().Length != 6 && !mth_350(mth_1189()))
			{
				throw new BarcodeException(11000);
			}
			if (fld_855.Length > 0)
			{
				if (mth_433())
				{
					T11.mth_115(fld_855);
				}
				else if (!T11.mth_83(fld_855))
				{
					throw new BarcodeException(11001);
				}
			}
			else
			{
				fld_854 = 0;
			}
			base.mth_1226();
			mth_351();
			return;
		}
		throw new BarcodeException(11000);
	}

	public bool mth_350(string p_0)
	{
		if (p_0.Length == 12)
		{
			int num = T107.mth_435(p_0.Substring(0, 11));
			int num2;
			if (6u != 0)
			{
				num2 = num;
			}
			return char.Parse(num2.ToString(CultureInfo.InvariantCulture)) == p_0[11];
		}
		throw new BarcodeException(11000);
	}

	protected virtual void mth_351()
	{
		double num = mth_1193() / 13.0;
		double num2;
		if (2u != 0)
		{
			num2 = num;
		}
		double num3 = mth_1221();
		double num4;
		if (8u != 0)
		{
			num4 = num3;
		}
		string text;
		if (5u != 0)
		{
			text = null;
		}
		int num5 = default;
		if (0 == 0)
		{
			num5 = 0;
		}
		if (mth_1189().Length == 11)
		{
			int num6 = T107.mth_435(mth_1189());
			if (6u != 0)
			{
				num5 = num6;
			}
			string text2 = mth_1189() + num5.ToString(CultureInfo.InvariantCulture);
			if (5u != 0)
			{
				text = text2;
			}
		}
		else if (mth_1189().Length >= 6 && mth_1189().Length <= 8)
		{
			string text3 = mth_353(mth_1189());
			if (uint.MaxValue != 0)
			{
				text = text3;
			}
			char c = text[11];
			char c2;
			if (uint.MaxValue != 0)
			{
				c2 = c;
			}
			int num7 = int.Parse(c2.ToString());
			if (0 == 0)
			{
				num5 = num7;
			}
		}
		else
		{
			string text4 = mth_1189();
			if (true)
			{
				text = text4;
			}
			num5 = int.Parse(text[11].ToString());
		}
		if (mth_1189().Length == 6)
		{
			fld_851 = mth_1189();
		}
		else if (mth_1189().Length == 7 || mth_1189().Length == 8)
		{
			fld_851 = mth_1189().Substring(1, 6);
		}
		else
		{
			fld_851 = mth_354(text);
		}
		mth_1186(text[0] + fld_851 + text[11]);
		if (mth_1209())
		{
			mth_1240(p_0: true);
			mth_1229("nnn", "bwb");
			mth_1240(p_0: false);
			mth_1224().mth_492(mth_1213());
		}
		else
		{
			mth_1229("nnn", "bwb");
		}
		string empty = string.Empty;
		empty = ((fld_852 != UpcE.fld_2246) ? fld_848[num5] : fld_847[num5]);
		string empty2 = string.Empty;
		for (int i = 0; i < fld_851.Length; i++)
		{
			if (empty[i] == 'E')
			{
				if (T107.mth_431(fld_851[i]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				else if (T107.mth_432(fld_851[i]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				empty2 = (string)fld_849[fld_851[i]];
			}
			else
			{
				if (T107.mth_431(fld_851[i]) && mth_429())
				{
					mth_1222(num4 - num2);
				}
				else if (T107.mth_432(fld_851[i]) && mth_429())
				{
					mth_1222(num4 + num2);
				}
				empty2 = (string)fld_850[fld_851[i]];
			}
			mth_1229(empty2, "wbwb");
			mth_1222(num4);
		}
		if (mth_1209())
		{
			mth_1224().mth_498(mth_1213());
			mth_1240(p_0: true);
			mth_1229("nnnnnn", "wbwbwb");
			mth_1240(p_0: false);
		}
		else
		{
			mth_1229("nnnnnn", "wbwbwb");
		}
		mth_1224().mth_500(mth_1213());
		if (mth_419() != Supplement.fld_2061)
		{
			mth_436(mth_425());
		}
		if (fld_854 <= 0)
		{
			return;
		}
		T172 t = null;
		if (fld_854 == 1)
		{
			try
			{
				t = new T174();
				((T174)t).fld_1311 = 2;
				t.mth_1190(fld_855);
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
				fld_854 = 2;
			}
		}
		if (fld_854 == 2)
		{
			t = new T198();
			((T198)t).fld_1400 = 2;
			t.mth_1190(fld_855);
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
			double num8 = t3.mth_512() - mth_1224().mth_499() - mth_1193();
			double num9 = t3.mth_514();
			mth_1224().mth_485().AddRange(t.mth_1224().mth_485());
			mth_1224().mth_485().Add(new T152(num8, num9, mth_1193(), 2.0 * mth_1193(), _0006: true));
			mth_1224().mth_485().Add(new T152(t3.mth_512() - mth_1193() * 2.0, num9, mth_1193(), 2.0 * mth_1193(), _0006: true));
			num9 += mth_1193() * 2.0;
			mth_1224().mth_485().Add(new T152(num8 - mth_1193(), num9, mth_1193(), 2.0 * mth_1193(), _0006: true));
			mth_1224().mth_485().Add(new T152(t3.mth_512() - mth_1193(), num9, mth_1193(), 2.0 * mth_1193(), _0006: true));
			num9 += mth_1193() * 2.0;
			mth_1224().mth_485().Add(new T152(num8, num9, mth_1193(), 2.0 * mth_1193(), _0006: true));
			mth_1224().mth_485().Add(new T152(t3.mth_512() - mth_1193() * 2.0, num9, mth_1193(), 2.0 * mth_1193(), _0006: true));
			num9 += mth_1193() * 2.0;
			for (int j = 0; j < t2.mth_485().Count; j++)
			{
				T152 value = t2.mth_485()[j];
				value.mth_1009(value.mth_1008() + num8);
				value.mth_1011(value.mth_1010() + num9);
				t2.mth_485()[j] = value;
			}
			mth_1224().mth_485().AddRange(t2.mth_485());
			T119 t4 = mth_1224();
			t4.mth_496(t4.mth_495() + num8);
			T119 t5 = mth_1224();
			t5.mth_494(t5.mth_493() + num8);
			T119 t6 = mth_1224();
			t6.mth_492(t6.mth_491() + num8);
			T119 t7 = mth_1224();
			t7.mth_500(t7.mth_499() + num8);
			T119 t8 = mth_1224();
			t8.mth_498(t8.mth_497() + num8);
			T119 t9 = mth_1224();
			t9.mth_490(t9.mth_489() + num8);
			T119 t10 = mth_1224();
			t10.mth_488(t10.mth_487() + num8);
		}
	}

	private void mth_352()
	{
		string[] array = new string[10] { "EEEOOO", "EEOEOO", "EEOOEO", "EEOOOE", "EOEEOO", "EOOEEO", "EOOOEE", "EOEOEO", "EOEOOE", "EOOEOE" };
		if (true)
		{
			fld_847 = array;
		}
		string[] array2 = new string[10] { "OOOEEE", "OOEOEE", "OOEEOE", "OOEEEO", "OEOOEE", "OEEOOE", "OEEEOO", "OEOEOE", "OEOEEO", "OEEOEO" };
		if (4u != 0)
		{
			fld_848 = array2;
		}
		Hashtable hashtable = new Hashtable();
		if (0 == 0)
		{
			fld_849 = hashtable;
		}
		fld_849.Add('0', "1123");
		fld_849.Add('1', "1222");
		fld_849.Add('2', "2212");
		fld_849.Add('3', "1141");
		fld_849.Add('4', "2311");
		fld_849.Add('5', "1321");
		fld_849.Add('6', "4111");
		fld_849.Add('7', "2131");
		fld_849.Add('8', "3121");
		fld_849.Add('9', "2113");
		Hashtable hashtable2 = new Hashtable();
		if (uint.MaxValue != 0)
		{
			fld_850 = hashtable2;
		}
		fld_850.Add('0', "3211");
		fld_850.Add('1', "2221");
		fld_850.Add('2', "2122");
		fld_850.Add('3', "1411");
		fld_850.Add('4', "1132");
		fld_850.Add('5', "1231");
		fld_850.Add('6', "1114");
		fld_850.Add('7', "1312");
		fld_850.Add('8', "1213");
		fld_850.Add('9', "3112");
	}

	internal static string mth_353(string p_0)
	{
		string text;
		if (8u != 0)
		{
			text = null;
		}
		if (p_0 != null && Regex.IsMatch(p_0, fld_853))
		{
			if (p_0.Length == 6)
			{
				if (7u != 0)
				{
					text = p_0;
				}
			}
			else if (p_0.Length == 7)
			{
				if (p_0[0] != '0')
				{
					throw new BarcodeException(11000);
				}
				string text2 = p_0.Substring(1, 6);
				if (2u != 0)
				{
					text = text2;
				}
			}
			else if (p_0.Length == 8)
			{
				if (p_0[0] != '0')
				{
					throw new BarcodeException(11000);
				}
				string text3 = p_0.Substring(1, 6);
				if (5u != 0)
				{
					text = text3;
				}
			}
		}
		if (text == null)
		{
			throw new BarcodeException(11000);
		}
		char c = text[0];
		char c2;
		if (6u != 0)
		{
			c2 = c;
		}
		char c3 = text[1];
		char c4;
		if (6u != 0)
		{
			c4 = c3;
		}
		char c5 = text[2];
		char c6;
		if (6u != 0)
		{
			c6 = c5;
		}
		char c7 = text[3];
		char c8;
		if (5u != 0)
		{
			c8 = c7;
		}
		char c9 = text[4];
		char c10;
		if (uint.MaxValue != 0)
		{
			c10 = c9;
		}
		char c11 = text[5];
		char c12 = default;
		if (0 == 0)
		{
			c12 = c11;
		}
		string text4 = "0";
		text4 = c12 switch
		{
			'0' => text4 + c2 + c4 + "00000" + c6 + c8 + c10,
			'1' => text4 + c2 + c4 + "10000" + c6 + c8 + c10,
			'2' => text4 + c2 + c4 + "20000" + c6 + c8 + c10,
			'3' => text4 + c2 + c4 + c6 + "00000" + c8 + c10,
			'4' => text4 + c2 + c4 + c6 + c8 + "00000" + c10,
			'5' => text4 + c2 + c4 + c6 + c8 + c10 + "00005",
			'6' => text4 + c2 + c4 + c6 + c8 + c10 + "00006",
			'7' => text4 + c2 + c4 + c6 + c8 + c10 + "00007",
			'8' => text4 + c2 + c4 + c6 + c8 + c10 + "00008",
			_ => text4 + c2 + c4 + c6 + c8 + c10 + "00009",
		};
		string text5 = T107.mth_435(text4).ToString();
		if (p_0.Length == 8 && text5[0] != p_0[7])
		{
			throw new BarcodeException(11000, "Invalid UPC-E checksum.");
		}
		return text4 + text5;
	}

	internal static string mth_354(string p_0)
	{
		if (p_0 != null && Regex.IsMatch(p_0, "^0\\d{11}$"))
		{
			char c = p_0[1];
			char c2;
			if (3u != 0)
			{
				c2 = c;
			}
			char c3 = p_0[2];
			char c4;
			if (2u != 0)
			{
				c4 = c3;
			}
			char c5 = p_0[3];
			char c6;
			if (7u != 0)
			{
				c6 = c5;
			}
			char c7 = p_0[4];
			char c8;
			if (2u != 0)
			{
				c8 = c7;
			}
			char c9 = p_0[5];
			char c10;
			if (4u != 0)
			{
				c10 = c9;
			}
			char c11 = p_0[6];
			char c12;
			if (true)
			{
				c12 = c11;
			}
			char c13 = p_0[7];
			char c14;
			if (true)
			{
				c14 = c13;
			}
			char c15 = p_0[8];
			char c16;
			if (3u != 0)
			{
				c16 = c15;
			}
			char c17 = p_0[9];
			char c18;
			if (6u != 0)
			{
				c18 = c17;
			}
			char c19 = p_0[10];
			_ = p_0[11];
			if ((c19 == '5' || c19 == '6' || c19 == '7' || c19 == '8' || c19 == '9') && c12 == '0' && c14 == '0' && c16 == '0' && c18 == '0' && c10 != '0')
			{
				return c2.ToString() + c4 + c6 + c8 + c10 + c19;
			}
			if (c10 == '0' && c12 == '0' && c14 == '0' && c16 == '0' && c18 == '0' && c8 != '0')
			{
				return c2.ToString() + c4 + c6 + c8 + c19 + "4";
			}
			if ((c6 == '0' || c6 == '1' || c6 == '2') && c8 == '0' && c10 == '0' && c12 == '0' && c14 == '0')
			{
				return c2.ToString() + c4 + c16 + c18 + c19 + c6;
			}
			if ((c6 == '3' || c6 == '4' || c6 == '5' || c6 == '6' || c6 == '7' || c6 == '8' || c6 == '9') && c8 == '0' && c10 == '0' && c12 == '0' && c14 == '0' && c16 == '0')
			{
				return c2.ToString() + c4 + c6 + c18 + c19 + "3";
			}
			throw new BarcodeException(11000, "The specified UPC-A code cannot be converted to UPC-E.");
		}
		throw new BarcodeException(11000);
	}

	public override bool mth_1251()
	{
		_ = 2;
		if (2 == 0)
		{
		}
		return fld_854 > 0;
	}
}
