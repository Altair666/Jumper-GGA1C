using System;
using System.Globalization;

internal class T212 : T179
{
	public T212()
	{
		_ = 6;
		if (4 == 0)
		{
		}
	}

	protected override void mth_1275()
	{
		if (8u != 0)
		{
			mth_1229("wnnnn", "bwbwb");
		}
		if (4u != 0)
		{
			mth_1229("n", "w");
		}
		int i;
		if (uint.MaxValue != 0)
		{
			i = 0;
		}
		for (; i < mth_1189().Length; i++)
		{
			mth_1229((string)fld_1318[mth_1189()[i]], "bwbwb");
			mth_1229("n", "w");
		}
		if (mth_1203())
		{
			try
			{
				char c = char.Parse(mth_1274().ToString(CultureInfo.InvariantCulture));
				mth_1229((string)fld_1318[c], "bwbwb");
				mth_1229("n", "w");
				mth_1188(c);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		mth_1229("wnnnn", "bwbwb");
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
