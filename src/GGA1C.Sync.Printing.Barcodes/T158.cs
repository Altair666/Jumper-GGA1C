internal class T158 : T105
{
	public T158()
	{
		_ = 4;
		if (4 == 0)
		{
		}
	}

	protected override void mth_378()
	{
		if (uint.MaxValue != 0)
		{
			base.mth_378();
		}
		double num = mth_361() * 5.0;
		double num2;
		if (5u != 0)
		{
			num2 = num;
		}
		if (mth_1221() != 0.0)
		{
			double num3 = (mth_361() - mth_1221()) * 5.0;
			if (2u != 0)
			{
				num2 = num3;
			}
		}
		T123 t = mth_1224().mth_486();
		T119 t2 = new T119();
		t2.mth_485().Add(new T152(0.0, 0.0, mth_361() - mth_1221(), t.mth_514()));
		t2.mth_485().Add(new T152(mth_361() * 2.0, 0.0, mth_361() - mth_1221(), t.mth_514()));
		foreach (T152 item2 in fld_1299.mth_485())
		{
			T152 item = default;
			item.mth_1017(item2.mth_1016());
			item.mth_1015(item2.mth_1014());
			item.mth_1013(item2.mth_1012());
			item.mth_1011(item2.mth_1010());
			item.mth_1009(item2.mth_1008() + num2);
			t2.mth_485().Add(item);
		}
		mth_1223(t2);
	}
}
