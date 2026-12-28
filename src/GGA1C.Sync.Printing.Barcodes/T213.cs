using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T213 : T105
{
	public T213()
	{
		_ = 0;
		if (6 == 0)
		{
		}
	}

	public override string mth_1189()
	{
		_ = 6;
		if (1 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (6u != 0)
		{
			mth_1443(p_0);
		}
	}

	private void mth_1443(string p_0)
	{
		string[] array = p_0.Split('#');
		string[] array2;
		if (8u != 0)
		{
			array2 = array;
		}
		if (array2.Length == 1)
		{
			string obj = array2[0];
			string text = default;
			if (0 == 0)
			{
				text = obj;
			}
			if (Regex.IsMatch(text, "^((\\d{8})|(11\\d{8})|(11\\d{10}))$"))
			{
				int num2;
				if (text.Length == 8)
				{
					string text2 = text;
					int num = T172.mth_1247("11" + text);
					if (5u != 0)
					{
						num2 = num;
					}
					string p_1 = "9N11" + text2 + num2.ToString().PadLeft(2, '0');
					if (7u != 0)
					{
						base.mth_1190(p_1);
					}
					return;
				}
				if (text.Length == 10)
				{
					string text3 = text;
					int num3 = T172.mth_1247(text);
					if (5u != 0)
					{
						num2 = num3;
					}
					string p_2 = "9N" + text3 + num2.ToString().PadLeft(2, '0');
					if (6u != 0)
					{
						base.mth_1190(p_2);
					}
					return;
				}
				int num4 = T172.mth_1247(text.Substring(0, 10));
				if (4u != 0)
				{
					num2 = num4;
				}
				if (num2.ToString().PadLeft(2, '0') == text.Substring(10))
				{
					string p_3 = "9N" + text;
					if (3u != 0)
					{
						base.mth_1190(p_3);
					}
					return;
				}
				throw new BarcodeException(11000);
			}
			throw new BarcodeException(11000);
		}
		if (array2.Length % 2 != 0)
		{
			throw new BarcodeException(11000);
		}
		bool flag;
		if (2u != 0)
		{
			flag = false;
		}
		bool flag2;
		if (uint.MaxValue != 0)
		{
			flag2 = false;
		}
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		string text4 = "~d029";
		for (int i = 0; i < array2.Length; i += 2)
		{
			string text5 = array2[i];
			string text6 = array2[i + 1];
			switch (text5)
			{
			case "9N":
				if (flag)
				{
					throw new BarcodeException(11000);
				}
				if (Regex.IsMatch(text6, "^((\\d{8})|(11\\d{8})|(11\\d{10}))$"))
				{
					if (text6.Length == 8)
					{
						base.mth_1190(base.mth_1189() + text5 + "11" + text6 + T172.mth_1247("11" + text6).ToString().PadLeft(2, '0'));
					}
					else if (text6.Length == 10)
					{
						base.mth_1190(base.mth_1189() + text5 + text6 + T172.mth_1247(text6).ToString().PadLeft(2, '0'));
					}
					else
					{
						if (!(T172.mth_1247(text6.Substring(0, 10)).ToString().PadLeft(2, '0') == text6.Substring(10)))
						{
							throw new BarcodeException(11000);
						}
						base.mth_1190(base.mth_1189() + text5 + text6);
					}
					if (i < array2.Length - 2)
					{
						base.mth_1190(base.mth_1189() + text4);
					}
					flag = true;
					break;
				}
				throw new BarcodeException(11000);
			case "1T":
				if (flag2)
				{
					throw new BarcodeException(11000);
				}
				if (Regex.IsMatch(text6, "^(([A-Z0-9_\\-]){1,20})$"))
				{
					base.mth_1190(base.mth_1189() + text5 + text6.ToUpper());
					if (i < array2.Length - 2)
					{
						base.mth_1190(base.mth_1189() + text4);
					}
					flag2 = true;
					break;
				}
				throw new BarcodeException(11000);
			case "D":
				if (flag3)
				{
					throw new BarcodeException(11000);
				}
				if (Regex.IsMatch(text6, "^(\\d{2}(0\\d{1}|11|12)(0\\d{1}|1\\d{1}|2\\d{1}|30|31))$"))
				{
					base.mth_1190(base.mth_1189() + text5 + text6);
					if (i < array2.Length - 2)
					{
						base.mth_1190(base.mth_1189() + text4);
					}
					flag3 = true;
					break;
				}
				throw new BarcodeException(11000);
			case "S":
				if (flag4)
				{
					throw new BarcodeException(11000);
				}
				if (Regex.IsMatch(text6, "^(([A-Z0-9]){1,20})$"))
				{
					base.mth_1190(base.mth_1189() + text5 + text6.ToUpper());
					if (i < array2.Length - 2)
					{
						base.mth_1190(base.mth_1189() + text4);
					}
					flag4 = true;
					break;
				}
				throw new BarcodeException(11000);
			case "16D":
				if (flag5)
				{
					throw new BarcodeException(11000);
				}
				if (Regex.IsMatch(text6, "^(\\d{4}(0\\d{1}|11|12)(0\\d{1}|1\\d{1}|2\\d{1}|30|31))$"))
				{
					base.mth_1190(base.mth_1189() + text5 + text6);
					if (i < array2.Length - 2)
					{
						base.mth_1190(base.mth_1189() + text4);
					}
					flag5 = true;
					break;
				}
				throw new BarcodeException(11000);
			case "8P":
				if (flag6)
				{
					throw new BarcodeException(11000);
				}
				if (Regex.IsMatch(text6, "^(([0-9]){14})$"))
				{
					base.mth_1190(base.mth_1189() + text5 + text6.ToUpper());
					if (i < array2.Length - 2)
					{
						base.mth_1190(base.mth_1189() + text4);
					}
					flag6 = true;
					break;
				}
				throw new BarcodeException(11000);
			default:
				throw new BarcodeException(11000);
			}
		}
		if (!flag && !flag6)
		{
			throw new BarcodeException(11000);
		}
	}

	protected override void mth_378()
	{
		if (uint.MaxValue != 0)
		{
			mth_368(p_0: true);
		}
		string p_ = "~6" + base.mth_1189();
		if (0 == 0)
		{
			base.mth_1190(p_);
		}
		if (3u != 0)
		{
			base.mth_378();
		}
		DataMatrixFormat dataMatrixFormat = (DataMatrixFormat)mth_1225()["DataMatrixFormat"];
		if (dataMatrixFormat >= DataMatrixFormat.fld_1726 && dataMatrixFormat <= DataMatrixFormat.fld_1739)
		{
			throw new BarcodeException(15000);
		}
	}
}
