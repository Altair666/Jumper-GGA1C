using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T100 : T172
{
	internal Hashtable fld_828;

	private static string fld_829;

	public T100()
	{
		_ = 0;
		if (4 == 0)
		{
		}
		_ = 4;
		if (4 == 0)
		{
		}
		mth_305();
	}

	static T100()
	{
		if (true)
		{
			fld_829 = "^\\d{1,}$";
		}
	}

	public override string mth_1189()
	{
		_ = 8;
		if (1 == 0)
		{
		}
		return base.mth_1189().Replace("-", string.Empty);
	}

	public override void mth_1190(string p_0)
	{
		if (5u != 0)
		{
			base.mth_1190(p_0);
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_829))
		{
			throw new BarcodeException(11000);
		}
		if (8u != 0)
		{
			base.mth_1226();
		}
		mth_304();
	}

	public int mth_303()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			int num;
			if (6u != 0)
			{
				num = 0;
			}
			int i;
			if (5u != 0)
			{
				i = 0;
			}
			for (; i < mth_1189().Length; i++)
			{
				int num2 = num;
				char c = mth_1189()[i];
				char c2;
				if (7u != 0)
				{
					c2 = c;
				}
				num = num2 + int.Parse(c2.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
			}
			int num3 = num % 10;
			if (num3 != 0)
			{
				num3 = 10 - num3;
			}
			return num3;
		}
		throw new BarcodeException(10000);
	}

	protected virtual void mth_304()
	{
		if (8u != 0)
		{
			mth_1231("1");
		}
		int i;
		if (uint.MaxValue != 0)
		{
			i = 0;
		}
		string p_ = default;
		for (; i < mth_1189().Length; i++)
		{
			string text = (string)fld_828[mth_1189()[i]];
			if (0 == 0)
			{
				p_ = text;
			}
			mth_1231(p_);
		}
		if (mth_1203())
		{
			try
			{
				char c = char.Parse(mth_303().ToString(CultureInfo.InvariantCulture));
				string p_2 = (string)fld_828[c];
				mth_1231(p_2);
				mth_1188(c);
			}
			catch
			{
				throw new BarcodeException(13000);
			}
		}
		mth_1231("1");
		if (mth_1201())
		{
			if (mth_1203() && mth_1199())
			{
				mth_1186(mth_1189() + mth_1187().ToString());
			}
			else
			{
				mth_1186(mth_1189());
			}
		}
	}

	internal virtual void mth_305()
	{
		Hashtable hashtable = new Hashtable();
		if (4u != 0)
		{
			fld_828 = hashtable;
		}
		fld_828.Add('0', "11000");
		fld_828.Add('1', "00011");
		fld_828.Add('2', "00101");
		fld_828.Add('3', "00110");
		fld_828.Add('4', "01001");
		fld_828.Add('5', "01010");
		fld_828.Add('6', "01100");
		fld_828.Add('7', "10001");
		fld_828.Add('8', "10010");
		fld_828.Add('9', "10100");
	}
}
