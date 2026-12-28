using System.Text;
using Neodynamic.SDK.Barcode;

internal class T190 : T3
{
	private bool fld_1385;

	private string fld_1386;

	public T190()
	{
		if (5u != 0)
		{
			fld_1385 = true;
		}
		string empty = string.Empty;
		if (3u != 0)
		{
			fld_1386 = empty;
		}
	}

	public bool mth_1358()
	{
		_ = -1;
		if (2 == 0)
		{
		}
		return fld_1385;
	}

	public void mth_1359(bool p_0)
	{
		bool flag = p_0;
		if (true)
		{
			fld_1385 = flag;
		}
	}

	public override string mth_1189()
	{
		_ = 5;
		if (2 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		string text = T166.mth_1160(p_0, "+");
		if (8u != 0)
		{
			fld_1386 = text;
		}
		if (T172.mth_1250(fld_1386, "^[A-Z]{1}[A-Z0-9]{3}[A-Z0-9]{1,18}[0-9]{1}$") || T172.mth_1250(fld_1386, "^(0|\\d{2}|\\d{5})#(0|7|\\d{4}|\\d{5}|((2|3)\\d{6})|5\\d{5}|6\\d{7}|4\\d{8})#((\\-|\\-[A-Z0-9\\-\\.\\s\\$/\\+%])|([A-Z0-9]{1,18}|[A-Z0-9]{1,18}[A-Z0-9\\-\\.\\s\\$/\\+%]))$") || T172.mth_1250(fld_1386, "^[A-Z]{1}[A-Z0-9]{3}[A-Z0-9]{1,18}[0-9]{1}/(0|\\d{2}|\\d{5})#(0|7|\\d{4}|\\d{5}|((2|3)\\d{6})|5\\d{5}|6\\d{7}|4\\d{8})#(\\-|[A-Z0-9]{1,18})$"))
		{
			string p_1 = fld_1386;
			if (true)
			{
				base.mth_1190(p_1);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_11()
	{
		if (5u != 0)
		{
			mth_1204(p_0: true);
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (true)
		{
			stringBuilder2 = stringBuilder;
		}
		stringBuilder2.Append('+');
		if (fld_1386.Contains("#"))
		{
			int num = fld_1386.IndexOf("/");
			int num2;
			if (3u != 0)
			{
				num2 = num;
			}
			string text2 = default;
			if (num2 == -1 || num2 == fld_1386.Length - 1)
			{
				string text = fld_1386;
				if (4u != 0)
				{
					text2 = text;
				}
			}
			else
			{
				string text3 = fld_1386.Substring(num2 + 1);
				if (0 == 0)
				{
					text2 = text3;
				}
				stringBuilder2.Append(fld_1386, 0, num2 + 1);
			}
			string[] array = text2.Split('#');
			string[] array2;
			if (8u != 0)
			{
				array2 = array;
			}
			string obj = array2[0];
			string text4;
			if (7u != 0)
			{
				text4 = obj;
			}
			if (text4 != "0")
			{
				stringBuilder2.Append("$$");
				stringBuilder2.Append((text4.Length == 2) ? 8 : 9);
				stringBuilder2.Append(text4);
			}
			string text5 = array2[1];
			if (text5 != "0")
			{
				if (text4 == "0" && !array2[2].StartsWith("-"))
				{
					stringBuilder2.Append("$$");
				}
				stringBuilder2.Append(text5);
			}
			string text6 = array2[2];
			if (text6.StartsWith("-"))
			{
				if (text6.Length == 2)
				{
					stringBuilder2.Append(text6[1]);
				}
			}
			else
			{
				if (text4 == "0" && text5 == "0")
				{
					stringBuilder2.Append('$');
					if (text6.StartsWith("SN"))
					{
						stringBuilder2.Append('+');
					}
				}
				else if (text6.StartsWith("SN"))
				{
					stringBuilder2.Insert(stringBuilder2.ToString().LastIndexOf("$") + 1, "+");
				}
				if (text6.StartsWith("SN"))
				{
					T0.mth_0(stringBuilder2, text6, 2);
				}
				else
				{
					stringBuilder2.Append(text6);
				}
			}
		}
		else
		{
			stringBuilder2.Append(fld_1386);
		}
		stringBuilder2.Append(T166.mth_1157(stringBuilder2.ToString()));
		base.mth_1190(stringBuilder2.ToString());
		base.mth_11();
		if (mth_1201())
		{
			base.mth_1190("*" + base.mth_1189() + "*");
			if (fld_1385)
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
