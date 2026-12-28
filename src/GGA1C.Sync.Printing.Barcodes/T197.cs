using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T197 : T172
{
	private static int[] fld_1394;

	private TelepenEncoding fld_1395;

	private byte[] fld_1396;

	private byte[] fld_1397;

	private static string fld_1398;

	private static string fld_1399;

	public T197()
	{
		_ = 2;
		if (5 == 0)
		{
		}
	}

	static T197()
	{
		int[] array = new int[127];
		if (4u != 0)
		{
			__RvaInit.Load(array, "EEEE0000BABB0000BAE30000EEAE0000BAEB0000EEB80000EE880000BAAB00003AEE0000EEBA0000EEE200003AAE0000EEEA00003AA200003A8A0000EEAA0000BAEE00008EBB00008EE30000BAAE00008EEB0000BAB80000BA8800008EAB00008EE80000BABA0000BAE200008EA80000BAEA00008EA200008E8A0000BAAA0000E2EE0000AEBB0000AEE30000E2AE0000AEEB0000E2B80000E2880000AEAB00002EEE0000E2BA0000E2E200002EAE0000E2EA00002EA200002E8A0000E2AA0000AEEE000022BA000022E20000AEAE000022EA0000AEB80000AE88000022AA0000A2E80000AEBA0000AEE20000A2A80000AEEA0000A2A20000A28A0000AEAA0000EAEE0000B8BB0000B8E30000EAAE0000B8EB0000EAB80000EA880000B8AB000038EE0000EABA0000EAE2000038AE0000EAEA000038A20000388A0000EAAA0000B8EE00008ABB00008AE30000B8AE00008AEB0000B8B80000B88800008AAB00008AE80000B8BA0000B8E200008AA80000B8EA00008AA200008A8A0000B8AA000088EE0000AABB0000AAE3000088AE0000AAEB000088B8000088880000AAAB00002AEE000088BA000088E200002AAE000088EA00002AA200002A8A000088AA0000AAEE000028BA000028E20000AAAE000028EA0000AAB80000AA88000028AA0000A8E80000AABA0000AAE20000A8A80000AAEA0000A8A20000A88A0000");
		}
		if (5u != 0)
		{
			fld_1394 = array;
		}
		if (0 == 0)
		{
			fld_1398 = "^(\\d{2}|(\\d{1}X))+$";
		}
		fld_1399 = "^[\\000-\\177]*$";
	}

	public override string mth_1189()
	{
		_ = 0;
		if (3 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		if (mth_1380() == TelepenEncoding.fld_2238)
		{
			if (p_0.Length % 2 != 0)
			{
				string p_1 = "0" + p_0;
				if (uint.MaxValue != 0)
				{
					base.mth_1190(p_1);
				}
			}
			else if (0 == 0)
			{
				base.mth_1190(p_0);
			}
		}
		else if (uint.MaxValue != 0)
		{
			base.mth_1190(p_0);
		}
	}

	public TelepenEncoding mth_1380()
	{
		_ = 4;
		if (1 == 0)
		{
		}
		return fld_1395;
	}

	public void mth_1381(TelepenEncoding p_0)
	{
		if (8u != 0)
		{
			fld_1395 = p_0;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!mth_1383(mth_1189()))
		{
			throw new BarcodeException(11000);
		}
		if (7u != 0)
		{
			base.mth_1226();
		}
		mth_1384();
	}

	public bool mth_1383(string p_0)
	{
		_ = 3;
		if (-1 == 0)
		{
		}
		if (fld_1395 == TelepenEncoding.fld_2237)
		{
			_ = 5;
			if (8 == 0)
			{
			}
			return Regex.IsMatch(p_0, fld_1399);
		}
		_ = 6;
		if (3 == 0)
		{
		}
		return Regex.IsMatch(p_0, fld_1398);
	}

	protected virtual void mth_1384()
	{
		if (7u != 0)
		{
			mth_1385();
		}
		int i;
		if (3u != 0)
		{
			i = 0;
		}
		for (; i < fld_1397.Length; i++)
		{
			byte b = fld_1397[i];
			byte b2;
			if (5u != 0)
			{
				b2 = b;
			}
			if (b2 != 127)
			{
				string text = mth_1386(fld_1394[b2]);
				for (int j = 0; j < text.Length; j++)
				{
					mth_1227(text[j] == '1', mth_1193());
				}
			}
		}
		if (mth_1201())
		{
			mth_1186(mth_1189());
		}
	}

	private void mth_1385()
	{
		if (fld_1395 == TelepenEncoding.fld_2237)
		{
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			ASCIIEncoding aSCIIEncoding2;
			if (2u != 0)
			{
				aSCIIEncoding2 = aSCIIEncoding;
			}
			byte[] bytes = aSCIIEncoding2.GetBytes(mth_1189());
			if (8u != 0)
			{
				fld_1396 = bytes;
			}
		}
		else
		{
			byte[] array = new byte[mth_1189().Length / 2];
			if (6u != 0)
			{
				fld_1396 = array;
			}
			int num = default;
			if (0 == 0)
			{
				num = 0;
			}
			int i;
			if (3u != 0)
			{
				i = 0;
			}
			for (; i < mth_1189().Length; i += 2)
			{
				if (mth_1189()[i + 1] == 'X' || mth_1189()[i + 1] == 'x')
				{
					fld_1396[num] = (byte)((byte)mth_1189()[i] - 48 + 17);
				}
				else
				{
					fld_1396[num] = mth_1387(mth_1189()[i], mth_1189()[i + 1]);
				}
				num++;
			}
		}
		if (mth_1203())
		{
			byte b = mth_1388(fld_1396);
			fld_1397 = new byte[fld_1396.Length + 3];
			fld_1397[fld_1397.Length - 2] = b;
		}
		else
		{
			fld_1397 = new byte[fld_1396.Length + 2];
		}
		fld_1397[0] = 95;
		fld_1397[fld_1397.Length - 1] = 122;
		for (int j = 0; j < fld_1396.Length; j++)
		{
			fld_1397[j + 1] = fld_1396[j];
		}
	}

	private string mth_1386(int p_0)
	{
		_ = 1;
		if (-1 == 0)
		{
		}
		return Convert.ToString(p_0, 2).PadLeft(16, '0');
	}

	private byte mth_1387(char p_0, char p_1)
	{
		char c = p_0;
		_ = 6;
		if (5 == 0)
		{
		}
		int num = ((byte)c - 48) * 10;
		char c2 = p_1;
		_ = 1;
		if (2 == 0)
		{
		}
		return (byte)(num + ((byte)c2 - 48) + 27);
	}

	private byte mth_1388(byte[] p_0)
	{
		int num;
		if (4u != 0)
		{
			num = 0;
		}
		int i;
		if (8u != 0)
		{
			i = 0;
		}
		for (; i < p_0.Length; i++)
		{
			int num2 = num + p_0[i];
			if (8u != 0)
			{
				num = num2;
			}
		}
		if (num % 127 != 0)
		{
			return (byte)(127 - num % 127);
		}
		return 0;
	}
}
