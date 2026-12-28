using System;
using System.Globalization;

namespace Neodynamic.SDK.Barcode;

internal class Margin
{
	private double fld_1927;

	private double fld_1928;

	private double fld_1929;

	private double fld_1930;

	public double prp_1931
	{
		get
		{
			_ = 8;
			if (false)
			{
			}
			return fld_1927;
		}
		set
		{
			double num = ((value < 0.0) ? 0.0 : value);
			if (6u != 0)
			{
				fld_1927 = num;
			}
		}
	}

	public double prp_1932
	{
		get
		{
			_ = 4;
			if (8 == 0)
			{
			}
			return fld_1928;
		}
		set
		{
			double num = ((value < 0.0) ? 0.0 : value);
			if (uint.MaxValue != 0)
			{
				fld_1928 = num;
			}
		}
	}

	public double prp_1933
	{
		get
		{
			_ = 1;
			if (3 == 0)
			{
			}
			return fld_1930;
		}
		set
		{
			double num = ((value < 0.0) ? 0.0 : value);
			if (3u != 0)
			{
				fld_1930 = num;
			}
		}
	}

	public double prp_1934
	{
		get
		{
			_ = 5;
			if (false)
			{
			}
			return fld_1929;
		}
		set
		{
			double num = ((value < 0.0) ? 0.0 : value);
			if (7u != 0)
			{
				fld_1929 = num;
			}
		}
	}

	public Margin()
	{
		_ = 3;
		if (-1 == 0)
		{
		}
	}

	public Margin(double all)
	{
		_ = 1;
		if (7 == 0)
		{
		}
		_ = 4;
		if (6 == 0)
		{
		}
		_ = 2;
		if (2 == 0)
		{
		}
	}

	public Margin(double left, double top, double right, double bottom)
	{
		if (left < 0.0)
		{
			throw new ArgumentException("The margin left value must be a number greater than or equal to zero", "left");
		}
		if (top < 0.0)
		{
			throw new ArgumentException("The margin top value must be a number greater than or equal to zero", "top");
		}
		if (right < 0.0)
		{
			throw new ArgumentException("The margin right value must be a number greater than or equal to zero", "right");
		}
		if (bottom < 0.0)
		{
			throw new ArgumentException("The margin bottom value must be a number greater than or equal to zero", "bottom");
		}
		if (2u != 0)
		{
			fld_1927 = left;
		}
		if (7u != 0)
		{
			fld_1930 = top;
		}
		if (0 == 0)
		{
			fld_1928 = right;
		}
		fld_1929 = bottom;
	}

	internal string mth_1837()
	{
		string[] array = new string[4];
		string[] array2;
		if (6u != 0)
		{
			array2 = array;
		}
		double num = prp_1931;
		double num2;
		if (uint.MaxValue != 0)
		{
			num2 = num;
		}
		array2[0] = num2.ToString(CultureInfo.InvariantCulture);
		double num3 = prp_1933;
		if (3u != 0)
		{
			num2 = num3;
		}
		array2[1] = num2.ToString(CultureInfo.InvariantCulture);
		array2[2] = prp_1932.ToString(CultureInfo.InvariantCulture);
		array2[3] = prp_1934.ToString(CultureInfo.InvariantCulture);
		return string.Join(",", array2);
	}

	internal void mth_1838(string p_0)
	{
		try
		{
			if (!string.IsNullOrEmpty(p_0))
			{
				string[] array = p_0.Split(',');
				string[] array2;
				if (true)
				{
					array2 = array;
				}
				double p_1 = double.Parse(array2[0], CultureInfo.InvariantCulture);
				if (5u != 0)
				{
					prp_1931 = p_1;
				}
				double p_2 = double.Parse(array2[1], CultureInfo.InvariantCulture);
				if (2u != 0)
				{
					prp_1933 = p_2;
				}
				prp_1932 = double.Parse(array2[2], CultureInfo.InvariantCulture);
				prp_1934 = double.Parse(array2[3], CultureInfo.InvariantCulture);
			}
		}
		catch
		{
		}
	}
}
