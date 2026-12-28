using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T170 : T127
{
	public T170()
	{
		if (2u != 0)
		{
			mth_1204(p_0: false);
		}
		if (6u != 0)
		{
			mth_1196(3.0);
		}
		if (8u != 0)
		{
			mth_1192(0.2);
		}
	}

	public override string mth_1189()
	{
		_ = 7;
		if (5 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (Regex.IsMatch(p_0, "(^\\d{19}$)|(^\\d{5}-\\d{6}-\\d{6}-\\d{2}$)"))
		{
			string text = p_0.Replace("-", string.Empty);
			string p_1;
			if (6u != 0)
			{
				p_1 = text;
			}
			if (4u != 0)
			{
				base.mth_1190(p_1);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_534()
	{
		if (4u != 0)
		{
			base.mth_534();
		}
		if (mth_1201())
		{
			string p_ = "ESN " + mth_1189().Substring(0, 5) + "-" + mth_1189().Substring(5, 6) + "-" + mth_1189().Substring(11, 6) + "-" + mth_1189().Substring(17, 2);
			if (3u != 0)
			{
				mth_1186(p_);
			}
		}
	}
}
