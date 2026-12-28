using System.Text.RegularExpressions;

internal class T84 : T11
{
	private static string fld_794;

	public T84()
	{
		_ = 3;
		if (-1 == 0)
		{
		}
	}

	static T84()
	{
		if (7u != 0)
		{
			fld_794 = "^[A-Z]{4}[0-9A-Z]*$";
		}
	}

	public override bool mth_19(string p_0)
	{
		_ = 7;
		if (7 == 0)
		{
		}
		return Regex.IsMatch(p_0, fld_794);
	}

	protected override void mth_74()
	{
		string p_ = "9012K" + mth_1189();
		if (true)
		{
			base.mth_1190(p_);
		}
		if (6u != 0)
		{
			base.mth_74();
		}
		if (mth_1201())
		{
			string text = base.mth_1189();
			char c;
			if (true)
			{
				c = 'È';
			}
			string text2 = text.Replace(c.ToString(), string.Empty);
			fld_43 = string.Format("{0} {1}", new object[2]
			{
				"(" + text2.Substring(0, 5) + ")",
				text2.Substring(5)
			});
			mth_1186(fld_43);
		}
	}
}
