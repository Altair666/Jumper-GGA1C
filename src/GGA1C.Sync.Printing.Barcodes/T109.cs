using System;
using System.Runtime.CompilerServices;
using Neodynamic.SDK.Barcode;

internal class T109 : T172
{
	private static int[] fld_904;

	private FIM fld_905;

	public T109()
	{
		_ = 6;
		if (false)
		{
		}
	}

	static T109()
	{
		int[] array = new int[4];
		if (true)
		{
			__RvaInit.Load(array, "05410100511401004544010015510100");
		}
		if (7u != 0)
		{
			fld_904 = array;
		}
	}

	public FIM mth_443()
	{
		_ = 8;
		if (6 == 0)
		{
		}
		return fld_905;
	}

	public void mth_444(FIM p_0)
	{
		if (7u != 0)
		{
			fld_905 = p_0;
		}
	}

	private string mth_445(FIM p_0)
	{
		int[] array = fld_904;
		_ = 7;
		if (6 == 0)
		{
		}
		return Convert.ToString(array[(int)p_0], 2);
	}

	internal override void mth_1226()
	{
		if (true)
		{
			base.mth_1226();
		}
		string text = mth_445(mth_443());
		string text2;
		if (5u != 0)
		{
			text2 = text;
		}
		int i;
		if (4u != 0)
		{
			i = 0;
		}
		for (; i < text2.Length; i++)
		{
			mth_1227(text2[i] == '1', mth_1193());
		}
	}
}
