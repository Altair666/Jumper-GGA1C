using System.Text.RegularExpressions;

internal class T89 : T11
{
	private static string fld_800;

	public T89()
	{
		_ = 2;
		if (1 == 0)
		{
		}
	}

	static T89()
	{
		if (7u != 0)
		{
			fld_800 = "^(96(\\d{19}|\\d{20}))$";
		}
	}

	public override bool mth_19(string p_0)
	{
		_ = -1;
		if (6 == 0)
		{
		}
		return Regex.IsMatch(p_0, fld_800);
	}

	protected override void mth_74()
	{
		string text = mth_1189();
		string p_ = default;
		if (0 == 0)
		{
			p_ = text;
		}
		if (mth_1189().Length == 21)
		{
			string text2 = mth_1189();
			int num = T172.mth_1242(mth_1189().Substring(7));
			int num2;
			if (6u != 0)
			{
				num2 = num;
			}
			string p_2 = text2 + num2;
			if (3u != 0)
			{
				base.mth_1190(p_2);
			}
		}
		else
		{
			base.mth_1190(mth_1189());
		}
		base.mth_74();
		base.mth_1190(p_);
		if (mth_1201())
		{
			fld_43 = string.Format("({0}) {1} {2}", new object[3]
			{
				base.mth_1189().Substring(0, 7),
				base.mth_1189().Substring(7, 7),
				base.mth_1189().Substring(14)
			});
			mth_1186(fld_43);
		}
	}
}
