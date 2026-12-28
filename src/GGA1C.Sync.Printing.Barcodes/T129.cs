using System.Runtime.CompilerServices;
using Neodynamic.SDK.Barcode;

internal class T129 : T127
{
	private string fld_960;

	public T129()
	{
		if (5u != 0)
		{
			fld_960 = "^((\\d{10})|((CC|CK|CO|CU)\\d{8}))$";
		}
		if (0 == 0)
		{
			mth_1204(p_0: false);
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189(), fld_960))
		{
			throw new BarcodeException(11000);
		}
		if (7u != 0)
		{
			base.mth_1226();
		}
		string text = base.mth_1189();
		char c = mth_536();
		char c2;
		if (uint.MaxValue != 0)
		{
			c2 = c;
		}
		string p_ = text + c2 + "DK";
		if (uint.MaxValue != 0)
		{
			base.mth_1190(p_);
		}
		mth_534();
	}

	protected internal override char mth_536()
	{
		if (mth_1189() != null && mth_1189().Length > 0)
		{
			int[] array = new int[10];
			if (3u != 0)
			{
				__RvaInit.Load(array, "09000000070000000800000006000000040000000200000003000000050000000900000007000000");
			}
			int[] array2;
			if (4u != 0)
			{
				array2 = array;
			}
			int num;
			if (7u != 0)
			{
				num = 0;
			}
			for (int i = 0; i < 10; i++)
			{
				if (T110.mth_451(mth_1189()[i]))
				{
					num += int.Parse(mth_1189().Substring(i, 1)) * array2[i];
				}
			}
			int num2 = num % 11;
			if (num2 == 0)
			{
				return '5';
			}
			if (11 - num2 == 10)
			{
				return '0';
			}
			return (11 - num2).ToString()[0];
		}
		throw new BarcodeException(13000);
	}
}
