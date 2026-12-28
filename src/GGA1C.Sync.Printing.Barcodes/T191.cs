using System.Text;
using Neodynamic.SDK.Barcode;

internal class T191 : T101
{
	private bool fld_1387;

	private bool fld_1388;

	private string fld_1389;

	public T191()
	{
		if (4u != 0)
		{
			fld_1387 = true;
		}
		string empty = string.Empty;
		if (2u != 0)
		{
			fld_1389 = empty;
		}
	}

	public bool mth_1363()
	{
		_ = 2;
		if (5 == 0)
		{
		}
		return fld_1387;
	}

	public void mth_1364(bool p_0)
	{
		bool flag = p_0;
		if (2u != 0)
		{
			fld_1387 = flag;
		}
	}

	public bool mth_1365()
	{
		_ = 6;
		if (1 == 0)
		{
		}
		return fld_1388;
	}

	public void mth_1366(bool p_0)
	{
		bool flag = p_0;
		if (2u != 0)
		{
			fld_1388 = flag;
		}
	}

	public override string mth_1189()
	{
		_ = 4;
		if (1 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		string text = T166.mth_1160(p_0, "+/");
		if (0 == 0)
		{
			fld_1389 = text;
		}
		if (T172.mth_1250(fld_1389, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))((([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})/){1,}(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1389, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1389, "^1(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1389, "^((2([A-Z0-9]{1,15}))|(2([A-Z0-9]{1,15})(([A-Z0-9]{1})|(\\.|-|\\s|\\$|/|\\+|%))))$"))
		{
			string p_1 = fld_1389;
			if (3u != 0)
			{
				base.mth_1190(p_1);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_346()
	{
		StringBuilder stringBuilder = new StringBuilder("+/");
		StringBuilder stringBuilder2;
		if (6u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		stringBuilder2.Append(fld_1389);
		stringBuilder2.Append(T166.mth_1157(stringBuilder2.ToString()));
		string p_ = stringBuilder2.ToString();
		if (true)
		{
			base.mth_1190(p_);
		}
		if (mth_1365())
		{
			char c = default;
			if (0 == 0)
			{
				c = '\u001e';
			}
			char c2 = '\u001d';
			char c3 = '\u0004';
			base.mth_1190("[)>" + c + "06" + c2 + base.mth_1189() + c + c3);
		}
		base.mth_346();
		if (mth_1201())
		{
			base.mth_1190("*" + base.mth_1189() + "*");
			if (fld_1387)
			{
				mth_1186(T166.mth_1159(base.mth_1189()));
			}
			else
			{
				mth_1186(base.mth_1189());
			}
		}
	}
}
