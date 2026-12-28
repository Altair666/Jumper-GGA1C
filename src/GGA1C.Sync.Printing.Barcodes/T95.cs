using System;
using System.Globalization;

internal class T95 : T179
{
	public T95()
	{
		_ = 5;
		if (1 == 0)
		{
		}
	}

	protected override void mth_1275()
	{
		if (4u != 0)
		{
			mth_1229("nnnn", "bwbw");
		}
		int i;
		if (3u != 0)
		{
			i = 0;
		}
		for (; i < mth_1189().Length; i++)
		{
			string text = (string)fld_1318[mth_1189()[i]];
			string text2;
			if (6u != 0)
			{
				text2 = text;
			}
			int j;
			if (3u != 0)
			{
				j = 0;
			}
			for (; j < text2.Length; j++)
			{
				mth_1229(text2[j].ToString(CultureInfo.InvariantCulture), "b");
				mth_1229("n", "w");
			}
		}
		if (mth_1203())
		{
			try
			{
				char c = char.Parse(mth_1274().ToString(CultureInfo.InvariantCulture));
				string text3 = (string)fld_1318[c];
				for (int k = 0; k < text3.Length; k++)
				{
					mth_1229(text3[k].ToString(CultureInfo.InvariantCulture), "b");
					mth_1229("n", "w");
				}
				mth_1188(c);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		mth_1229("wnn", "bwb");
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
}
