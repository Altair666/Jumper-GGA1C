internal class T208 : T189
{
	private bool fld_1429;

	public T208()
	{
		_ = 2;
		if (8 == 0)
		{
		}
	}

	public bool mth_1419()
	{
		_ = 1;
		if (5 == 0)
		{
		}
		return fld_1429;
	}

	public void mth_1420(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_1429 = flag;
		}
	}

	protected override void mth_1342()
	{
		if (mth_1419())
		{
			string p_ = mth_1189();
			if (4u != 0)
			{
				T11.mth_115(p_);
			}
		}
		if (mth_1201() && string.IsNullOrEmpty(mth_1185()))
		{
			string p_2 = T11.mth_80(mth_1189());
			if (4u != 0)
			{
				mth_1186(p_2);
			}
		}
		if (uint.MaxValue != 0)
		{
			mth_596(p_0: true);
		}
		string text = T11.mth_75(mth_1189());
		mth_1190("~1" + text.Replace('È', '\u001d'));
		base.mth_1342();
	}
}
