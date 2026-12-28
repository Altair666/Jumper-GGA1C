using System.Runtime.CompilerServices;
using Neodynamic.SDK.Barcode;

internal class T168 : T3
{
	private string fld_1275;

	private string fld_1276;

	internal static bool[] fld_1277;

	internal static string[] fld_1278;

	internal static string[] fld_1279;

	private T216 fld_1280;

	public T168()
	{
		string empty = string.Empty;
		if (2u != 0)
		{
			fld_1275 = empty;
		}
		string empty2 = string.Empty;
		if (3u != 0)
		{
			fld_1276 = empty2;
		}
	}

	static T168()
	{
		bool[] array = new bool[34];
		if (5u != 0)
		{
			__RvaInit.Load(array, "01000000000000000000010101010101000001000000000000000100000000000000");
		}
		if (uint.MaxValue != 0)
		{
			fld_1277 = array;
		}
		string[] array2 = new string[34]
		{
			"=", "=%", "=<", "=>", "&>", "=*", "&*", "=}", "&}", "&(",
			"={", "=\\", "&\\", "&{", "=[", "=\"", "=)", "&)", "=;", "='",
			"=-", "&-", "=+", "=#", "&#", "=]", "&\"", "=$", "&$", "&%",
			"=(", "=,", "&+", "=/"
		};
		if (6u != 0)
		{
			fld_1278 = array2;
		}
		string[] array3 = new string[34]
		{
			"^[ABCDEFGHIJKLMNPQRSTUVWXYZ123456789]{1}\\d{14}$", "^\\w{2}[A-Z0-9]{2}$", "^[A-Z]{1}\\d{4}\\w{1}[A-Z0-9]{1}[a-z0-9]{1}$", "^\\d{6}$", "^\\d{10}$", "^\\d{6}$", "^\\d{10}$", "^\\d{6}$", "^\\d{10}$", "^[A-Z0-9]{5}$",
			"^\\d{18}$", "^\\d{18}$", "^\\d{18}$", "^\\d{18}$", "^\\d{18}$", "^\\d{18}$", "^[A-Z0-9]{3}\\w{7}$", "^\\w{10}$", "^[ABCDEFGHIJKLMNPQRSTUVWXYZ123456789]{1}\\d{20}$", "^[ABCDEFGHIJKLMNPQRSTUVWXYZ123456789]{1}\\d{4}[A-Z0-9]{6}$",
			"^[A-Z0-9]{2}[A-Za-z0-9]{8}$", "^[A-Za-z0-9]{10}$", "^\\d{5}$", "^\\d{10}$", "^\\d{4}[A-Za-z0-9]+$", "^\\d{6}$", "^\\d{18}$", "^[ABCDEFGHIJKLMNPQRSTUVWXYZ123456789]{3}\\d{13}$", "^\\d{2}(\\d{14})+$", "^\\d{3}(\\d{10})+$",
			"^\\d{16}$", "^[A-Z0-9]{6}$", "^[ABCDEFGHIJKLMNPQRSTUVWXYZ123456789]{5}[A-Z0-9]{6}$", "^[ABCDEFGHIJKLMNPQRSTUVWXYZ123456789]{5}[A-Z0-9]{11}$"
		};
		if (true)
		{
			fld_1279 = array3;
		}
	}

	internal static string mth_1166(string p_0)
	{
		if (3u != 0)
		{
			int num = 0;
		}
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = 0;
		}
		int num3;
		if (7u != 0)
		{
			num3 = 0;
		}
		bool flag = false;
		string text = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ*";
		for (int i = 0; i < p_0.Length; i++)
		{
			int num = (byte)p_0[i];
			bool flag2 = num >= 48 && num <= 57;
			flag = num >= 65 && num <= 90;
			if (flag2 | flag)
			{
				num3 = ((!flag2) ? (num - 65 + 10) : (num - 48));
				num2 = (num2 + num3) * 2 % 37;
			}
		}
		num3 = (38 - num2) % 37;
		return text[num3].ToString();
	}

	public T216 mth_1167()
	{
		_ = -1;
		if (false)
		{
		}
		return fld_1280;
	}

	public void mth_1168(T216 p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1280 = p_0;
		}
	}

	public override string mth_1189()
	{
		_ = 3;
		if (8 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		T216 t = fld_1280;
		int num;
		if (true)
		{
			num = (int)t;
		}
		if (T172.mth_1250(p_0, fld_1279[num]))
		{
			if (6u != 0)
			{
				fld_1276 = p_0;
			}
			if (8u != 0)
			{
				base.mth_1190(p_0);
			}
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_11()
	{
		T216 t = fld_1280;
		int num;
		if (6u != 0)
		{
			num = (int)t;
		}
		if (fld_1277[num])
		{
			string text = fld_1276;
			string p_;
			if (8u != 0)
			{
				p_ = text;
			}
			if (num == 0)
			{
				string text2 = fld_1276.Substring(0, fld_1276.Length - 2);
				if (8u != 0)
				{
					p_ = text2;
				}
			}
			string text3 = mth_1166(p_);
			if (7u != 0)
			{
				fld_1275 = text3;
			}
		}
		base.mth_1190(fld_1278[num] + fld_1276);
		base.mth_11();
		if (mth_1201())
		{
			string format = "{0}";
			if (num == 0)
			{
				format = "{0} {1} {2} {3}  {4}";
				string text4 = fld_1276 + fld_1275;
				mth_1186(string.Format(format, text4.Substring(0, 5), text4.Substring(5, 2), text4.Substring(7, 6), text4.Substring(13, 2), text4.Substring(15, 1)));
			}
			else if (fld_1277[num])
			{
				format = "{0}  {1}";
				mth_1186(string.Format(format, new object[2] { fld_1276, fld_1275 }));
			}
			else
			{
				mth_1186(string.Format(format, fld_1276 + fld_1275));
			}
		}
	}
}
