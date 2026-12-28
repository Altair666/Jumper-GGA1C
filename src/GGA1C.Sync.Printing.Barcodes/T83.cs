using System;
using System.Collections;
using System.Globalization;
using Neodynamic.SDK.Barcode;

internal class T83 : T172
{
	private Hashtable fld_789;

	private CodabarStartStopChar fld_790;

	private CodabarStartStopChar fld_791;

	private static string fld_792;

	private static string fld_793;

	public T83()
	{
		if (6u != 0)
		{
			mth_219();
		}
		if (8u != 0)
		{
			fld_790 = CodabarStartStopChar.fld_1686;
		}
		if (7u != 0)
		{
			fld_791 = CodabarStartStopChar.fld_1687;
		}
	}

	static T83()
	{
		if (5u != 0)
		{
			fld_792 = "bwbwbwbw";
		}
		if (true)
		{
			fld_793 = "^[A-D][0-9\\+$:\\-/.]*[A-D]$";
		}
	}

	public CodabarStartStopChar mth_213()
	{
		_ = 5;
		if (2 == 0)
		{
		}
		return fld_790;
	}

	public void mth_214(CodabarStartStopChar p_0)
	{
		if (0 == 0)
		{
			fld_790 = p_0;
		}
	}

	public CodabarStartStopChar mth_215()
	{
		_ = 2;
		if (1 == 0)
		{
		}
		return fld_791;
	}

	public void mth_216(CodabarStartStopChar p_0)
	{
		if (6u != 0)
		{
			fld_791 = p_0;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(fld_790.ToString(CultureInfo.InvariantCulture) + mth_1189() + fld_791.ToString(CultureInfo.InvariantCulture), fld_793))
		{
			throw new BarcodeException(11000);
		}
		if (8u != 0)
		{
			base.mth_1226();
		}
		char c;
		if (4u != 0)
		{
			c = 'A';
		}
		CodabarStartStopChar codabarStartStopChar = fld_790;
		CodabarStartStopChar codabarStartStopChar2;
		if (6u != 0)
		{
			codabarStartStopChar2 = codabarStartStopChar;
		}
		switch (codabarStartStopChar2)
		{
		case CodabarStartStopChar.fld_1686:
			if (3u != 0)
			{
				c = 'A';
			}
			break;
		case CodabarStartStopChar.fld_1687:
			if (4u != 0)
			{
				c = 'B';
			}
			break;
		case CodabarStartStopChar.fld_1688:
			if (7u != 0)
			{
				c = 'C';
			}
			break;
		case CodabarStartStopChar.fld_1689:
			c = 'D';
			break;
		}
		string p_ = (string)fld_789[c] + "n";
		mth_1229(p_, fld_792);
		for (int i = 0; i < mth_1189().Length; i++)
		{
			string p_2 = (string)fld_789[mth_1189()[i]] + "n";
			mth_1229(p_2, fld_792);
		}
		if (mth_1203())
		{
			try
			{
				char c2 = mth_218();
				string p_3 = (string)fld_789[c2] + "n";
				mth_1229(p_3, fld_792);
				mth_1188(c2);
			}
			catch (Exception ex)
			{
				throw new BarcodeException(13000, BarcodeException.prp_1505[13000] + " " + ex.Message);
			}
		}
		switch (fld_791)
		{
		case CodabarStartStopChar.fld_1686:
			c = 'A';
			break;
		case CodabarStartStopChar.fld_1687:
			c = 'B';
			break;
		case CodabarStartStopChar.fld_1688:
			c = 'C';
			break;
		case CodabarStartStopChar.fld_1689:
			c = 'D';
			break;
		}
		mth_1229((string)fld_789[c], "bwbwbwb");
		if (mth_1201())
		{
			string text = mth_1189();
			if (mth_1203() && mth_1199())
			{
				text += mth_1187().ToString();
			}
			if (mth_1197())
			{
				text = mth_213().ToString() + text + mth_215();
			}
			mth_1186(text);
		}
	}

	public char mth_218()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			int num;
			if (4u != 0)
			{
				num = 0;
			}
			char value;
			if (4u != 0)
			{
				value = 'A';
			}
			CodabarStartStopChar codabarStartStopChar = fld_790;
			CodabarStartStopChar codabarStartStopChar2;
			if (5u != 0)
			{
				codabarStartStopChar2 = codabarStartStopChar;
			}
			switch (codabarStartStopChar2)
			{
			case CodabarStartStopChar.fld_1686:
				value = 'A';
				break;
			case CodabarStartStopChar.fld_1687:
				value = 'B';
				break;
			case CodabarStartStopChar.fld_1688:
				value = 'C';
				break;
			case CodabarStartStopChar.fld_1689:
				value = 'D';
				break;
			}
			num += "0123456789-$:/.+ABCD".IndexOf(value);
			switch (fld_791)
			{
			case CodabarStartStopChar.fld_1686:
				value = 'A';
				break;
			case CodabarStartStopChar.fld_1687:
				value = 'B';
				break;
			case CodabarStartStopChar.fld_1688:
				value = 'C';
				break;
			case CodabarStartStopChar.fld_1689:
				value = 'D';
				break;
			}
			num += "0123456789-$:/.+ABCD".IndexOf(value);
			for (int i = 0; i < mth_1189().Length; i++)
			{
				num += "0123456789-$:/.+ABCD".IndexOf(mth_1189()[i]);
			}
			int num2 = num % 16;
			if (num2 != 0)
			{
				num2 = 16 - num2;
			}
			try
			{
				return "0123456789-$:/.+ABCD"[num2];
			}
			catch
			{
				throw new BarcodeException(13000);
			}
		}
		throw new BarcodeException(13000);
	}

	private void mth_219()
	{
		Hashtable hashtable = new Hashtable();
		if (4u != 0)
		{
			fld_789 = hashtable;
		}
		fld_789.Add('0', "nnnnnww");
		fld_789.Add('1', "nnnnwwn");
		fld_789.Add('2', "nnnwnnw");
		fld_789.Add('3', "wwnnnnn");
		fld_789.Add('4', "nnwnnwn");
		fld_789.Add('5', "wnnnnwn");
		fld_789.Add('6', "nwnnnnw");
		fld_789.Add('7', "nwnnwnn");
		fld_789.Add('8', "nwwnnnn");
		fld_789.Add('9', "wnnwnnn");
		fld_789.Add('-', "nnnwwnn");
		fld_789.Add('$', "nnwwnnn");
		fld_789.Add(':', "wnnnwnw");
		fld_789.Add('/', "wnwnnnw");
		fld_789.Add('.', "wnwnwnn");
		fld_789.Add('+', "nnwnwnw");
		fld_789.Add('A', "nnwwnwn");
		fld_789.Add('B', "nwnwnnw");
		fld_789.Add('C', "nnnwnww");
		fld_789.Add('D', "nnnwwwn");
	}
}
