using System;

internal class T155 : T172
{
	private int fld_1243;

	public T155()
	{
		if (3u != 0)
		{
			fld_1243 = 10;
		}
	}

	public int mth_1083()
	{
		_ = 0;
		if (3 == 0)
		{
		}
		return fld_1243;
	}

	public void mth_1084(int p_0)
	{
		if (p_0 > 0)
		{
			if (true)
			{
				fld_1243 = p_0;
			}
			return;
		}
		throw new ArgumentException("USPS Horizontal Bars must be an integer greater than zero.");
	}

	internal override void mth_1226()
	{
		if (2u != 0)
		{
			base.mth_1226();
		}
		int num = 2 * mth_1083() - 1;
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = num;
		}
		bool flag;
		if (4u != 0)
		{
			flag = true;
		}
		for (int i = 0; i < num2; i++)
		{
			if (flag)
			{
				mth_1224().mth_485().Add(new T152(0.0, (double)i * mth_1193(), mth_1191(), mth_1193()));
			}
			flag = !flag;
		}
	}
}
