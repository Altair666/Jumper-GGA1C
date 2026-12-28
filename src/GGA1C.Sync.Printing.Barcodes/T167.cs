using System.Text;
using Neodynamic.SDK.Barcode;

internal class T167 : T3
{
	private bool fld_1273;

	private string fld_1274;

	public T167()
	{
		if (6u != 0)
		{
			fld_1273 = true;
		}
		string empty = string.Empty;
		if (4u != 0)
		{
			fld_1274 = empty;
		}
	}

	public bool mth_1161()
	{
		_ = 0;
		if (5 == 0)
		{
		}
		return fld_1273;
	}

	public void mth_1162(bool p_0)
	{
		bool flag = p_0;
		if (3u != 0)
		{
			fld_1273 = flag;
		}
	}

	public override string mth_1189()
	{
		_ = 8;
		if (4 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		string text = T166.mth_1160(p_0, "+/");
		if (uint.MaxValue != 0)
		{
			fld_1274 = text;
		}
		if (T172.mth_1250(fld_1274, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))((([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})/){1,}(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1274, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1274, "^1(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1274, "^((2([A-Z0-9]{1,15}))|(2([A-Z0-9]{1,15})(([A-Z0-9]{1})|(\\.|-|\\s|\\$|/|\\+|%))))$"))
		{
			string p_1 = fld_1274;
			if (6u != 0)
			{
				base.mth_1190(p_1);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_11()
	{
		if (4u != 0)
		{
			mth_1204(p_0: true);
		}
		StringBuilder stringBuilder = new StringBuilder("+/");
		StringBuilder stringBuilder2;
		if (true)
		{
			stringBuilder2 = stringBuilder;
		}
		stringBuilder2.Append(fld_1274);
		stringBuilder2.Append(T166.mth_1157(stringBuilder2.ToString()));
		string p_ = stringBuilder2.ToString();
		if (true)
		{
			base.mth_1190(p_);
		}
		base.mth_11();
		if (mth_1201())
		{
			base.mth_1190("*" + base.mth_1189() + "*");
			if (fld_1273)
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
