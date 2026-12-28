using System.Text;
using Neodynamic.SDK.Barcode;

internal class T17 : T189
{
	private bool fld_72;

	private bool fld_73;

	private string fld_74;

	public T17()
	{
		if (2u != 0)
		{
			fld_72 = true;
		}
		string empty = string.Empty;
		if (4u != 0)
		{
			fld_74 = empty;
		}
	}

	public bool mth_154()
	{
		_ = -1;
		if (8 == 0)
		{
		}
		return fld_72;
	}

	public void mth_155(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_72 = flag;
		}
	}

	public bool mth_156()
	{
		_ = 6;
		if (7 == 0)
		{
		}
		return fld_73;
	}

	public void mth_157(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_73 = flag;
		}
	}

	public override string mth_1189()
	{
		_ = 1;
		if (4 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		string text = T166.mth_1160(p_0, "+/");
		if (4u != 0)
		{
			fld_74 = text;
		}
		if (T172.mth_1250(fld_74, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))((([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})/){1,}(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_74, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_74, "^1(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_74, "^((2([A-Z0-9]{1,15}))|(2([A-Z0-9]{1,15})(([A-Z0-9]{1})|(\\.|-|\\s|\\$|/|\\+|%))))$"))
		{
			string p_1 = fld_74;
			if (5u != 0)
			{
				base.mth_1190(p_1);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_1342()
	{
		StringBuilder stringBuilder = new StringBuilder("+/");
		StringBuilder stringBuilder2 = default;
		if (0 == 0)
		{
			stringBuilder2 = stringBuilder;
		}
		stringBuilder2.Append(fld_74);
		stringBuilder2.Append(T166.mth_1157(stringBuilder2.ToString()));
		string p_ = stringBuilder2.ToString();
		if (3u != 0)
		{
			base.mth_1190(p_);
		}
		if (mth_156())
		{
			char c;
			if (8u != 0)
			{
				c = '\u001e';
			}
			char c2 = '\u001d';
			char c3 = '\u0004';
			base.mth_1190("[)>" + c + "06" + c2 + base.mth_1189() + c + c3);
		}
		base.mth_1342();
		if (mth_1201())
		{
			base.mth_1190("*" + base.mth_1189() + "*");
			if (fld_72)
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
