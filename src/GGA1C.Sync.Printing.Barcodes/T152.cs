using System;

internal struct T152
{
	private double fld_1218;

	private double fld_1219;

	private double fld_1220;

	private double fld_1221;

	private bool fld_1222;

	public T152(double _0002, double _0003, double _0005, double _0008)
	{
		_ = 3;
		if (-1 == 0)
		{
		}
		_ = 2;
		if (7 == 0)
		{
		}
		_ = -1;
		if (1 == 0)
		{
		}
		this = new T152(_0002, _0003, _0005, _0008, _0006: true);
	}

	public T152(double _0002, double _0003, double _0005, double _0008, bool _0006)
	{
		if (2u != 0)
		{
			fld_1218 = _0002;
		}
		if (4u != 0)
		{
			fld_1219 = _0003;
		}
		if (uint.MaxValue != 0)
		{
			fld_1220 = _0005;
		}
		fld_1221 = _0008;
		fld_1222 = _0006;
	}

	public double mth_1008()
	{
		_ = 7;
		if (1 == 0)
		{
		}
		return fld_1218;
	}

	public void mth_1009(double p_0)
	{
		if (8u != 0)
		{
			fld_1218 = p_0;
		}
	}

	public double mth_1010()
	{
		_ = 8;
		if (3 == 0)
		{
		}
		return fld_1219;
	}

	public void mth_1011(double p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1219 = p_0;
		}
	}

	public double mth_1012()
	{
		_ = -1;
		if (7 == 0)
		{
		}
		return fld_1220;
	}

	public void mth_1013(double p_0)
	{
		if (0 == 0)
		{
			fld_1220 = p_0;
		}
	}

	public double mth_1014()
	{
		_ = 2;
		if (-1 == 0)
		{
		}
		return fld_1221;
	}

	public void mth_1015(double p_0)
	{
		if (2u != 0)
		{
			fld_1221 = p_0;
		}
	}

	public bool mth_1016()
	{
		_ = 3;
		if (6 == 0)
		{
		}
		return fld_1222;
	}

	public void mth_1017(bool p_0)
	{
		bool flag = p_0;
		if (6u != 0)
		{
			fld_1222 = flag;
		}
	}

	public static T152 mth_1018(T152 p_0, T152 p_1)
	{
		double num = Math.Min(p_0.mth_1008(), p_1.mth_1008());
		double num2;
		if (4u != 0)
		{
			num2 = num;
		}
		double num3 = Math.Max((float)(p_0.mth_1008() + p_0.mth_1012()), (float)(p_1.mth_1008() + p_1.mth_1012()));
		double num4;
		if (7u != 0)
		{
			num4 = num3;
		}
		double num5 = Math.Min(p_0.mth_1010(), p_1.mth_1010());
		double num6;
		if (true)
		{
			num6 = num5;
		}
		double num7 = Math.Max((float)(p_0.mth_1010() + p_0.mth_1014()), (float)(p_1.mth_1010() + p_1.mth_1014()));
		return new T152(num2, num6, num4 - num2, num7 - num6);
	}
}
