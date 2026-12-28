using System.Text;
using Neodynamic.SDK.Barcode;

internal class T210 : T105
{
	private bool fld_1432;

	private bool fld_1433;

	private string fld_1434;

	public T210()
	{
		if (4u != 0)
		{
			fld_1432 = true;
		}
		string empty = string.Empty;
		if (true)
		{
			fld_1434 = empty;
		}
	}

	public bool mth_1427()
	{
		_ = 0;
		if (1 == 0)
		{
		}
		return fld_1432;
	}

	public void mth_1428(bool p_0)
	{
		bool flag = p_0;
		if (8u != 0)
		{
			fld_1432 = flag;
		}
	}

	public bool mth_1429()
	{
		_ = 8;
		if (5 == 0)
		{
		}
		return fld_1433;
	}

	public void mth_1430(bool p_0)
	{
		bool flag = p_0;
		if (8u != 0)
		{
			fld_1433 = flag;
		}
	}

	public override string mth_1189()
	{
		_ = 8;
		if (1 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		string text = T166.mth_1160(p_0, "+/");
		if (uint.MaxValue != 0)
		{
			fld_1434 = text;
		}
		if (T172.mth_1250(fld_1434, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))((([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})/){1,}(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1434, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1434, "^1(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1434, "^((2([A-Z0-9]{1,15}))|(2([A-Z0-9]{1,15})(([A-Z0-9]{1})|(\\.|-|\\s|\\$|/|\\+|%))))$"))
		{
			string p_1 = fld_1434;
			if (4u != 0)
			{
				base.mth_1190(p_1);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_378()
	{
		StringBuilder stringBuilder = new StringBuilder("+/");
		StringBuilder stringBuilder2;
		if (4u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		stringBuilder2.Append(fld_1434);
		stringBuilder2.Append(T166.mth_1157(stringBuilder2.ToString()));
		string p_ = stringBuilder2.ToString();
		if (uint.MaxValue != 0)
		{
			base.mth_1190(p_);
		}
		if (mth_1429())
		{
			char c;
			if (4u != 0)
			{
				c = '\u001e';
			}
			char c2 = '\u001d';
			char c3 = '\u0004';
			base.mth_1190("[)>" + c + "06" + c2 + base.mth_1189() + c + c3);
		}
		base.mth_378();
		if (mth_1201())
		{
			base.mth_1190("*" + base.mth_1189() + "*");
			if (fld_1432)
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
