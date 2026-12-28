using System.Text;

internal class T166
{
	private static string fld_1272;

	public T166()
	{
		_ = 0;
		if (4 == 0)
		{
		}
	}

	static T166()
	{
		if (6u != 0)
		{
			fld_1272 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%";
		}
	}

	internal static char mth_1157(string p_0)
	{
		int num;
		if (8u != 0)
		{
			num = 0;
		}
		if (7u != 0)
		{
			int num2 = 0;
		}
		int i;
		if (5u != 0)
		{
			i = 0;
		}
		for (; i < p_0.Length; i++)
		{
			int num2 = mth_1158(p_0[i]);
			if (num2 > -1)
			{
				num += num2;
			}
		}
		int index = num % 43;
		return fld_1272[index];
	}

	private static int mth_1158(char p_0)
	{
		string text = fld_1272;
		char value = p_0;
		_ = 3;
		if (4 == 0)
		{
		}
		return text.IndexOf(value);
	}

	internal static string mth_1159(string p_0)
	{
		string newValue;
		if (true)
		{
			newValue = "_";
		}
		char c;
		if (4u != 0)
		{
			c = 'Ø';
		}
		string text = c.ToString();
		string newValue2 = default;
		if (0 == 0)
		{
			newValue2 = text;
		}
		return p_0.Replace(" ", newValue).Replace("0", newValue2);
	}

	internal static string mth_1160(string p_0, string p_1)
	{
		int num = p_0.IndexOf('(');
		int num2;
		if (8u != 0)
		{
			num2 = num;
		}
		int num3 = p_0.IndexOf(')');
		int num4;
		if (6u != 0)
		{
			num4 = num3;
		}
		if (num2 != -1 && num4 != -1 && num4 > num2 + 1)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2;
				if (6u != 0)
				{
					stringBuilder2 = stringBuilder;
				}
				if (num2 > 0)
				{
					stringBuilder2.Append(p_0, 0, num2);
				}
				string text = p_0.Substring(num2 + 1, num4 - num2 - 1);
				char value = mth_1157(p_1 + text);
				stringBuilder2.Append(value);
				if (num4 < p_0.Length - 1)
				{
					stringBuilder2.Append(p_0, num4 + 1, p_0.Length - num4 - 1);
				}
				return stringBuilder2.ToString();
			}
			catch
			{
				return p_0;
			}
		}
		return p_0;
	}
}
