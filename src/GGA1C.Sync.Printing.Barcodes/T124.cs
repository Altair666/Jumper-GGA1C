using System.Collections;
using Neodynamic.SDK.Barcode;

internal class T124 : T172
{
	private Hashtable fld_942;

	private bool fld_943;

	private static string fld_944;

	public T124()
	{
		if (6u != 0)
		{
			fld_943 = true;
		}
		if (2u != 0)
		{
			mth_521();
		}
	}

	static T124()
	{
		if (2u != 0)
		{
			fld_944 = "^[0-9A-Z\\s]*$";
		}
	}

	public bool mth_516()
	{
		_ = 4;
		if (3 == 0)
		{
		}
		return fld_943;
	}

	public void mth_517(bool p_0)
	{
		bool flag = p_0;
		if (5u != 0)
		{
			fld_943 = flag;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_944))
		{
			throw new BarcodeException(11000);
		}
		if (true)
		{
			base.mth_1226();
		}
		mth_520();
	}

	public char mth_519()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			if (5u != 0)
			{
				int num = 0;
			}
			int num2;
			if (7u != 0)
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
			for (int i = 0; i < mth_1189().Length; i++)
			{
				if (T110.mth_451(mth_1189()[i]) || T110.mth_452(mth_1189()[i]))
				{
					int num = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".IndexOf(mth_1189()[i]) / 6;
					num2 = ((num < 5) ? (num + 1) : 0);
					num3 += num2;
					num = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".IndexOf(mth_1189()[i]) - num * 6;
					num2 = ((num < 5) ? (num + 1) : 0);
					num4 += num2;
				}
			}
			num3 %= 6;
			if (num3 == 0)
			{
				num3 = 6;
			}
			num4 %= 6;
			if (num4 == 0)
			{
				num4 = 6;
			}
			num2 = (num3 - 1) * 6 + num4 - 1;
			if (num2 < 10)
			{
				return (char)(num2 + 48);
			}
			return (char)(num2 + 55);
		}
		throw new BarcodeException(10000);
	}

	protected virtual void mth_520()
	{
		if (mth_516())
		{
			if (true)
			{
				mth_1241('A');
			}
		}
		string empty = string.Empty;
		string text;
		if (2u != 0)
		{
			text = empty;
		}
		int i;
		if (uint.MaxValue != 0)
		{
			i = 0;
		}
		for (; i < mth_1189().Length; i++)
		{
			if (T110.mth_451(mth_1189()[i]) || T110.mth_452(mth_1189()[i]))
			{
				text = (string)fld_942[mth_1189()[i]];
				for (int j = 0; j < text.Length; j++)
				{
					mth_1241(text[j]);
				}
			}
		}
		if (mth_1203())
		{
			try
			{
				char c = mth_519();
				string text2 = (string)fld_942[c];
				for (int k = 0; k < text.Length; k++)
				{
					mth_1241(text2[k]);
				}
				mth_1188(c);
			}
			catch
			{
				throw new BarcodeException(13000);
			}
		}
		if (mth_516())
		{
			mth_1241('F');
		}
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

	private void mth_521()
	{
		Hashtable hashtable = new Hashtable();
		if (uint.MaxValue != 0)
		{
			fld_942 = hashtable;
		}
		fld_942.Add('0', "TTFF");
		fld_942.Add('1', "TDAF");
		fld_942.Add('2', "TDFA");
		fld_942.Add('3', "DTAF");
		fld_942.Add('4', "DTFA");
		fld_942.Add('5', "DDAA");
		fld_942.Add('6', "TADF");
		fld_942.Add('7', "TFTF");
		fld_942.Add('8', "TFDA");
		fld_942.Add('9', "DATF");
		fld_942.Add('A', "DADA");
		fld_942.Add('B', "DFTA");
		fld_942.Add('C', "TAFD");
		fld_942.Add('D', "TFAD");
		fld_942.Add('E', "TFFT");
		fld_942.Add('F', "DAAD");
		fld_942.Add('G', "DAFT");
		fld_942.Add('H', "DFAT");
		fld_942.Add('I', "ATDF");
		fld_942.Add('J', "ADTF");
		fld_942.Add('K', "ADDA");
		fld_942.Add('L', "FTTF");
		fld_942.Add('M', "FTDA");
		fld_942.Add('N', "FDTA");
		fld_942.Add('O', "ATFD");
		fld_942.Add('P', "ADAD");
		fld_942.Add('Q', "ADFT");
		fld_942.Add('R', "FTAD");
		fld_942.Add('S', "FTFT");
		fld_942.Add('T', "FDAT");
		fld_942.Add('U', "AADD");
		fld_942.Add('V', "AFTD");
		fld_942.Add('W', "AFDT");
		fld_942.Add('X', "FATD");
		fld_942.Add('Y', "FADT");
		fld_942.Add('Z', "FFTT");
	}
}
