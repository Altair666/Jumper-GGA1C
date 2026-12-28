using System;
using System.Collections;
using Neodynamic.SDK.Barcode;

internal class T5 : T154
{
	internal int fld_14;

	public T5()
	{
		_ = 2;
		if (false)
		{
		}
	}

	protected override bool mth_1044()
	{
		int num = (fld_14 * 11 + 22 - 1 - 5) / 17 - 4;
		int num2;
		if (8u != 0)
		{
			num2 = num;
		}
		if (num2 < 1)
		{
			throw new ArgumentException();
		}
		T181.T183 t = T181.mth_1282(T11.mth_75(mth_1189()), 3, (short)num2);
		T181.T183 t2 = default;
		if (0 == 0)
		{
			t2 = t;
		}
		int num3 = num2 * t2.fld_1330 - t2.fld_1331;
		int num4;
		if (5u != 0)
		{
			num4 = num3;
		}
		ArrayList arrayList = new ArrayList();
		if (5u != 0)
		{
			fld_1232 = arrayList;
		}
		fld_1232.Add(num4);
		fld_1232.Add(920);
		string fld_ = t2.fld_1328;
		string text;
		if (2u != 0)
		{
			text = fld_;
		}
		int num5 = text.Length / 8;
		int num6;
		if (3u != 0)
		{
			num6 = num5;
		}
		byte[] array = new byte[num6];
		for (int i = 0; i < num6; i++)
		{
			array[i] = (byte)Convert.ToInt32(text.Substring(i * 8, 8), 2);
		}
		fld_1232.AddRange(mth_1070(array));
		int count = fld_1232.Count;
		int fld_2 = t2.fld_1331;
		int num7 = 0;
		for (num7 = 0; num7 <= 8 && (int)Math.Pow(2.0, num7 + 1) != fld_2; num7++)
		{
		}
		mth_1027((T219)num7);
		fld_1226 = num2;
		fld_1225 = t2.fld_1330;
		mth_1225().Add("Pdf417Columns", fld_1226);
		mth_1225().Add("Pdf417Rows", fld_1225);
		if (fld_1225 * fld_1226 > 928)
		{
			return false;
		}
		int num8 = num4 - count;
		if (num8 > 0)
		{
			for (int j = 0; j < num8; j++)
			{
				fld_1232.Add(900);
			}
		}
		int[] p_ = (int[])fld_1232.ToArray(typeof(int));
		fld_1232.AddRange(mth_1079(p_, T154.fld_1223, fld_2, num7));
		return true;
	}
}
