using System.Text;
using Neodynamic.SDK.Barcode;

internal class T4 : T172
{
	private static string fld_13;

	public T4()
	{
		_ = -1;
		if (4 == 0)
		{
		}
	}

	static T4()
	{
		if (2u != 0)
		{
			fld_13 = "(^\\d{1}[0-4]\\d{18}$)|(^\\d{1}[0-4]\\d{23}$)|(^\\d{1}[0-4]\\d{27}$)|(^\\d{1}[0-4]\\d{29}$)";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_13))
		{
			throw new BarcodeException(11000);
		}
		if (3u != 0)
		{
			base.mth_1226();
		}
		mth_17();
	}

	protected virtual void mth_17()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = default;
		if (0 == 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num;
		if (true)
		{
			num = 0;
		}
		while (num < mth_1189().Length)
		{
			if (T110.mth_451(mth_1189()[num]))
			{
				stringBuilder2.Append(mth_1189()[num]);
			}
			int num2 = num + 1;
			if (7u != 0)
			{
				num = num2;
			}
		}
		string text = stringBuilder2.ToString();
		string text2;
		if (5u != 0)
		{
			text2 = text;
		}
		string p_ = text2.Substring(0, 20);
		string text3 = text2.Substring(20);
		string p_2 = default;
		if (0 == 0)
		{
			p_2 = text3;
		}
		string text4 = T14.mth_145(p_, p_2);
		string text5 = default;
		if (0 == 0)
		{
			text5 = text4;
		}
		if (text5 != null)
		{
			int i;
			if (2u != 0)
			{
				i = 0;
			}
			for (; i < text5.Length; i++)
			{
				mth_1241(text5[i]);
			}
		}
		if (mth_1201())
		{
			text2 = mth_1189().Substring(0, 2) + " " + mth_1189().Substring(2, 3) + " " + mth_1189().Substring(5, 6) + " " + mth_1189().Substring(11, 9);
			if (mth_1189().Length == 25)
			{
				text2 = text2 + " " + mth_1189().Substring(20, 5);
			}
			else if (mth_1189().Length == 29)
			{
				text2 = text2 + " " + mth_1189().Substring(20, 5) + " " + mth_1189().Substring(25, 4);
			}
			else if (mth_1189().Length == 31)
			{
				text2 = text2 + " " + mth_1189().Substring(20, 5) + " " + mth_1189().Substring(25, 4) + " " + mth_1189().Substring(29, 2);
			}
			mth_1186(text2);
		}
	}
}
