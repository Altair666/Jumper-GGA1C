using System.Text;
using Neodynamic.SDK.Barcode;

internal class T18 : T172
{
	private static string fld_75;

	private string[] fld_76;

	public T18()
	{
		string[] array = new string[19]
		{
			"FFT", "FDA", "DFA", "FAD", "FTF", "DAF", "AFD", "ADF", "TFF", "FTT",
			"TFT", "DAT", "DTA", "ADT", "TDA", "ATD", "TAD", "TTF", "FFF"
		};
		if (uint.MaxValue != 0)
		{
			fld_76 = array;
		}
	}

	static T18()
	{
		if (3u != 0)
		{
			fld_75 = "^(([0-9]{7})|([0-9]{3}\\-[0-9]{4}))[0-9A-Z\\-]{0,13}$";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_75))
		{
			throw new BarcodeException(11000);
		}
		if (3u != 0)
		{
			base.mth_1226();
		}
		mth_162();
	}

	protected virtual void mth_162()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = default;
		if (0 == 0)
		{
			stringBuilder2 = stringBuilder;
		}
		char value;
		if (2u != 0)
		{
			value = '0';
		}
		char[] array = new char[23];
		char[] array2;
		if (4u != 0)
		{
			array2 = array;
		}
		string text = mth_1189().ToUpperInvariant();
		string text2;
		if (2u != 0)
		{
			text2 = text;
		}
		if (text2[3] == '-')
		{
			string text3 = text2.Remove(3);
			if (3u != 0)
			{
				text2 = text3;
			}
		}
		if (text2[7] == '-')
		{
			string text4 = text2.Remove(7);
			if (8u != 0)
			{
				text2 = text4;
			}
		}
		int num;
		if (true)
		{
			num = 0;
		}
		while (num < 20)
		{
			array2[num] = 'd';
			int num2 = num + 1;
			if (3u != 0)
			{
				num = num2;
			}
		}
		if (7u != 0)
		{
			num = 0;
		}
		int num3 = 0;
		do
		{
			if ((text2[num] >= '0' && text2[num] <= '9') || text2[num] == '-')
			{
				array2[num3] = text2[num];
				num3++;
			}
			else
			{
				if (text2[num] >= 'A' && text2[num] <= 'J')
				{
					array2[num3] = 'a';
					array2[num3 + 1] = (char)(text2[num] - 65 + 48);
					num3 += 2;
				}
				if (text2[num] >= 'K' && text2[num] <= 'T')
				{
					array2[num3] = 'b';
					array2[num3 + 1] = (char)(text2[num] - 75 + 48);
					num3 += 2;
				}
				if (text2[num] >= 'U' && text2[num] <= 'Z')
				{
					array2[num3] = 'c';
					array2[num3 + 1] = (char)(text2[num] - 85 + 48);
					num3 += 2;
				}
			}
			num++;
		}
		while (num < text2.Length && num3 < 20);
		stringBuilder2.Append("FD");
		int num4 = 0;
		for (num = 0; num < 20; num++)
		{
			stringBuilder2.Append(fld_76["1234567890-abcdefgh".IndexOf(array2[num])]);
			num4 += "0123456789-abcdefgh".IndexOf(array2[num]);
		}
		int num5 = 19 - num4 % 19;
		if (num5 == 19)
		{
			num5 = 0;
		}
		if (num5 <= 9)
		{
			value = (char)(num5 + 48);
		}
		if (num5 == 10)
		{
			value = '-';
		}
		if (num5 >= 11)
		{
			value = (char)(num5 - 11 + 97);
		}
		stringBuilder2.Append(fld_76["1234567890-abcdefgh".IndexOf(value)]);
		stringBuilder2.Append("DF");
		for (num = 0; num < stringBuilder2.Length; num++)
		{
			mth_1241(stringBuilder2[num]);
		}
		if (mth_1201())
		{
			mth_1186(mth_1189());
		}
	}
}
