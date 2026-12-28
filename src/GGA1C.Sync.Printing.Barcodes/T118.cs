using System.Text;
using Neodynamic.SDK.Barcode;

internal class T118 : T189
{
	private bool fld_923;

	private bool fld_924;

	private string fld_925;

	public T118()
	{
		if (5u != 0)
		{
			fld_923 = true;
		}
		string empty = string.Empty;
		if (true)
		{
			fld_925 = empty;
		}
	}

	public bool mth_478()
	{
		_ = 2;
		if (6 == 0)
		{
		}
		return fld_923;
	}

	public void mth_479(bool p_0)
	{
		bool flag = p_0;
		if (true)
		{
			fld_923 = flag;
		}
	}

	public bool mth_480()
	{
		_ = 5;
		if (8 == 0)
		{
		}
		return fld_924;
	}

	public void mth_481(bool p_0)
	{
		bool flag = p_0;
		if (8u != 0)
		{
			fld_924 = flag;
		}
	}

	public override string mth_1189()
	{
		_ = 6;
		if (4 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (mth_480())
		{
			if (!T172.mth_1250(p_0, "^(\\([0-9A-Z]+\\)[0-9A-Z]+)+$"))
			{
				throw new BarcodeException(11000);
			}
			if (5u != 0)
			{
				fld_925 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				base.mth_1190(p_0);
			}
		}
		else
		{
			string text = T166.mth_1160(p_0, "+");
			if (5u != 0)
			{
				fld_925 = text;
			}
			if (!T172.mth_1250(fld_925, "^[A-Z]{1}[A-Z0-9]{3}[A-Z0-9]{1,18}[0-9]{1}$") && !T172.mth_1250(fld_925, "^(0|\\d{2}|\\d{5})#(0|7|\\d{4}|\\d{5}|((2|3)\\d{6})|5\\d{5}|6\\d{7}|4\\d{8})#((\\-|\\-[A-Z0-9\\-\\.\\s\\$/\\+%])|([A-Z0-9]{1,18}|[A-Z0-9]{1,18}[A-Z0-9\\-\\.\\s\\$/\\+%]))$") && !T172.mth_1250(fld_925, "^[A-Z]{1}[A-Z0-9]{3}[A-Z0-9]{1,18}[0-9]{1}/(0|\\d{2}|\\d{5})#(0|7|\\d{4}|\\d{5}|((2|3)\\d{6})|5\\d{5}|6\\d{7}|4\\d{8})#(\\-|[A-Z0-9]{1,18})$"))
			{
				throw new BarcodeException(11000);
			}
			base.mth_1190(fld_925);
		}
	}

	protected override void mth_1342()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (true)
		{
			stringBuilder2 = stringBuilder;
		}
		if (mth_480())
		{
			char c = default;
			if (0 == 0)
			{
				c = '\u001e';
			}
			char value;
			if (3u != 0)
			{
				value = '\u001d';
			}
			char c2;
			if (true)
			{
				c2 = '\u0004';
			}
			stringBuilder2.Append("[)>" + c + "06" + value);
			string[] array = fld_925.Split('(');
			string[] array2;
			if (8u != 0)
			{
				array2 = array;
			}
			int num;
			if (6u != 0)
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
				if (4u != 0)
				{
					num = num2;
				}
			}
			stringBuilder2.Append(c + c2);
		}
		else
		{
			stringBuilder2.Append('+');
			if (fld_925.Contains("#"))
			{
				int num3 = fld_925.IndexOf("/");
				int num4 = default;
				if (0 == 0)
				{
					num4 = num3;
				}
				string text2;
				if (num4 == -1 || num4 == fld_925.Length - 1)
				{
					string text = fld_925;
					if (6u != 0)
					{
						text2 = text;
					}
				}
				else
				{
					string text3 = fld_925.Substring(num4 + 1);
					if (true)
					{
						text2 = text3;
					}
					stringBuilder2.Append(fld_925, 0, num4 + 1);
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
				stringBuilder2.Append(fld_925);
			}
			stringBuilder2.Append(T166.mth_1157(stringBuilder2.ToString()));
		}
		base.mth_1190(stringBuilder2.ToString());
		base.mth_1342();
		if (mth_1201())
		{
			if (!mth_480())
			{
				base.mth_1190("*" + base.mth_1189() + "*");
			}
			else
			{
				base.mth_1190(fld_925);
			}
			if (fld_923)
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
