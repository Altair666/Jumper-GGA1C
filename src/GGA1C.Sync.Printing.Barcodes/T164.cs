internal class T164 : T105
{
	private bool fld_1271;

	public T164()
	{
		_ = 2;
		if (7 == 0)
		{
		}
	}

	public bool mth_1154()
	{
		_ = 3;
		if (1 == 0)
		{
		}
		return fld_1271;
	}

	public void mth_1155(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_1271 = flag;
		}
	}

	protected override void mth_378()
	{
		if (mth_1154())
		{
			string p_ = mth_1189();
			if (2u != 0)
			{
				T11.mth_115(p_);
			}
		}
		if (mth_1201() && string.IsNullOrEmpty(mth_1185()))
		{
			string p_2 = T11.mth_80(mth_1189());
			if (2u != 0)
			{
				mth_1186(p_2);
			}
		}
		if (uint.MaxValue != 0)
		{
			mth_368(p_0: true);
		}
		string text = T11.mth_75(mth_1189());
		mth_1190("~1" + text.Replace('È'.ToString(), "~1"));
		base.mth_378();
	}
}
