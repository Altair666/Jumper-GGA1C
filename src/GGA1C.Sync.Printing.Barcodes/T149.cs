using System;
using System.Text;
using Neodynamic.SDK.Barcode;

internal class T149 : T172
{
	private static string fld_1054;

	private string fld_1055;

	private string fld_1056;

	private string fld_1057;

	private string fld_1058;

	private string fld_1059;

	private string fld_1060;

	private string fld_1061;

	private string fld_1062;

	private string fld_1063;

	private string[] fld_1064;

	private string[] fld_1065;

	private bool fld_1066;

	public T149()
	{
		if (8u != 0)
		{
			fld_1055 = "01234";
		}
		if (uint.MaxValue != 0)
		{
			fld_1056 = "^[0-4]*$";
		}
		if (2u != 0)
		{
			fld_1057 = "1234";
		}
		if (3u != 0)
		{
			fld_1058 = "0123456789ABCDE";
		}
		if (3u != 0)
		{
			fld_1059 = "^[0-9A-E]*$";
		}
		if (8u != 0)
		{
			fld_1060 = "0123456789";
		}
		if (2u != 0)
		{
			fld_1061 = "^[0-9]*$";
		}
		if (3u != 0)
		{
			fld_1062 = "0123456789";
		}
		if (true)
		{
			fld_1063 = "^[0-9]*$";
		}
		string[] array = new string[32]
		{
			"000001", "000010", "000100", "000111", "001000", "001011", "001101", "001110", "010000", "010011",
			"010101", "010110", "011001", "011010", "011100", "011111", "100000", "100011", "100101", "100110",
			"101001", "101010", "101100", "101111", "110001", "110010", "110100", "110111", "111000", "111011",
			"111101", "111110"
		};
		if (0 == 0)
		{
			fld_1064 = array;
		}
		fld_1065 = new string[30]
		{
			"000011", "000101", "000110", "001001", "001010", "001100", "001111", "010001", "010010", "010100",
			"010111", "011000", "011011", "011101", "011110", "100001", "100010", "100100", "100111", "101000",
			"101011", "101101", "101110", "110000", "110011", "110101", "110110", "111001", "111010", "111100"
		};
	}

	static T149()
	{
		if (0 == 0)
		{
			fld_1054 = "^[0-9A-Z\\s]*$";
		}
	}

	public bool mth_692()
	{
		_ = 1;
		if (4 == 0)
		{
		}
		return fld_1066;
	}

	public void mth_693(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_1066 = flag;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		if (!T172.mth_1250(mth_1189().ToUpper(), fld_1054))
		{
			throw new BarcodeException(11000);
		}
		if (mth_692())
		{
			if (mth_1189().Length != 26)
			{
				throw new BarcodeException(11000);
			}
		}
		else if (mth_1189().Length != 22)
		{
			throw new BarcodeException(11000);
		}
		if (7u != 0)
		{
			base.mth_1226();
		}
		mth_695();
	}

	protected virtual void mth_695()
	{
		string text = mth_1189().ToUpper();
		string text2;
		if (uint.MaxValue != 0)
		{
			text2 = text;
		}
		string[] array = new string[6];
		string[] array2;
		if (3u != 0)
		{
			array2 = array;
		}
		array2[0] = text2.Substring(0, 1);
		if (!T172.mth_1250(array2[0], fld_1056))
		{
			throw new BarcodeException(11000, "Invalid Mailmark mailpiece physical format");
		}
		array2[1] = text2.Substring(1, 1);
		if (array2[1] != "1")
		{
			throw new BarcodeException(11000, "Invalid Mailmark Version ID");
		}
		array2[2] = text2.Substring(2, 1);
		if (!T172.mth_1250(array2[2], fld_1059))
		{
			throw new BarcodeException(11000, "Invalid Mailmark mailpiece class");
		}
		if (fld_1066)
		{
			array2[3] = text2.Substring(3, 6);
			if (!T172.mth_1250(array2[3], fld_1061))
			{
				throw new BarcodeException(11000, "Invalid Mailmark six digit supply chain ID");
			}
			array2[4] = text2.Substring(9, 8);
			if (!T172.mth_1250(array2[4], fld_1063))
			{
				throw new BarcodeException(11000, "Invalid Mailmark eight digit item ID");
			}
			array2[5] = text2.Substring(17, 9);
		}
		else
		{
			array2[3] = text2.Substring(3, 2);
			if (!T172.mth_1250(array2[3], fld_1061))
			{
				throw new BarcodeException(11000, "Invalid Mailmark two digit supply chain ID");
			}
			array2[4] = text2.Substring(5, 8);
			if (!T172.mth_1250(array2[4], fld_1063))
			{
				throw new BarcodeException(11000, "Invalid Mailmark eight digit item ID");
			}
			array2[5] = text2.Substring(13, 9);
		}
		string[] array3 = new string[5];
		string[] array4 = default;
		if (0 == 0)
		{
			array4 = array3;
		}
		array4[0] = fld_1055;
		array4[1] = fld_1057;
		array4[2] = fld_1058;
		array4[3] = fld_1060;
		array4[4] = fld_1062;
		int[] array5 = new int[5];
		int[] array6;
		if (5u != 0)
		{
			array6 = array5;
		}
		array6[0] = 5;
		array6[1] = 4;
		array6[2] = 15;
		array6[3] = 10;
		array6[4] = 10;
		ulong[] array7 = new ulong[6];
		ulong[] array8;
		if (3u != 0)
		{
			array8 = array7;
		}
		int i;
		if (3u != 0)
		{
			i = 0;
		}
		for (; i <= 4; i++)
		{
			int num;
			if (6u != 0)
			{
				num = 0;
			}
			int j;
			if (8u != 0)
			{
				j = 0;
			}
			for (; j < array2[i].Length; j++)
			{
				int num2 = num * array6[i];
				if (6u != 0)
				{
					num = num2;
				}
				int num3 = num + array4[i].IndexOf(array2[i][j]);
				if (uint.MaxValue != 0)
				{
					num = num3;
				}
			}
			array8[i] = (ulong)num;
		}
		if (array2[5] == "XY11     ")
		{
			array8[5] = 0uL;
		}
		else
		{
			string text3 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
			string text4 = "ABDEFGHJLNPQRSTUWXYZ";
			string text5 = "0123456789";
			string[] array9 = new string[6] { "FNFNLLNLS", "FFNNLLNLS", "FFNNNLLNL", "FFNFNLLNL", "FNNLLNLSS", "FNNNLLNLS" };
			long[] array10 = new long[6] { 0L, 5408000000L, 5408000000L, 54080000000L, 140608000000L, 208000000L };
			string empty = string.Empty;
			empty = ((text3.IndexOf(array2[5][0]) < 0) ? (empty + "X") : (empty + "F"));
			if (text3.IndexOf(array2[5][1]) >= 0)
			{
				empty += "F";
			}
			else
			{
				empty = ((text5.IndexOf(array2[5][1]) < 0) ? (empty + "X") : (empty + "N"));
			}
			if (text3.IndexOf(array2[5][2]) >= 0)
			{
				empty += "F";
			}
			else
			{
				empty = ((text5.IndexOf(array2[5][2]) < 0) ? (empty + "X") : (empty + "N"));
			}
			if (text4.IndexOf(array2[5][3]) >= 0)
			{
				empty += "L";
			}
			else if (text3.IndexOf(array2[5][3]) >= 0)
			{
				empty += "F";
			}
			else
			{
				empty = ((text5.IndexOf(array2[5][3]) < 0) ? (empty + "X") : (empty + "N"));
			}
			if (text4.IndexOf(array2[5][4]) >= 0)
			{
				empty += "L";
			}
			else
			{
				empty = ((text5.IndexOf(array2[5][4]) < 0) ? (empty + "X") : (empty + "N"));
			}
			if (text4.IndexOf(array2[5][5]) >= 0)
			{
				empty += "L";
			}
			else
			{
				empty = ((text5.IndexOf(array2[5][5]) < 0) ? (empty + "X") : (empty + "N"));
			}
			if (text4.IndexOf(array2[5][6]) >= 0)
			{
				empty += "L";
			}
			else
			{
				empty = ((text5.IndexOf(array2[5][6]) < 0) ? (empty + "X") : (empty + "N"));
			}
			if (text4.IndexOf(array2[5][7]) >= 0)
			{
				empty += "L";
			}
			else if (text5.IndexOf(array2[5][7]) >= 0)
			{
				empty += "N";
			}
			else
			{
				empty = ((array2[5][8] != ' ') ? (empty + "X") : (empty + "S"));
			}
			if (text4.IndexOf(array2[5][8]) >= 0)
			{
				empty += "L";
			}
			else
			{
				empty = ((array2[5][8] != ' ') ? (empty + "X") : (empty + "S"));
			}
			int num4 = -1;
			for (int k = 0; k < array9.Length; k++)
			{
				if (empty == array9[k])
				{
					num4 = k;
					break;
				}
			}
			if (num4 == -1)
			{
				throw new BarcodeException(11000, "Invalid Destination Postcode Plus DPS");
			}
			ulong num5 = 1uL;
			ulong num6 = 0uL;
			for (int l = 0; l <= 8; l++)
			{
				char c = array2[5][l];
				if (c != ' ')
				{
					if (empty[l] == 'F')
					{
						num6 *= 26;
						num6 += (ulong)text3.IndexOf(c);
					}
					else if (empty[l] == 'L')
					{
						num6 *= 20;
						num6 += (ulong)text4.IndexOf(c);
					}
					else if (empty[l] == 'N')
					{
						num6 *= 10;
						num6 += (ulong)text5.IndexOf(c);
					}
				}
			}
			array8[5] = num5 + num6;
			for (int m = 0; m <= num4; m++)
			{
				array8[5] += (ulong)array10[m];
			}
		}
		ulong num7 = array8[5];
		int num8 = 0;
		int num9 = 12;
		byte[] p_ = new byte[12];
		for (num8 = 0; num8 < 8; num8++)
		{
			p_[num9 - num8 - 1] = (byte)(num7 >> num8 * 8);
		}
		mth_696(ref p_, 100000000uL);
		num7 = array8[4];
		mth_698(ref p_, num7);
		if (fld_1066)
		{
			mth_696(ref p_, 1000000uL);
		}
		else
		{
			mth_696(ref p_, 100uL);
		}
		num7 = array8[3];
		mth_698(ref p_, num7);
		mth_696(ref p_, 15uL);
		num7 = array8[2];
		mth_698(ref p_, num7);
		mth_696(ref p_, 5uL);
		num7 = array8[0];
		mth_698(ref p_, num7);
		mth_696(ref p_, 4uL);
		num7 = array8[1];
		mth_698(ref p_, num7);
		int num10 = (fld_1066 ? 19 : 16);
		int num11 = (fld_1066 ? 11 : 9);
		int[] array11 = new int[num10];
		uint p_2 = 0u;
		for (int num12 = num10 - 1; num12 >= 0; num12--)
		{
			mth_697(ref p_, (num12 >= num11) ? 32u : 30u, ref p_2);
			array11[num12] = (int)p_2;
		}
		T207 t = new T207();
		t.mth_1416(37);
		int num13 = (fld_1066 ? 7 : 6);
		t.mth_1417(num13, 1);
		int[] p_3 = new int[array11.Length + num13 + 1];
		Array.Copy(array11, p_3, array11.Length);
		t.mth_1418(ref p_3, array11.Length);
		int num14 = (fld_1066 ? 26 : 22);
		num11 = (fld_1066 ? 10 : 8);
		int[] array12 = new int[num14];
		for (int n = 0; n < array12.Length; n++)
		{
			if (n <= num11)
			{
				array12[n] = Convert.ToInt32(fld_1065[p_3[n]], 2);
			}
			else
			{
				array12[n] = Convert.ToInt32(fld_1064[p_3[n]], 2);
			}
		}
		int[] array13 = new int[26]
		{
			2, 5, 7, 8, 13, 14, 15, 16, 21, 22,
			23, 0, 1, 3, 4, 6, 9, 10, 11, 12,
			17, 18, 19, 20, 24, 25
		};
		int[] array14 = new int[22]
		{
			3, 5, 7, 11, 13, 14, 16, 17, 19, 0,
			1, 2, 4, 6, 8, 9, 10, 12, 15, 18,
			20, 21
		};
		int[] array15 = new int[num14];
		for (int num15 = 0; num15 < num14; num15++)
		{
			if (fld_1066)
			{
				array15[array13[num15]] = array12[num15];
			}
			else
			{
				array15[array14[num15]] = array12[num15];
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text6 = null;
		bool[] array16 = new bool[6];
		for (int num16 = 0; num16 < num14; num16++)
		{
			text6 = Convert.ToString(array15[num16], 2).PadLeft(6, '0');
			if (num16 % 2 == 0)
			{
				array16[0] = text6[0] == '1';
				array16[1] = text6[3] == '1';
				array16[2] = text6[1] == '1';
				array16[3] = text6[4] == '1';
				array16[4] = text6[2] == '1';
				array16[5] = text6[5] == '1';
			}
			else
			{
				array16[0] = text6[3] == '1';
				array16[1] = text6[0] == '1';
				array16[2] = text6[4] == '1';
				array16[3] = text6[1] == '1';
				array16[4] = text6[5] == '1';
				array16[5] = text6[2] == '1';
			}
			if (array16[0] && array16[1])
			{
				stringBuilder.Append('F');
			}
			else if (array16[0] && !array16[1])
			{
				stringBuilder.Append('A');
			}
			else if (!array16[0] && array16[1])
			{
				stringBuilder.Append('D');
			}
			else if (!array16[0] && !array16[1])
			{
				stringBuilder.Append('T');
			}
			if (array16[2] && array16[3])
			{
				stringBuilder.Append('F');
			}
			else if (array16[2] && !array16[3])
			{
				stringBuilder.Append('A');
			}
			else if (!array16[2] && array16[3])
			{
				stringBuilder.Append('D');
			}
			else if (!array16[2] && !array16[3])
			{
				stringBuilder.Append('T');
			}
			if (array16[4] && array16[5])
			{
				stringBuilder.Append('F');
			}
			else if (array16[4] && !array16[5])
			{
				stringBuilder.Append('A');
			}
			else if (!array16[4] && array16[5])
			{
				stringBuilder.Append('D');
			}
			else if (!array16[4] && !array16[5])
			{
				stringBuilder.Append('T');
			}
		}
		for (int num17 = 0; num17 < stringBuilder.Length; num17++)
		{
			mth_1241(stringBuilder[num17]);
		}
		if (mth_1201())
		{
			mth_1186(mth_1189());
		}
	}

	private bool mth_696(ref byte[] p_0, ulong p_1)
	{
		if (p_0 == null)
		{
			return false;
		}
		int num = p_0.Length;
		int num2;
		if (8u != 0)
		{
			num2 = num;
		}
		if (num2 < 4)
		{
			return false;
		}
		if (num2 % 4 != 0)
		{
			return false;
		}
		long num3 = 0L;
		ulong num4;
		if (6u != 0)
		{
			num4 = (ulong)num3;
		}
		int num5 = num2 - 1;
		int num6;
		if (5u != 0)
		{
			num6 = num5;
		}
		while (num6 > 0)
		{
			ulong num7 = p_0[num6];
			ulong num8;
			if (2u != 0)
			{
				num8 = num7;
			}
			num8 |= (ulong)p_0[num6 - 1] << 8;
			num8 |= (ulong)p_0[num6 - 2] << 16;
			num8 |= (ulong)p_0[num6 - 3] << 24;
			num8 *= p_1;
			num8 += num4;
			p_0[num6] = (byte)num8;
			p_0[num6 - 1] = (byte)(num8 >> 8);
			p_0[num6 - 2] = (byte)(num8 >> 16);
			p_0[num6 - 3] = (byte)(num8 >> 24);
			num4 = num8 >> 32;
			num6 -= 4;
		}
		return true;
	}

	private bool mth_697(ref byte[] p_0, uint p_1, ref uint p_2)
	{
		if (p_0 == null)
		{
			return false;
		}
		int num = p_0.Length;
		int num2;
		if (true)
		{
			num2 = num;
		}
		if (num2 < 4)
		{
			return false;
		}
		if (num2 % 4 != 0)
		{
			return false;
		}
		if (p_1 == 0)
		{
			return false;
		}
		long num3 = 0L;
		ulong num4;
		if (5u != 0)
		{
			num4 = (ulong)num3;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		for (; i < num2; i += 4)
		{
			ulong num5 = num4 << 32;
			ulong num6;
			if (3u != 0)
			{
				num6 = num5;
			}
			num6 |= (ulong)p_0[i] << 24;
			num6 |= (ulong)p_0[i + 1] << 16;
			num6 |= (ulong)p_0[i + 2] << 8;
			num6 |= p_0[i + 3];
			num4 = num6 % p_1;
			num6 /= p_1;
			p_0[i] = (byte)(num6 >> 24);
			p_0[i + 1] = (byte)(num6 >> 16);
			p_0[i + 2] = (byte)(num6 >> 8);
			p_0[i + 3] = (byte)num6;
		}
		p_2 = (uint)num4;
		return true;
	}

	private bool mth_698(ref byte[] p_0, ulong p_1)
	{
		if (p_0 == null)
		{
			return false;
		}
		int num = p_0.Length;
		int num2;
		if (6u != 0)
		{
			num2 = num;
		}
		if (num2 < 4)
		{
			return false;
		}
		if (num2 % 4 != 0)
		{
			return false;
		}
		ulong num3 = p_0[num2 - 1];
		ulong num4;
		if (5u != 0)
		{
			num4 = num3;
		}
		ulong num5 = num4 | ((ulong)p_0[num2 - 2] << 8);
		if (7u != 0)
		{
			num4 = num5;
		}
		ulong num6 = num4 | ((ulong)p_0[num2 - 3] << 16);
		if (6u != 0)
		{
			num4 = num6;
		}
		num4 |= (ulong)p_0[num2 - 4] << 24;
		num4 += p_1;
		p_0[num2 - 1] = (byte)num4;
		p_0[num2 - 2] = (byte)(num4 >> 8);
		p_0[num2 - 3] = (byte)(num4 >> 16);
		p_0[num2 - 4] = (byte)(num4 >> 24);
		bool flag = num4 > uint.MaxValue;
		int num7 = num2 - 5;
		while (flag && num7 > 0)
		{
			num4 = 1uL + (ulong)p_0[num7];
			p_0[num7] = (byte)num4;
			flag = num4 > 255;
			num7--;
		}
		return !flag;
	}
}
