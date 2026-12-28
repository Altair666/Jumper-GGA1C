using Neodynamic.SDK.Barcode;

internal class T85 : T3
{
	private string fld_795;

	public T85()
	{
		string empty = string.Empty;
		if (3u != 0)
		{
			fld_795 = empty;
		}
		if (4u != 0)
		{
			mth_1204(p_0: true);
		}
		if (7u != 0)
		{
			mth_7(T214.fld_1691);
		}
	}

	public override string mth_1189()
	{
		_ = 0;
		if (6 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (T172.mth_1250(p_0, "^(R[A-Y]{1}|NN|LX|VV)(\\d{8}|\\d{9})([A-Z]{2})$"))
		{
			if (true)
			{
				fld_795 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				base.mth_1190(p_0);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_11()
	{
		if (fld_795.Length == 12)
		{
			int num = T172.mth_1249(fld_795.Substring(2, 8));
			int num2;
			if (7u != 0)
			{
				num2 = num;
			}
			string text = fld_795.Substring(0, 10) + num2 + fld_795.Substring(10, 2);
			if (uint.MaxValue != 0)
			{
				fld_795 = text;
			}
		}
		string p_ = "Ê" + fld_795.Substring(0, 2) + "Ë" + fld_795.Substring(2, 8) + "Ê" + fld_795.Substring(10, 3);
		if (3u != 0)
		{
			base.mth_1190(p_);
		}
		if (6u != 0)
		{
			base.mth_11();
		}
		if (mth_1201())
		{
			mth_1186(fld_795.Substring(0, 2) + " " + fld_795.Substring(2, 2) + " " + fld_795.Substring(4, 3) + " " + fld_795.Substring(7, 3) + " " + fld_795.Substring(10, 3));
		}
	}
}
