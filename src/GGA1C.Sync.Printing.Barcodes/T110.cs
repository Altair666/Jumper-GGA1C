using System;
using System.Drawing;
using Neodynamic.SDK.Barcode;

internal class T110
{
	private static readonly Random fld_906;

	public T110()
	{
		_ = 5;
		if (5 == 0)
		{
		}
	}

	static T110()
	{
		Random random = new Random();
		if (5u != 0)
		{
			fld_906 = random;
		}
	}

	internal static double mth_447(BarcodeUnit p_0, double p_1)
	{
		double result;
		if (4u != 0)
		{
			result = 0.0;
		}
		switch (p_0)
		{
		case BarcodeUnit.Inch:
			if (3u != 0)
			{
				result = p_1;
			}
			break;
		case BarcodeUnit.Mil:
		{
			double num = p_1 / 1000.0;
			if (true)
			{
				result = num;
			}
			break;
		}
		case BarcodeUnit.Cm:
			result = p_1 / 2.54;
			break;
		case BarcodeUnit.Mm:
			result = p_1 / 25.4;
			break;
		}
		return result;
	}

	internal static double mth_448(BarcodeUnit p_0, double p_1, BarcodeUnit p_2)
	{
		double result;
		if (4u != 0)
		{
			result = 0.0;
		}
		switch (p_0)
		{
		case BarcodeUnit.Inch:
			switch (p_2)
			{
			case BarcodeUnit.Inch:
				if (7u != 0)
				{
					result = p_1;
				}
				break;
			case BarcodeUnit.Mil:
			{
				double num = p_1 * 1000.0;
				if (5u != 0)
				{
					result = num;
				}
				break;
			}
			case BarcodeUnit.Cm:
				result = p_1 * 2.54;
				break;
			case BarcodeUnit.Mm:
				result = p_1 * 25.4;
				break;
			}
			break;
		case BarcodeUnit.Mil:
			switch (p_2)
			{
			case BarcodeUnit.Inch:
				result = p_1 * 0.001;
				break;
			case BarcodeUnit.Mil:
				result = p_1;
				break;
			case BarcodeUnit.Cm:
				result = p_1 * 0.00254;
				break;
			case BarcodeUnit.Mm:
				result = p_1 * 0.0254;
				break;
			}
			break;
		case BarcodeUnit.Cm:
			switch (p_2)
			{
			case BarcodeUnit.Inch:
				result = p_1 * 0.393700787;
				break;
			case BarcodeUnit.Mil:
				result = p_1 * 393.700787;
				break;
			case BarcodeUnit.Cm:
				result = p_1;
				break;
			case BarcodeUnit.Mm:
				result = p_1 * 10.0;
				break;
			}
			break;
		case BarcodeUnit.Mm:
			switch (p_2)
			{
			case BarcodeUnit.Inch:
				result = p_1 * 0.0393700787;
				break;
			case BarcodeUnit.Mil:
				result = p_1 * 39.3700787;
				break;
			case BarcodeUnit.Cm:
				result = p_1 * 0.1;
				break;
			case BarcodeUnit.Mm:
				result = p_1;
				break;
			}
			break;
		}
		return result;
	}

	internal static int mth_449(double p_0, double p_1)
	{
		_ = 7;
		if (false)
		{
		}
		_ = -1;
		if (8 == 0)
		{
		}
		return (int)Math.Round(p_0 * p_1, 0, MidpointRounding.AwayFromZero);
	}

	internal static string mth_450(string p_0)
	{
		char[] array = p_0.ToCharArray();
		if (3u != 0)
		{
			Array.Reverse(array);
		}
		return new string(array);
	}

	internal static bool mth_451(char p_0)
	{
		char c = p_0;
		_ = 0;
		if (false)
		{
		}
		if (c >= '0')
		{
			char c2 = p_0;
			_ = 5;
			if (7 == 0)
			{
			}
			return c2 <= '9';
		}
		return false;
	}

	internal static bool mth_452(char p_0)
	{
		char c = p_0;
		_ = -1;
		if (false)
		{
		}
		if (c >= 'A')
		{
			char c2 = p_0;
			_ = 8;
			if (2 == 0)
			{
			}
			return c2 <= 'Z';
		}
		return false;
	}

	internal static bool mth_453(char p_0)
	{
		char c = p_0;
		_ = 8;
		if (8 == 0)
		{
		}
		if (c >= 'a')
		{
			char c2 = p_0;
			_ = -1;
			if (3 == 0)
			{
			}
			return c2 <= 'z';
		}
		return false;
	}

	internal static int[] mth_454(byte[] p_0)
	{
		if (p_0 == null)
		{
			return null;
		}
		int[] array = new int[p_0.Length];
		int[] array2;
		if (4u != 0)
		{
			array2 = array;
		}
		int length = p_0.Length;
		if (3u != 0)
		{
			Array.Copy(p_0, array2, length);
		}
		return array2;
	}

	internal static Color mth_455()
	{
		int num = fld_906.Next(0, 255);
		int red = default;
		if (0 == 0)
		{
			red = num;
		}
		int num2 = fld_906.Next(0, 255);
		int green;
		if (7u != 0)
		{
			green = num2;
		}
		int num3 = fld_906.Next(0, 255);
		int blue;
		if (6u != 0)
		{
			blue = num3;
		}
		return Color.FromArgb(96, red, green, blue);
	}

	internal static double mth_456(double p_0, BarcodeUnit p_1, double p_2)
	{
		double num = 1.0 / p_2;
		double num2;
		if (true)
		{
			num2 = num;
		}
		int num3 = (int)Math.Round(mth_447(p_1, p_0) / num2, 0, MidpointRounding.AwayFromZero);
		int num4;
		if (7u != 0)
		{
			num4 = num3;
		}
		if (num4 == 0 && p_0 > 0.0)
		{
			if (true)
			{
				num4 = 1;
			}
		}
		return mth_448(BarcodeUnit.Inch, (double)num4 * num2, p_1);
	}
}
