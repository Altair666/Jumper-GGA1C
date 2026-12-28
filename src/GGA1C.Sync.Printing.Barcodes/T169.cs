using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T169 : T172
{
	internal static string fld_1281;

	private double[] fld_1282;

	private double[] fld_1283;

	public T169()
	{
		if (2u != 0)
		{
			mth_1202(p_0: false);
		}
	}

	static T169()
	{
		if (0 == 0)
		{
			fld_1281 = "^[0-9A-D\\s\\[\\]#$-@]*$";
		}
	}

	public double[] mth_1172()
	{
		_ = 1;
		if (6 == 0)
		{
		}
		return fld_1282;
	}

	public void mth_1173(double[] p_0)
	{
		if (5u != 0)
		{
			fld_1282 = p_0;
		}
	}

	public double[] mth_1174()
	{
		_ = 8;
		if (-1 == 0)
		{
		}
		return fld_1283;
	}

	public void mth_1175(double[] p_0)
	{
		if (6u != 0)
		{
			fld_1283 = p_0;
		}
	}

	public override string mth_1189()
	{
		_ = 5;
		if (4 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		string p_1 = p_0.ToUpper();
		if (2u != 0)
		{
			base.mth_1190(p_1);
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!mth_1179(mth_1189()))
		{
			throw new BarcodeException(11000);
		}
		if (3u != 0)
		{
			base.mth_1226();
		}
		if (5u != 0)
		{
			mth_1180();
		}
	}

	public bool mth_1179(string p_0)
	{
		_ = 8;
		if (4 == 0)
		{
		}
		return Regex.IsMatch(p_0, fld_1281);
	}

	protected void mth_1180()
	{
		double num;
		if (true)
		{
			num = 0.0;
		}
		if (6u != 0)
		{
			double num2 = 0.0;
		}
		double num3 = ((mth_1191() > 0.0) ? mth_1191() : 0.11699999999999999);
		double num4;
		if (6u != 0)
		{
			num4 = num3;
		}
		int length = mth_1189().Length;
		int num5;
		if (2u != 0)
		{
			num5 = length;
		}
		double[] array = new double[num5];
		double[] array2;
		if (uint.MaxValue != 0)
		{
			array2 = array;
		}
		if (fld_1282 != null && fld_1282.Length != 0)
		{
			for (int i = 0; i < fld_1282.Length; i++)
			{
				if (i < num5)
				{
					array2[i] = fld_1282[i];
				}
			}
			if (fld_1282.Length < num5)
			{
				for (int j = fld_1282.Length; j < num5; j++)
				{
					array2[j] = fld_1282[fld_1282.Length - 1];
				}
			}
		}
		double[] array3 = new double[num5];
		if (fld_1283 != null && fld_1283.Length != 0)
		{
			for (int k = 0; k < fld_1283.Length; k++)
			{
				if (k < num5)
				{
					array3[k] = fld_1283[k];
				}
			}
			if (fld_1283.Length < num5)
			{
				for (int l = fld_1283.Length; l < num5; l++)
				{
					array3[l] = fld_1283[fld_1283.Length - 1];
				}
			}
		}
		for (int m = 0; m < num5; m++)
		{
			double num2 = ((array2[m] > 0.0) ? array2[m] : 0.091);
			mth_1224().mth_485().Add(new T152(num, 0.0, num2, num4));
			num += ((array3[m] != 0.0) ? array3[m] : 0.125);
		}
	}

	public override bool mth_1251()
	{
		return true;
	}
}
