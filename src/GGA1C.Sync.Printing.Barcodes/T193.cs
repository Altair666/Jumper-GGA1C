using Neodynamic.SDK.Barcode;

internal class T193 : T105
{
	private static string fld_1390;

	public T193()
	{
		_ = 4;
		if (5 == 0)
		{
		}
	}

	static T193()
	{
		if (7u != 0)
		{
			fld_1390 = "^[\\x00-\\x7f]*$";
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (T172.mth_1250(mth_1189(), fld_1390))
		{
			if (mth_1189()[0] != 'J')
			{
				throw new BarcodeException(11000);
			}
			if (mth_1189().Length < 45 || mth_1189().Length > 90)
			{
				throw new BarcodeException(11000);
			}
			T119 t = new T119();
			if (7u != 0)
			{
				fld_1299 = t;
			}
			mth_378();
			return;
		}
		throw new BarcodeException(11000);
	}

	protected override void mth_378()
	{
		if (2u != 0)
		{
			mth_366(DataMatrixEncoding.fld_1702);
		}
		if (mth_363() != DataMatrixFormat.fld_1722 && mth_363() != DataMatrixFormat.fld_1725 && mth_363() != DataMatrixFormat.fld_1724)
		{
			if (2u != 0)
			{
				mth_364(DataMatrixFormat.fld_1722);
			}
			if (mth_1189().Length > 51 && mth_1189().Length <= 70)
			{
				if (true)
				{
					mth_364(DataMatrixFormat.fld_1724);
				}
			}
			else if (mth_1189().Length > 70)
			{
				mth_364(DataMatrixFormat.fld_1725);
			}
		}
		base.mth_378();
	}
}
