using System.Text;
using Neodynamic.SDK.Barcode;

internal class T120 : T172
{
	private static string fld_934;

	private string[] fld_935;

	public T120()
	{
		string[] array = new string[10] { "1313150613", "0713131313", "0417131313", "1506131313", "0413171313", "17171313", "1315061313", "0413131713", "17131713", "13171713" };
		if (6u != 0)
		{
			fld_935 = array;
		}
	}

	static T120()
	{
		if (4u != 0)
		{
			fld_934 = "^(([0-9]{6})|([0-9]{3}\\-[0-9]{3})|([0-9]{1,6}))$";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_934))
		{
			throw new BarcodeException(11000);
		}
		if (true)
		{
			base.mth_1226();
		}
		mth_502();
	}

	protected virtual void mth_502()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = default;
		if (0 == 0)
		{
			stringBuilder2 = stringBuilder;
		}
		string text = mth_1189().Replace("-", string.Empty).PadRight(6, '0');
		string text2;
		if (7u != 0)
		{
			text2 = text;
		}
		int num;
		if (3u != 0)
		{
			num = 0;
		}
		int i;
		if (3u != 0)
		{
			i = 0;
		}
		for (; i < 6; i++)
		{
			num += (byte)text2[i] - 48;
		}
		int num2 = 10 - num % 10;
		if (num2 == 10)
		{
			num2 = 0;
		}
		text2 += num2;
		for (i = 5; i >= 0; i--)
		{
			stringBuilder2.Append(fld_935[(byte)text2[i] - 48]);
		}
		stringBuilder2.Append(fld_935[(byte)text2[6] - 48]);
		bool flag = true;
		for (i = 0; i < stringBuilder2.Length; i++)
		{
			if (stringBuilder2[i] == '0')
			{
				mth_1227(p_0: false, mth_1193() * (double)((byte)stringBuilder2[i] - 48));
			}
			else
			{
				mth_1227(flag, mth_1193() * (double)((byte)stringBuilder2[i] - 48));
			}
			flag = !flag;
		}
		if (mth_1201())
		{
			mth_1186(mth_1189());
		}
	}
}
