using System.Text;
using Neodynamic.SDK.Barcode;

internal class T94 : T105
{
	private bool fld_805;

	private bool fld_806;

	private string fld_807;

	public T94()
	{
		if (true)
		{
			fld_805 = true;
		}
		string empty = string.Empty;
		if (true)
		{
			fld_807 = empty;
		}
	}

	public bool mth_271()
	{
		_ = 3;
		if (5 == 0)
		{
		}
		return fld_805;
	}

	public void mth_272(bool p_0)
	{
		bool flag = p_0;
		if (uint.MaxValue != 0)
		{
			fld_805 = flag;
		}
	}

	public bool mth_273()
	{
		_ = -1;
		if (4 == 0)
		{
		}
		return fld_806;
	}

	public void mth_274(bool p_0)
	{
		bool flag = p_0;
		if (5u != 0)
		{
			fld_806 = flag;
		}
	}

	public override string mth_1189()
	{
		_ = 7;
		if (2 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (mth_273())
		{
			if (!T172.mth_1250(p_0, "^(\\([0-9A-Z]+\\)[0-9A-Z]+)+$"))
			{
				throw new BarcodeException(11000);
			}
			if (5u != 0)
			{
				fld_807 = p_0;
			}
			if (0 == 0)
			{
				base.mth_1190(p_0);
			}
		}
		else
		{
			string text = T166.mth_1160(p_0, "+");
			if (6u != 0)
			{
				fld_807 = text;
			}
			if (!T172.mth_1250(fld_807, "^[A-Z]{1}[A-Z0-9]{3}[A-Z0-9]{1,18}[0-9]{1}$") && !T172.mth_1250(fld_807, "^(0|\\d{2}|\\d{5})#(0|7|\\d{4}|\\d{5}|((2|3)\\d{6})|5\\d{5}|6\\d{7}|4\\d{8})#((\\-|\\-[A-Z0-9\\-\\.\\s\\$/\\+%])|([A-Z0-9]{1,18}|[A-Z0-9]{1,18}[A-Z0-9\\-\\.\\s\\$/\\+%]))$") && !T172.mth_1250(fld_807, "^[A-Z]{1}[A-Z0-9]{3}[A-Z0-9]{1,18}[0-9]{1}/(0|\\d{2}|\\d{5})#(0|7|\\d{4}|\\d{5}|((2|3)\\d{6})|5\\d{5}|6\\d{7}|4\\d{8})#(\\-|[A-Z0-9]{1,18})$"))
			{
				throw new BarcodeException(11000);
			}
			base.mth_1190(fld_807);
		}
	}

	protected override void mth_378()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = default;
		if (0 == 0)
		{
			stringBuilder2 = stringBuilder;
		}
		if (mth_273())
		{
			char c;
			if (2u != 0)
			{
				c = '\u001e';
			}
			char value;
			if (4u != 0)
			{
				value = '\u001d';
			}
			char c2 = default;
			if (0 == 0)
			{
				c2 = '\u0004';
			}
			stringBuilder2.Append("[)>" + c + "06" + value);
			string[] array = fld_807.Split('(');
			string[] array2;
			if (3u != 0)
			{
				array2 = array;
			}
			int num;
			if (3u != 0)
			{
				num = 0;
			}
			while (num < array2.Length)
			{
				if (array2[num].Length > 0)
				{
					stringBuilder2.Append(array2[num].Replace(")", string.Empty));
					if (num < array2.Length - 1)
					{
						stringBuilder2.Append(value);
					}
				}
				int num2 = num + 1;
				if (2u != 0)
				{
					num = num2;
				}
			}
			stringBuilder2.Append(c + c2);
		}
		else
		{
			stringBuilder2.Append('+');
			if (fld_807.Contains("#"))
			{
				int num3 = fld_807.IndexOf("/");
				int num4;
				if (7u != 0)
				{
					num4 = num3;
				}
				string text2 = default;
				if (num4 == -1 || num4 == fld_807.Length - 1)
				{
					string text = fld_807;
					if (0 == 0)
					{
						text2 = text;
					}
				}
				else
				{
					string text3 = fld_807.Substring(num4 + 1);
					if (6u != 0)
					{
						text2 = text3;
					}
					stringBuilder2.Append(fld_807, 0, num4 + 1);
				}
				string[] array3 = text2.Split('#');
				string text4 = array3[0];
				if (text4 != "0")
				{
					stringBuilder2.Append("$$");
					stringBuilder2.Append((text4.Length == 2) ? 8 : 9);
					stringBuilder2.Append(text4);
				}
				string text5 = array3[1];
				if (text5 != "0")
				{
					if (text4 == "0" && !array3[2].StartsWith("-"))
					{
						stringBuilder2.Append("$$");
					}
					stringBuilder2.Append(text5);
				}
				string text6 = array3[2];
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
				stringBuilder2.Append(fld_807);
			}
			stringBuilder2.Append(T166.mth_1157(stringBuilder2.ToString()));
		}
		base.mth_1190(stringBuilder2.ToString());
		base.mth_378();
		if (mth_1201())
		{
			if (!mth_273())
			{
				base.mth_1190("*" + base.mth_1189() + "*");
			}
			else
			{
				base.mth_1190(fld_807);
			}
			if (fld_805)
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
