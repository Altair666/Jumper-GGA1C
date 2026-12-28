using System.Text.RegularExpressions;

internal class T6 : T11
{
	private static string fld_15;

	public T6()
	{
		_ = -1;
		if (7 == 0)
		{
		}
	}

	static T6()
	{
		if (6u != 0)
		{
			fld_15 = "(^\\d{16}$)|(^\\d{17}$)";
		}
	}

	public override bool mth_19(string p_0)
	{
		if (Regex.IsMatch(p_0, fld_15))
		{
			if (p_0.Length == 16)
			{
				return mth_1203();
			}
			int num = T172.mth_1242(p_0.Substring(0, 16));
			int num2;
			if (7u != 0)
			{
				num2 = num;
			}
			return num2.ToString() == p_0.Substring(16, 1);
		}
		return false;
	}

	protected override void mth_74()
	{
		if (mth_1189().Length == 16)
		{
			string text = mth_1189();
			int num = T172.mth_1245(mth_1189());
			int num2;
			if (7u != 0)
			{
				num2 = num;
			}
			string p_ = text + num2;
			if (5u != 0)
			{
				base.mth_1190(p_);
			}
		}
		string p_2 = "402" + mth_1189();
		if (8u != 0)
		{
			base.mth_1190(p_2);
		}
		base.mth_74();
		if (mth_1201())
		{
			string text2 = base.mth_1189().Replace('È'.ToString(), string.Empty);
			fld_43 = string.Format("{0} {1}", new object[2]
			{
				"(" + text2.Substring(0, 3) + ")",
				text2.Substring(3)
			});
			mth_1186(fld_43);
		}
	}
}
