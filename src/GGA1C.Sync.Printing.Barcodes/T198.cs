using System;
using System.Collections;
using Neodynamic.SDK.Barcode;

internal class T198 : T125
{
	internal short fld_1400;

	public T198()
	{
		if (true)
		{
			fld_1400 = 2;
		}
	}

	protected override bool mth_1044()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			ArrayList arrayList = new ArrayList();
			if (2u != 0)
			{
				fld_1232 = arrayList;
			}
			fld_1232.Add(920);
			string fld_ = T181.mth_1282(T11.mth_75(mth_1189()), 2, fld_1400).fld_1328;
			string text;
			if (8u != 0)
			{
				text = fld_;
			}
			int num = text.Length / 8;
			int num2;
			if (2u != 0)
			{
				num2 = num;
			}
			byte[] array = new byte[num2];
			byte[] array2;
			if (8u != 0)
			{
				array2 = array;
			}
			int num3 = default;
			if (0 == 0)
			{
				num3 = 0;
			}
			while (num3 < num2)
			{
				array2[num3] = (byte)Convert.ToInt32(text.Substring(num3 * 8, 8), 2);
				int num4 = num3 + 1;
				if (true)
				{
					num3 = num4;
				}
			}
			fld_1232.AddRange(mth_1070(array2));
			int count = fld_1232.Count;
			int num5 = -1;
			for (int i = 0; i < 34; i++)
			{
				if (T125.fld_946[i][0] == fld_1400 && T125.fld_946[i][4] >= count)
				{
					num5 = i;
					break;
				}
			}
			if (num5 == -1)
			{
				throw new Exception();
			}
			fld_1226 = T125.fld_946[num5][0];
			fld_1225 = T125.fld_946[num5][1];
			mth_1225().Add("Pdf417Columns", fld_1226);
			mth_1225().Add("Pdf417Rows", fld_1225);
			int num6 = T125.fld_946[num5][4] - count;
			if (num6 > 0)
			{
				for (int j = 0; j < num6; j++)
				{
					fld_1232.Add(900);
				}
			}
			int p_ = T125.fld_946[num5][3];
			int[] p_2 = (int[])fld_1232.ToArray(typeof(int));
			fld_1232.AddRange(mth_1079(p_2, T125.fld_945, p_, T125.fld_946[num5][5]));
			mth_523((T217)(num5 + 1));
			return true;
		}
		return false;
	}
}
