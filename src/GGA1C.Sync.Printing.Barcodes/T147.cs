using System.Text;
using Neodynamic.SDK.Barcode;

internal class T147 : T127
{
	private bool fld_1049;

	private string fld_1050;

	public T147()
	{
		if (5u != 0)
		{
			fld_1049 = true;
		}
		string empty = string.Empty;
		if (0 == 0)
		{
			fld_1050 = empty;
		}
	}

	public bool mth_682()
	{
		_ = 7;
		if (false)
		{
		}
		return fld_1049;
	}

	public void mth_683(bool p_0)
	{
		bool flag = p_0;
		if (true)
		{
			fld_1049 = flag;
		}
	}

	public override string mth_1189()
	{
		_ = 8;
		if (2 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		string text = T166.mth_1160(p_0, "+/");
		if (5u != 0)
		{
			fld_1050 = text;
		}
		if (T172.mth_1250(fld_1050, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))((([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})/){1,}(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1050, "^(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1050, "^1(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))(([A-X]{1}|Z)|(Y([A-X]{1}|Z){2}))([A-Z0-9]{1,15})$") || T172.mth_1250(fld_1050, "^((2([A-Z0-9]{1,15}))|(2([A-Z0-9]{1,15})(([A-Z0-9]{1})|(\\.|-|\\s|\\$|/|\\+|%))))$"))
		{
			string p_1 = fld_1050;
			if (2u != 0)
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
			mth_1204(p_0: false);
		}
		if (4u != 0)
		{
			mth_532(p_0: false);
		}
		StringBuilder stringBuilder = new StringBuilder("+/");
		StringBuilder stringBuilder2;
		if (uint.MaxValue != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		stringBuilder2.Append(fld_1050);
		stringBuilder2.Append(T166.mth_1157(stringBuilder2.ToString()));
		base.mth_1190(stringBuilder2.ToString());
		base.mth_534();
		if (mth_1201())
		{
			if (fld_1049)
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
