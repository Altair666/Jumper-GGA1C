using System.Text;
using Neodynamic.SDK.Barcode;

internal class T80 : T172
{
	private double fld_777;

	private double fld_778;

	private double fld_779;

	private string fld_780;

	internal static string[] fld_781;

	public T80()
	{
		if (0 == 0)
		{
			fld_777 = 0.019999999552965164;
		}
		if (6u != 0)
		{
			fld_778 = 0.05999999865889549;
		}
		if (5u != 0)
		{
			fld_779 = 0.03999999910593033;
		}
		fld_780 = string.Empty;
	}

	static T80()
	{
		string[] array = new string[30]
		{
			"3", "6", "7", "14", "15", "30", "31", "62", "63", "126",
			"127", "254", "255", "510", "511", "1022", "1023", "2046", "2047", "4094",
			"4095", "8190", "8191", "16382", "16383", "32766", "32767", "65534", "65535", "131070"
		};
		if (0 == 0)
		{
			fld_781 = array;
		}
	}

	public double mth_194()
	{
		_ = 5;
		if (-1 == 0)
		{
		}
		return fld_777;
	}

	public void mth_195(double p_0)
	{
		if (true)
		{
			fld_777 = p_0;
		}
	}

	public double mth_196()
	{
		_ = -1;
		if (7 == 0)
		{
		}
		return fld_778;
	}

	public void mth_197(double p_0)
	{
		if (true)
		{
			fld_778 = p_0;
		}
	}

	public double mth_198()
	{
		_ = 1;
		if (1 == 0)
		{
		}
		return fld_779;
	}

	public void mth_199(double p_0)
	{
		if (7u != 0)
		{
			fld_779 = p_0;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!mth_201(mth_1189()))
		{
			throw new BarcodeException(11000);
		}
		if (uint.MaxValue != 0)
		{
			base.mth_1226();
		}
		mth_202();
	}

	public bool mth_201(string p_0)
	{
		try
		{
			int num = int.Parse(p_0);
			int num2;
			if (4u != 0)
			{
				num2 = num;
			}
			if (num2 < 3 || num2 > 131070)
			{
				if (3u != 0)
				{
					return false;
				}
			}
			else
			{
				if (T172.mth_1237(fld_781, p_0) <= -1)
				{
					return true;
				}
				if (true)
				{
					return false;
				}
			}
		}
		catch
		{
			return false;
		}
		bool result;
		return result;
	}

	protected virtual void mth_202()
	{
		string p_ = mth_1189();
		if (uint.MaxValue != 0)
		{
			mth_203(p_);
		}
		int num = fld_780.Length - 1;
		int num2;
		if (2u != 0)
		{
			num2 = num;
		}
		while (num2 >= 0)
		{
			char c = fld_780[num2];
			char c2;
			if (7u != 0)
			{
				c2 = c;
			}
			double p_2;
			bool p_3;
			switch (c2)
			{
			case '1':
				p_2 = mth_194();
				p_3 = true;
				break;
			case '2':
				p_2 = mth_196();
				p_3 = true;
				break;
			default:
				p_2 = mth_198();
				p_3 = false;
				break;
			}
			mth_1227(p_3, p_2);
			num2--;
		}
		if (mth_1201())
		{
			mth_1186(mth_1189());
		}
	}

	private void mth_203(string p_0)
	{
		int num = int.Parse(p_0);
		int num2 = default;
		if (0 == 0)
		{
			num2 = num;
		}
		if (num2 < 3 || num2 > 131070)
		{
			throw new BarcodeException(11000);
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (3u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		if (7u != 0)
		{
			int num3 = 0;
		}
		while (num2 > 0)
		{
			int num3;
			if (num2 % 2 == 0)
			{
				stringBuilder2.Append('2');
				num3 = 2;
			}
			else
			{
				stringBuilder2.Append('1');
				num3 = 1;
			}
			num2 = (num2 - num3) / 2;
			if (num2 > 0)
			{
				stringBuilder2.Append('0');
			}
		}
		fld_780 = stringBuilder2.ToString();
	}
}
