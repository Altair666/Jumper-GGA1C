using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal abstract class T172
{
	private string fld_1284;

	private double fld_1285;

	private double fld_1286;

	private double fld_1287;

	private bool fld_1288;

	private double fld_1289;

	private double fld_1290;

	private double fld_1291;

	private bool fld_1292;

	private double fld_1293;

	private bool fld_1294;

	private double fld_1295;

	private double fld_1296;

	private double fld_1297;

	private double fld_1298;

	protected T119 fld_1299;

	private object fld_1300;

	private bool fld_1301;

	private bool fld_1302;

	private bool fld_1303;

	private string fld_1304;

	private Hashtable fld_1305;

	protected T172()
	{
		if (8u != 0)
		{
			fld_1301 = true;
		}
		if (0 == 0)
		{
			fld_1302 = true;
		}
		if (5u != 0)
		{
			fld_1303 = true;
		}
		fld_1304 = string.Empty;
		fld_1305 = new Hashtable();
		fld_1285 = 0.2;
		fld_1290 = 0.2;
		fld_1291 = 0.1;
		fld_1286 = 1.0 / 96.0;
		fld_1287 = 2.0;
		fld_1284 = string.Empty;
		fld_1288 = false;
		fld_1292 = true;
		fld_1293 = 0.25;
		fld_1294 = false;
		fld_1289 = 0.0;
		fld_1297 = 0.03;
		fld_1295 = 0.08;
		fld_1296 = 0.02;
	}

	public string mth_1185()
	{
		_ = 2;
		if (6 == 0)
		{
		}
		return fld_1304;
	}

	public void mth_1186(string p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1304 = p_0;
		}
	}

	public object mth_1187()
	{
		_ = 6;
		if (6 == 0)
		{
		}
		return fld_1300;
	}

	public void mth_1188(object p_0)
	{
		if (5u != 0)
		{
			fld_1300 = p_0;
		}
	}

	public virtual string mth_1189()
	{
		_ = 1;
		if (5 == 0)
		{
		}
		return fld_1284;
	}

	public virtual void mth_1190(string p_0)
	{
		if (0 == 0)
		{
			fld_1284 = p_0;
		}
	}

	public double mth_1191()
	{
		_ = -1;
		if (1 == 0)
		{
		}
		return fld_1285;
	}

	public void mth_1192(double p_0)
	{
		if (8u != 0)
		{
			fld_1285 = p_0;
		}
	}

	public double mth_1193()
	{
		_ = 0;
		if (3 == 0)
		{
		}
		return fld_1286;
	}

	public void mth_1194(double p_0)
	{
		if (2u != 0)
		{
			fld_1286 = p_0;
		}
	}

	public double mth_1195()
	{
		_ = 2;
		if (3 == 0)
		{
		}
		return fld_1287;
	}

	public void mth_1196(double p_0)
	{
		if (0 == 0)
		{
			fld_1287 = p_0;
		}
	}

	public bool mth_1197()
	{
		_ = 5;
		if (3 == 0)
		{
		}
		return fld_1301;
	}

	public void mth_1198(bool p_0)
	{
		bool flag = p_0;
		if (4u != 0)
		{
			fld_1301 = flag;
		}
	}

	public bool mth_1199()
	{
		_ = 7;
		if (5 == 0)
		{
		}
		return fld_1302;
	}

	public void mth_1200(bool p_0)
	{
		bool flag = p_0;
		if (6u != 0)
		{
			fld_1302 = flag;
		}
	}

	public bool mth_1201()
	{
		_ = 3;
		if (6 == 0)
		{
		}
		return fld_1303;
	}

	public void mth_1202(bool p_0)
	{
		bool flag = p_0;
		if (2u != 0)
		{
			fld_1303 = flag;
		}
	}

	public bool mth_1203()
	{
		_ = 2;
		if (5 == 0)
		{
		}
		return fld_1288;
	}

	public void mth_1204(bool p_0)
	{
		bool flag = p_0;
		if (0 == 0)
		{
			fld_1288 = flag;
		}
	}

	public double mth_1205()
	{
		_ = 0;
		if (5 == 0)
		{
		}
		return fld_1290;
	}

	public void mth_1206(double p_0)
	{
		if (5u != 0)
		{
			fld_1290 = p_0;
		}
		if (true)
		{
			fld_1285 = p_0;
		}
	}

	public double mth_1207()
	{
		_ = 6;
		if (6 == 0)
		{
		}
		return fld_1291;
	}

	public void mth_1208(double p_0)
	{
		if (2u != 0)
		{
			fld_1291 = p_0;
		}
	}

	public bool mth_1209()
	{
		_ = 8;
		if (7 == 0)
		{
		}
		return fld_1292;
	}

	public void mth_1210(bool p_0)
	{
		bool flag = p_0;
		if (6u != 0)
		{
			fld_1292 = flag;
		}
	}

	public double mth_1211()
	{
		_ = 1;
		if (2 == 0)
		{
		}
		return fld_1293;
	}

	public void mth_1212(double p_0)
	{
		if (6u != 0)
		{
			fld_1293 = p_0;
		}
	}

	public double mth_1213()
	{
		_ = 6;
		if (2 == 0)
		{
		}
		return fld_1289;
	}

	public void mth_1214(double p_0)
	{
		if (7u != 0)
		{
			fld_1289 = p_0;
		}
	}

	public double mth_1215()
	{
		_ = 2;
		if (6 == 0)
		{
		}
		return fld_1295;
	}

	public void mth_1216(double p_0)
	{
		if (4u != 0)
		{
			fld_1295 = p_0;
		}
		double num = p_0 * 3.0;
		if (4u != 0)
		{
			fld_1285 = num;
		}
	}

	public double mth_1217()
	{
		_ = 3;
		if (4 == 0)
		{
		}
		return fld_1296;
	}

	public void mth_1218(double p_0)
	{
		if (8u != 0)
		{
			fld_1296 = p_0;
		}
	}

	public double mth_1219()
	{
		_ = 6;
		if (false)
		{
		}
		return fld_1297;
	}

	public void mth_1220(double p_0)
	{
		if (4u != 0)
		{
			fld_1297 = p_0;
		}
	}

	public double mth_1221()
	{
		_ = 3;
		if (8 == 0)
		{
		}
		return fld_1298;
	}

	public void mth_1222(double p_0)
	{
		if (7u != 0)
		{
			fld_1298 = p_0;
		}
	}

	internal void mth_1223(T119 p_0)
	{
		if (6u != 0)
		{
			fld_1299 = p_0;
		}
	}

	internal T119 mth_1224()
	{
		if (fld_1299 == null)
		{
			T119 t = new T119();
			if (7u != 0)
			{
				fld_1299 = t;
			}
		}
		return fld_1299;
	}

	public Hashtable mth_1225()
	{
		_ = 8;
		if (7 == 0)
		{
		}
		return fld_1305;
	}

	internal virtual void mth_1226()
	{
		T119 t = new T119();
		if (uint.MaxValue != 0)
		{
			fld_1299 = t;
		}
	}

	internal void mth_1227(bool p_0, double p_1)
	{
		if (p_0)
		{
			T152 item = ((!fld_1294) ? new T152(fld_1289, 0.0, p_1 + fld_1298, fld_1285) : new T152(fld_1289, 0.0, p_1 + fld_1298, fld_1293));
			fld_1299.mth_485().Add(item);
			double num = fld_1289 + (p_1 + fld_1298);
			if (3u != 0)
			{
				fld_1289 = num;
			}
		}
		else
		{
			double num2 = fld_1289 + (p_1 - fld_1298);
			if (6u != 0)
			{
				fld_1289 = num2;
			}
		}
	}

	internal void mth_1228(bool p_0, double p_1, double p_2, double p_3)
	{
		if (p_0)
		{
			fld_1299.mth_485().Add(new T152(fld_1289, p_3, p_1 + fld_1298, p_2));
			double num = fld_1289 + (p_1 + fld_1298);
			if (3u != 0)
			{
				fld_1289 = num;
			}
		}
		else
		{
			double num2 = fld_1289 + (p_1 - fld_1298);
			if (0 == 0)
			{
				fld_1289 = num2;
			}
		}
	}

	internal void mth_1229(string p_0, string p_1)
	{
		int i;
		if (8u != 0)
		{
			i = 0;
		}
		for (; i < p_1.Length; i++)
		{
			if (p_0[i] == 'n')
			{
				bool p_2 = p_1[i] == 'b';
				double p_3 = fld_1286;
				if (true)
				{
					mth_1227(p_2, p_3);
				}
			}
			else if (p_0[i] == 'w')
			{
				bool p_4 = p_1[i] == 'b';
				double p_5 = fld_1286 * fld_1287;
				if (7u != 0)
				{
					mth_1227(p_4, p_5);
				}
			}
			else if (T110.mth_451(p_0[i]))
			{
				mth_1227(p_1[i] == 'b', fld_1286 * (double)(p_0[i] - 48));
			}
		}
	}

	internal void mth_1230(string p_0, string p_1, double p_2, double p_3)
	{
		int i;
		if (5u != 0)
		{
			i = 0;
		}
		for (; i < p_1.Length; i++)
		{
			if (p_0[i] == 'n')
			{
				bool p_4 = p_1[i] == 'b';
				double p_5 = fld_1286;
				if (uint.MaxValue != 0)
				{
					mth_1228(p_4, p_5, p_2, p_3);
				}
			}
			else if (p_0[i] == 'w')
			{
				bool p_6 = p_1[i] == 'b';
				double p_7 = fld_1286 * fld_1287;
				if (0 == 0)
				{
					mth_1228(p_6, p_7, p_2, p_3);
				}
			}
			else if (T110.mth_451(p_0[i]))
			{
				mth_1228(p_1[i] == 'b', fld_1286 * (double)(p_0[i] - 48), p_2, p_3);
			}
		}
	}

	internal void mth_1231(string p_0)
	{
		int num;
		if (2u != 0)
		{
			num = 0;
		}
		while (num < p_0.Length)
		{
			if (p_0[num] == '0')
			{
				fld_1299.mth_485().Add(new T152(fld_1289, fld_1290 - fld_1291, fld_1286 + fld_1298, fld_1291));
			}
			else
			{
				fld_1299.mth_485().Add(new T152(fld_1289, 0.0, fld_1286 + fld_1298, fld_1290));
			}
			double num2 = fld_1289 + (fld_1286 + fld_1286 * fld_1287);
			if (uint.MaxValue != 0)
			{
				fld_1289 = num2;
			}
			int num3 = num + 1;
			if (5u != 0)
			{
				num = num3;
			}
		}
	}

	internal void mth_1232(double p_0, double p_1, double p_2)
	{
		_ = 5;
		if (-1 == 0)
		{
		}
		List<T152> list = fld_1299.mth_485();
		_ = 2;
		if (false)
		{
		}
		_ = 2;
		if (8 == 0)
		{
		}
		list.Add(new T152(p_0, p_1, p_2, p_2));
	}

	internal void mth_1233(double p_0, double p_1, double p_2, double p_3, bool p_4)
	{
		_ = 1;
		if (8 == 0)
		{
		}
		List<T152> list = fld_1299.mth_485();
		_ = 4;
		if (-1 == 0)
		{
		}
		_ = 7;
		if (4 == 0)
		{
		}
		list.Add(new T152(p_0, p_1, p_2, p_3, p_4));
	}

	public byte mth_1234(char p_0)
	{
		return Encoding.GetEncoding(1252).GetBytes(p_0.ToString(CultureInfo.InvariantCulture))[0];
	}

	public string mth_1235(byte[] p_0)
	{
		Encoding encoding = Encoding.GetEncoding(1252);
		_ = 8;
		if (8 == 0)
		{
		}
		return encoding.GetString(p_0);
	}

	public byte[] mth_1236(string p_0)
	{
		Encoding encoding = Encoding.GetEncoding(1252);
		_ = 3;
		if (5 == 0)
		{
		}
		return encoding.GetBytes(p_0);
	}

	public static int mth_1237(string[] p_0, string p_1)
	{
		int num;
		if (5u != 0)
		{
			num = 0;
		}
		while (num < p_0.Length)
		{
			if (p_0[num].CompareTo(p_1) == 0)
			{
				return num;
			}
			int num2 = num + 1;
			if (6u != 0)
			{
				num = num2;
			}
		}
		return -1;
	}

	public static int mth_1238(int[] p_0, int p_1)
	{
		int num;
		if (5u != 0)
		{
			num = 0;
		}
		while (num < p_0.Length)
		{
			if (p_0[num] == p_1)
			{
				return num;
			}
			int num2 = num + 1;
			if (8u != 0)
			{
				num = num2;
			}
		}
		return -1;
	}

	public static int mth_1239(string[][] p_0, string p_1)
	{
		int num;
		if (true)
		{
			num = 0;
		}
		while (num < p_0.Length)
		{
			if (p_1.CompareTo(p_0[num][0]) == 0)
			{
				return num;
			}
			int num2 = num + 1;
			if (uint.MaxValue != 0)
			{
				num = num2;
			}
		}
		return -1;
	}

	internal void mth_1240(bool p_0)
	{
		bool flag = p_0;
		if (2u != 0)
		{
			fld_1294 = flag;
		}
	}

	internal void mth_1241(char p_0)
	{
		switch (p_0)
		{
		case '0':
		case 'F':
			fld_1299.mth_485().Add(new T152(fld_1289, 0.0, fld_1296 + fld_1298, fld_1295 * 3.0));
			break;
		case '1':
		case 'A':
			fld_1299.mth_485().Add(new T152(fld_1289, 0.0, fld_1296 + fld_1298, fld_1295 * 2.0));
			break;
		case '3':
		case 'T':
			fld_1299.mth_485().Add(new T152(fld_1289, fld_1295, fld_1296 + fld_1298, fld_1295));
			break;
		case '2':
		case 'D':
			fld_1299.mth_485().Add(new T152(fld_1289, fld_1295, fld_1296 + fld_1298, fld_1295 * 2.0));
			break;
		}
		double num = fld_1289 + (fld_1296 + fld_1297);
		if (uint.MaxValue != 0)
		{
			fld_1289 = num;
		}
	}

	public static int mth_1242(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (6u != 0)
			{
				num = 0;
			}
			int num2;
			if (3u != 0)
			{
				num2 = 0;
			}
			bool flag;
			if (true)
			{
				flag = true;
			}
			for (int num3 = p_0.Length - 1; num3 >= 0; num3--)
			{
				if (flag)
				{
					num2 += int.Parse(p_0[num3].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				else
				{
					num += int.Parse(p_0[num3].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				flag = !flag;
			}
			int num4 = (num2 * 3 + num) % 10;
			if (num4 != 0)
			{
				num4 = 10 - num4;
			}
			return num4;
		}
		throw new BarcodeException(13000);
	}

	public static int mth_1243(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (7u != 0)
			{
				num = 0;
			}
			int num2;
			if (4u != 0)
			{
				num2 = 0;
			}
			bool flag;
			if (4u != 0)
			{
				flag = false;
			}
			for (int i = 0; i < p_0.Length; i++)
			{
				if (flag)
				{
					num2 += int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				else
				{
					num += int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				flag = !flag;
			}
			int num3 = (num2 * 9 + num * 4) % 10;
			if (num3 != 0)
			{
				num3 = 10 - num3;
			}
			return num3;
		}
		throw new BarcodeException(13000);
	}

	public static int mth_1244(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (6u != 0)
			{
				num = 0;
			}
			int num2;
			if (2u != 0)
			{
				num2 = 0;
			}
			bool flag;
			if (7u != 0)
			{
				flag = false;
			}
			int num3 = 0;
			for (int i = 0; i < p_0.Length; i++)
			{
				if (flag)
				{
					num2 += int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				else
				{
					num3 = int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) * 2;
					num = ((num3 <= 9) ? (num + num3) : (num + (int.Parse(num3.ToString().Substring(0, 1)) + int.Parse(num3.ToString().Substring(1, 1)))));
				}
				flag = !flag;
			}
			int num4 = (num2 + num) % 10;
			if (num4 != 0)
			{
				num4 = 10 - num4;
			}
			return num4;
		}
		throw new BarcodeException(13000);
	}

	public static int mth_1245(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (6u != 0)
			{
				num = 0;
			}
			int num2;
			if (3u != 0)
			{
				num2 = 0;
			}
			bool flag;
			if (2u != 0)
			{
				flag = false;
			}
			for (int i = 0; i < p_0.Length; i++)
			{
				if (flag)
				{
					num2 += int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				else
				{
					num += int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				flag = !flag;
			}
			int num3 = (num2 * 3 + num) % 10;
			if (num3 != 0)
			{
				num3 = 10 - num3;
			}
			return num3;
		}
		throw new BarcodeException(13000);
	}

	public static int mth_1246(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (4u != 0)
			{
				num = 0;
			}
			int num2;
			if (4u != 0)
			{
				num2 = 0;
			}
			bool flag;
			if (2u != 0)
			{
				flag = false;
			}
			int num3 = 0;
			for (int i = 0; i < p_0.Length; i++)
			{
				if (flag)
				{
					num2 += int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				else
				{
					num += int.Parse(p_0[i].ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
				flag = !flag;
			}
			string text = (num2 * 11 + num).ToString();
			num3 = 0;
			for (int j = 0; j < text.Length; j++)
			{
				num3 += int.Parse(text.Substring(j, 1));
			}
			return num3 % 10;
		}
		throw new BarcodeException(13000);
	}

	public static int mth_1247(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (7u != 0)
			{
				num = 0;
			}
			int i;
			if (2u != 0)
			{
				i = 0;
			}
			for (; i < p_0.Length; i++)
			{
				int num2 = num + (byte)p_0[i] * (i + 2);
				if (5u != 0)
				{
					num = num2;
				}
			}
			return num % 97;
		}
		throw new BarcodeException(13000);
	}

	public static int mth_1248(string p_0)
	{
		_ = -1;
		if (3 == 0)
		{
		}
		if (p_0 != null)
		{
			_ = 7;
			if (8 == 0)
			{
			}
			if (p_0.Length > 0)
			{
				_ = 8;
				if (2 == 0)
				{
				}
				return int.Parse(p_0) % 7;
			}
		}
		throw new BarcodeException(13000);
	}

	public static int mth_1249(string p_0)
	{
		if (p_0 != null && p_0.Length == 8)
		{
			string text = default;
			if (0 == 0)
			{
				text = "86423597";
			}
			int num;
			if (2u != 0)
			{
				num = 0;
			}
			int i;
			if (uint.MaxValue != 0)
			{
				i = 0;
			}
			for (; i < p_0.Length; i++)
			{
				num += ((byte)p_0[i] - 48) * ((byte)text[i] - 48);
			}
			int num2 = num % 11;
			return num2 switch
			{
				1 => throw new BarcodeException(13000),
				0 => 0,
				_ => 11 - num2,
			};
		}
		throw new BarcodeException(13000);
	}

	public static bool mth_1250(string p_0, string p_1)
	{
		_ = -1;
		if (6 == 0)
		{
		}
		_ = 2;
		if (6 == 0)
		{
		}
		return Regex.IsMatch(p_0, p_1);
	}

	public virtual bool mth_1251()
	{
		return false;
	}
}
