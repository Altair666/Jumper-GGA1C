using System;
using System.Collections;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T127 : T172
{
	protected Hashtable fld_953;

	private string[] fld_954;

	private bool fld_955;

	protected static string fld_956;

	private static string fld_957;

	private static string fld_958;

	public T127()
	{
		if (7u != 0)
		{
			fld_955 = true;
		}
		if (2u != 0)
		{
			mth_537();
		}
		if (5u != 0)
		{
			mth_538();
		}
	}

	static T127()
	{
		if (8u != 0)
		{
			fld_956 = "bwbwbwbwb";
		}
		if (5u != 0)
		{
			fld_957 = "^[0-9A-Z\\-.$/\\+%\\*\\s]*$";
		}
		if (uint.MaxValue != 0)
		{
			fld_958 = "^[\\000-\\177]*$";
		}
	}

	public bool mth_531()
	{
		_ = 7;
		if (1 == 0)
		{
		}
		return fld_955;
	}

	public void mth_532(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_955 = flag;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!mth_21(mth_1189()))
		{
			throw new BarcodeException(11000);
		}
		if (4u != 0)
		{
			base.mth_1226();
		}
		mth_534();
	}

	protected virtual void mth_534()
	{
		string p_ = (string)fld_953['*'];
		string p_2 = fld_956;
		if (2u != 0)
		{
			mth_1229(p_, p_2);
		}
		double p_3 = mth_1193();
		if (2u != 0)
		{
			mth_1227(p_0: false, p_3);
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		for (; i < mth_1189().Length; i++)
		{
			if (fld_955)
			{
				string obj = fld_954[mth_1234(mth_1189()[i])];
				string text;
				if (uint.MaxValue != 0)
				{
					text = obj;
				}
				for (int j = 0; j < text.Length; j++)
				{
					mth_535(text[j]);
				}
			}
			else
			{
				mth_535(mth_1189()[i]);
			}
		}
		if (mth_1203())
		{
			try
			{
				char c = mth_536();
				mth_1229((string)fld_953[c], fld_956);
				mth_1227(p_0: false, mth_1193());
				mth_1188(c);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		mth_1229((string)fld_953['*'], fld_956);
		if (mth_1201())
		{
			string text2 = mth_1189();
			if (mth_1203() && mth_1199())
			{
				text2 += mth_1187().ToString();
			}
			if (mth_1197())
			{
				text2 = "*" + text2 + "*";
			}
			mth_1186(text2);
		}
	}

	private void mth_535(char p_0)
	{
		string p_1 = (string)fld_953[p_0];
		string p_2 = fld_956;
		if (4u != 0)
		{
			mth_1229(p_1, p_2);
		}
		double p_3 = mth_1193();
		if (4u != 0)
		{
			mth_1227(p_0: false, p_3);
		}
	}

	public virtual bool mth_21(string p_0)
	{
		_ = 6;
		if (1 == 0)
		{
		}
		if (fld_955)
		{
			_ = 6;
			if (1 == 0)
			{
			}
			return Regex.IsMatch(p_0, fld_958);
		}
		_ = 7;
		if (-1 == 0)
		{
		}
		return Regex.IsMatch(p_0, fld_957);
	}

	protected internal virtual char mth_536()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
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
			for (; i < mth_1189().Length; i++)
			{
				if (fld_955)
				{
					string obj = fld_954[mth_1234(mth_1189()[i])];
					string text;
					if (7u != 0)
					{
						text = obj;
					}
					for (int j = 0; j < text.Length; j++)
					{
						if (text[j] != '*')
						{
							num += "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%".IndexOf(text[j]);
						}
					}
				}
				else if (mth_1189()[i] != '*')
				{
					num += "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%".IndexOf(mth_1189()[i]);
				}
			}
			int num2 = num % 43;
			try
			{
				if (num2 > 42)
				{
					return '0';
				}
				return "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%"[num2];
			}
			catch
			{
				throw new BarcodeException(13000);
			}
		}
		throw new BarcodeException(13000);
	}

	private void mth_537()
	{
		Hashtable hashtable = new Hashtable();
		if (0 == 0)
		{
			fld_953 = hashtable;
		}
		fld_953.Add('0', "nnnwwnwnn");
		fld_953.Add('1', "wnnwnnnnw");
		fld_953.Add('2', "nnwwnnnnw");
		fld_953.Add('3', "wnwwnnnnn");
		fld_953.Add('4', "nnnwwnnnw");
		fld_953.Add('5', "wnnwwnnnn");
		fld_953.Add('6', "nnwwwnnnn");
		fld_953.Add('7', "nnnwnnwnw");
		fld_953.Add('8', "wnnwnnwnn");
		fld_953.Add('9', "nnwwnnwnn");
		fld_953.Add('A', "wnnnnwnnw");
		fld_953.Add('B', "nnwnnwnnw");
		fld_953.Add('C', "wnwnnwnnn");
		fld_953.Add('D', "nnnnwwnnw");
		fld_953.Add('E', "wnnnwwnnn");
		fld_953.Add('F', "nnwnwwnnn");
		fld_953.Add('G', "nnnnnwwnw");
		fld_953.Add('H', "wnnnnwwnn");
		fld_953.Add('I', "nnwnnwwnn");
		fld_953.Add('J', "nnnnwwwnn");
		fld_953.Add('K', "wnnnnnnww");
		fld_953.Add('L', "nnwnnnnww");
		fld_953.Add('M', "wnwnnnnwn");
		fld_953.Add('N', "nnnnwnnww");
		fld_953.Add('O', "wnnnwnnwn");
		fld_953.Add('P', "nnwnwnnwn");
		fld_953.Add('Q', "nnnnnnwww");
		fld_953.Add('R', "wnnnnnwwn");
		fld_953.Add('S', "nnwnnnwwn");
		fld_953.Add('T', "nnnnwnwwn");
		fld_953.Add('U', "wwnnnnnnw");
		fld_953.Add('V', "nwwnnnnnw");
		fld_953.Add('W', "wwwnnnnnn");
		fld_953.Add('X', "nwnnwnnnw");
		fld_953.Add('Y', "wwnnwnnnn");
		fld_953.Add('Z', "nwwnwnnnn");
		fld_953.Add('-', "nwnnnnwnw");
		fld_953.Add('.', "wwnnnnwnn");
		fld_953.Add(' ', "nwwnnnwnn");
		fld_953.Add('$', "nwnwnwnnn");
		fld_953.Add('/', "nwnwnnnwn");
		fld_953.Add('+', "nwnnnwnwn");
		fld_953.Add('%', "nnnwnwnwn");
		fld_953.Add('*', "nwnnwnwnn");
	}

	private void mth_538()
	{
		string[] array = new string[128]
		{
			"%U", "$A", "$B", "$C", "$D", "$E", "$F", "$G", "$H", "$I",
			"$J", "$K", "$L", "$M", "$N", "$O", "$P", "$Q", "$R", "$S",
			"$T", "$U", "$V", "$W", "$X", "$Y", "$Z", "%A", "%B", "%C",
			"%D", "%E", " ", "/A", "/B", "/C", "/D", "/E", "/F", "/G",
			"/H", "/I", "/J", "/K", "/L", "-", ".", "/O", "0", "1",
			"2", "3", "4", "5", "6", "7", "8", "9", "/Z", "%F",
			"%G", "%H", "%I", "%J", "%V", "A", "B", "C", "D", "E",
			"F", "G", "H", "I", "J", "K", "L", "M", "N", "O",
			"P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y",
			"Z", "%K", "%L", "%M", "%N", "%O", "%W", "+A", "+B", "+C",
			"+D", "+E", "+F", "+G", "+H", "+I", "+J", "+K", "+L", "+M",
			"+N", "+O", "+P", "+Q", "+R", "+S", "+T", "+U", "+V", "+W",
			"+X", "+Y", "+Z", "%P", "%Q", "%R", "%S", "%T"
		};
		if (7u != 0)
		{
			fld_954 = array;
		}
	}
}
