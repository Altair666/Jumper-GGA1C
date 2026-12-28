using Neodynamic.SDK.Barcode;

internal class T148 : T105
{
	private string fld_1051;

	private string fld_1052;

	private T216 fld_1053;

	public T148()
	{
		string empty = string.Empty;
		if (true)
		{
			fld_1051 = empty;
		}
		string empty2 = string.Empty;
		if (3u != 0)
		{
			fld_1052 = empty2;
		}
	}

	public T216 mth_687()
	{
		_ = -1;
		if (5 == 0)
		{
		}
		return fld_1053;
	}

	public void mth_688(T216 p_0)
	{
		if (4u != 0)
		{
			fld_1053 = p_0;
		}
	}

	public override string mth_1189()
	{
		_ = 1;
		if (-1 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		T216 t = fld_1053;
		int num;
		if (8u != 0)
		{
			num = (int)t;
		}
		if (T172.mth_1250(p_0, T168.fld_1279[num]))
		{
			if (4u != 0)
			{
				fld_1052 = p_0;
			}
			if (0 == 0)
			{
				base.mth_1190(p_0);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_378()
	{
		T216 t = fld_1053;
		int num;
		if (true)
		{
			num = (int)t;
		}
		if (T168.fld_1277[num])
		{
			string text = fld_1052;
			string p_;
			if (7u != 0)
			{
				p_ = text;
			}
			if (num == 0)
			{
				string text2 = fld_1052.Substring(0, fld_1052.Length - 2);
				if (uint.MaxValue != 0)
				{
					p_ = text2;
				}
			}
			string text3 = T168.mth_1166(p_);
			if (5u != 0)
			{
				fld_1051 = text3;
			}
		}
		base.mth_1190(T168.fld_1278[num] + fld_1052);
		base.mth_378();
		if (mth_1201())
		{
			string format = "{0}";
			if (num == 0)
			{
				format = "{0} {1} {2} {3}  {4}";
				string text4 = fld_1052 + fld_1051;
				mth_1186(string.Format(format, text4.Substring(0, 5), text4.Substring(5, 2), text4.Substring(7, 6), text4.Substring(13, 2), text4.Substring(15, 1)));
			}
			else if (T168.fld_1277[num])
			{
				format = "{0}  {1}";
				mth_1186(string.Format(format, new object[2] { fld_1052, fld_1051 }));
			}
			else
			{
				mth_1186(string.Format(format, fld_1052 + fld_1051));
			}
		}
	}
}
