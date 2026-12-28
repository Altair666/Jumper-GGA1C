using System;

internal class T207
{
	private int fld_1424;

	private int[] fld_1425;

	private int[] fld_1426;

	private int[] fld_1427;

	private int fld_1428;

	public T207()
	{
		_ = 7;
		if (6 == 0)
		{
		}
	}

	internal void mth_1416(int p_0)
	{
		int num;
		if (5u != 0)
		{
			num = 1;
		}
		int num2;
		if (7u != 0)
		{
			num2 = 0;
		}
		while (num <= p_0)
		{
			int num3 = num2 + 1;
			if (8u != 0)
			{
				num2 = num3;
			}
			num <<= 1;
		}
		num >>= 1;
		num2--;
		fld_1424 = (1 << num2) - 1;
		fld_1425 = new int[fld_1424 + 1];
		fld_1426 = new int[fld_1424];
		int num4 = 1;
		for (int i = 0; i < fld_1424; i++)
		{
			fld_1426[i] = num4;
			fld_1425[num4] = i;
			num4 <<= 1;
			if ((num4 & num) != 0)
			{
				num4 ^= p_0;
			}
		}
	}

	internal void mth_1417(int p_0, int p_1)
	{
		if (6u != 0)
		{
			fld_1428 = p_0;
		}
		int[] array = new int[fld_1428 + 1];
		if (2u != 0)
		{
			fld_1427 = array;
		}
		fld_1427[0] = 1;
		int i;
		if (6u != 0)
		{
			i = 1;
		}
		for (; i <= fld_1428; i++)
		{
			fld_1427[i] = 1;
			for (int num = i - 1; num > 0; num--)
			{
				if (fld_1427[num] != 0)
				{
					fld_1427[num] = fld_1426[(fld_1425[fld_1427[num]] + p_1) % fld_1424];
				}
				fld_1427[num] ^= fld_1427[num - 1];
			}
			fld_1427[0] = fld_1426[(fld_1425[fld_1427[0]] + p_1) % fld_1424];
			p_1++;
		}
	}

	internal void mth_1418(ref int[] p_0, int p_1)
	{
		int[] array = new int[fld_1428];
		int[] array2;
		if (7u != 0)
		{
			array2 = array;
		}
		int i;
		if (7u != 0)
		{
			i = 0;
		}
		for (; i < p_1; i++)
		{
			int num = array2[fld_1428 - 1] ^ p_0[i];
			int num2;
			if (uint.MaxValue != 0)
			{
				num2 = num;
			}
			for (int num3 = fld_1428 - 1; num3 > 0; num3--)
			{
				if (num2 != 0 && fld_1427[num3] != 0)
				{
					array2[num3] = array2[num3 - 1] ^ fld_1426[(fld_1425[num2] + fld_1425[fld_1427[num3]]) % fld_1424];
				}
				else
				{
					array2[num3] = array2[num3 - 1];
				}
			}
			if (num2 != 0 && fld_1427[0] != 0)
			{
				array2[0] = fld_1426[(fld_1425[num2] + fld_1425[fld_1427[0]]) % fld_1424];
			}
			else
			{
				array2[0] = 0;
			}
		}
		Array.Reverse(array2);
		Array.Copy(array2, 0, p_0, p_1, fld_1428);
	}
}
