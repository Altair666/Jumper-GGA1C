using System;
using System.Globalization;

internal class T15 : T179
{
	public T15()
	{
		_ = 1;
		if (4 == 0)
		{
		}
	}

	protected override void mth_1275()
	{
		if (mth_1189().Length % 2 == 0)
		{
			if (mth_1203())
			{
				mth_1190("0" + mth_1189());
			}
		}
		else if (!mth_1203())
		{
			mth_1190("0" + mth_1189());
		}
		string text2;
		if (mth_1203())
		{
			try
			{
				int num = mth_1274();
				int num2;
				if (4u != 0)
				{
					num2 = num;
				}
				char c = char.Parse(num2.ToString(CultureInfo.InvariantCulture));
				char c2;
				if (2u != 0)
				{
					c2 = c;
				}
				string text = mth_1189() + c2;
				if (4u != 0)
				{
					text2 = text;
				}
				object p_ = c2;
				if (3u != 0)
				{
					mth_1188(p_);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		else
		{
			text2 = mth_1189();
		}
		mth_1229("nnnn", "bwbw");
		for (int i = 0; i < text2.Length; i += 2)
		{
			string text3 = (string)fld_1318[text2[i]];
			string text4 = (string)fld_1318[text2[i + 1]];
			for (int j = 0; j < 5; j++)
			{
				mth_1229(text3[j].ToString(CultureInfo.InvariantCulture), "b");
				mth_1229(text4[j].ToString(CultureInfo.InvariantCulture), "w");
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
