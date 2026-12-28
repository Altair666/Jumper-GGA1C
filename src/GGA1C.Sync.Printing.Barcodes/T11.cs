using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T11 : T172
{
	private static string[] fld_42;

	protected string fld_43;

	private static Hashtable fld_44;

	private static string fld_45;

	internal int fld_46;

	internal short fld_47;

	private string fld_48;

	internal static string fld_49;

	private bool fld_50;

	private static string[] fld_51;

	private static string[] fld_52;

	static T11()
	{
		Hashtable hashtable = new Hashtable();
		if (true)
		{
			fld_44 = hashtable;
		}
		if (6u != 0)
		{
			fld_45 = "bwbwbw";
		}
		if (2u != 0)
		{
			fld_49 = "(10)(21)(22)(240)(241)(242)(243)(250)(251)(253)(254)(255)(30)(37)(390)(391)(392)(393)(400)(401)(402)(403)(420)(421)(422)(423)(424)(425)(426)(7001)(7002)(7003)(7004)(7005)(7007)(7008)(7009)(7030)(7031)(7032)(7033)(7034)(7035)(7036)(7037)(7038)(7039)(7020)(7021)(7022)(7023)(8001)(8002)(8003)(8004)(8005)(8006)(8007)(8008)(8018)(8020)(8100)(8101)(8102)(8110)(90)(91)(92)(93)(94)(95)(96)(97)(98)(99)(243)(255)(427)(710)(711)(712)(713)(8010)(8011)(8017)(8019)(8200)(8012)(8112)";
		}
		string[] array = new string[275]
		{
			"971", "978", "008", "012", "840", "978", "973", "951", "951", "032",
			"051", "533", "036", "978", "944", "044", "048", "050", "052", "974",
			"978", "084", "952", "060", "356", "064", "068", "984", "840", "977",
			"072", "578", "986", "840", "096", "975", "952", "108", "132", "116",
			"950", "124", "136", "950", "950", "152", "990", "156", "036", "036",
			"170", "970", "174", "976", "950", "554", "188", "952", "191", "192",
			"931", "532", "978", "203", "208", "262", "951", "214", "840", "818",
			"222", "840", "950", "232", "978", "230", "978", "238", "208", "242",
			"978", "978", "978", "953", "978", "950", "270", "981", "978", "936",
			"292", "978", "208", "951", "978", "840", "320", "826", "324", "952",
			"328", "332", "840", "036", "978", "340", "344", "348", "352", "356",
			"360", "960", "364", "368", "978", "826", "376", "978", "388", "392",
			"826", "400", "398", "404", "036", "408", "410", "414", "417", "418",
			"978", "422", "426", "710", "430", "434", "756", "978", "978", "446",
			"807", "969", "454", "458", "462", "952", "978", "840", "978", "478",
			"480", "978", "965", "484", "979", "840", "498", "978", "496", "978",
			"951", "504", "943", "104", "516", "710", "036", "524", "978", "953",
			"554", "558", "952", "566", "554", "036", "840", "578", "512", "586",
			"840", "590", "840", "598", "600", "604", "608", "554", "985", "978",
			"840", "634", "978", "946", "643", "646", "978", "654", "951", "951",
			"978", "978", "951", "882", "978", "678", "682", "952", "941", "690",
			"694", "702", "532", "994", "978", "978", "090", "706", "710", "728",
			"978", "144", "938", "968", "578", "748", "752", "756", "947", "948",
			"760", "901", "972", "834", "764", "840", "952", "554", "776", "780",
			"788", "949", "934", "840", "036", "800", "980", "784", "826", "840",
			"840", "997", "858", "940", "860", "548", "937", "704", "840", "840",
			"953", "504", "886", "967", "932", "955", "956", "957", "958", "963",
			"999", "959", "964", "962", "961"
		};
		if (0 == 0)
		{
			fld_51 = array;
		}
		string[] array2 = new string[249]
		{
			"004", "008", "012", "016", "020", "024", "660", "010", "028", "032",
			"051", "533", "036", "040", "031", "044", "048", "050", "052", "112",
			"056", "084", "204", "060", "064", "068", "535", "070", "072", "074",
			"076", "086", "096", "100", "854", "108", "116", "120", "124", "132",
			"136", "140", "148", "152", "156", "162", "166", "170", "174", "178",
			"180", "184", "188", "191", "192", "531", "196", "203", "384", "208",
			"262", "212", "214", "218", "818", "222", "226", "232", "233", "231",
			"238", "234", "242", "246", "250", "254", "258", "260", "266", "270",
			"268", "276", "288", "292", "300", "304", "308", "312", "316", "320",
			"831", "324", "624", "328", "332", "334", "336", "340", "344", "348",
			"352", "356", "360", "364", "368", "372", "833", "376", "380", "388",
			"392", "832", "400", "398", "404", "296", "408", "410", "414", "417",
			"418", "428", "422", "426", "430", "434", "438", "440", "442", "446",
			"807", "450", "454", "458", "462", "466", "470", "584", "474", "478",
			"480", "175", "484", "583", "498", "492", "496", "499", "500", "504",
			"508", "104", "516", "520", "524", "528", "540", "554", "558", "562",
			"566", "570", "574", "580", "578", "512", "586", "585", "275", "591",
			"598", "600", "604", "608", "612", "616", "620", "630", "634", "642",
			"643", "646", "638", "652", "654", "659", "662", "663", "666", "670",
			"882", "674", "678", "682", "686", "688", "690", "694", "702", "534",
			"703", "705", "090", "706", "710", "239", "728", "724", "144", "729",
			"740", "744", "748", "752", "756", "760", "158", "762", "834", "764",
			"626", "768", "772", "776", "780", "788", "792", "795", "796", "798",
			"800", "804", "784", "826", "840", "581", "858", "860", "548", "862",
			"704", "092", "850", "876", "732", "887", "894", "716", "248"
		};
		if (8u != 0)
		{
			fld_52 = array2;
		}
		fld_44[0] = 20;
		fld_44[1] = 16;
		fld_44[2] = 16;
		fld_44[10] = -1;
		fld_44[11] = 8;
		fld_44[12] = 8;
		fld_44[13] = 8;
		fld_44[15] = 8;
		fld_44[16] = 8;
		fld_44[17] = 8;
		fld_44[20] = 4;
		fld_44[21] = -1;
		fld_44[22] = -1;
		fld_44[23] = -1;
		fld_44[240] = -1;
		fld_44[241] = -1;
		fld_44[242] = -1;
		fld_44[243] = -1;
		fld_44[250] = -1;
		fld_44[251] = -1;
		fld_44[252] = -1;
		fld_44[253] = -1;
		fld_44[254] = -1;
		fld_44[255] = -1;
		fld_44[30] = -1;
		int num;
		if (2u != 0)
		{
			num = 3100;
		}
		while (num < 3700)
		{
			fld_44[num] = 10;
			int num2 = num + 1;
			if (2u != 0)
			{
				num = num2;
			}
		}
		fld_44[37] = -1;
		int num3;
		if (5u != 0)
		{
			num3 = 3900;
		}
		while (num3 < 3940)
		{
			fld_44[num3] = -1;
			int num4 = num3 + 1;
			if (uint.MaxValue != 0)
			{
				num3 = num4;
			}
		}
		fld_44[3940] = 8;
		fld_44[3941] = 8;
		fld_44[400] = -1;
		fld_44[401] = -1;
		fld_44[402] = 20;
		fld_44[403] = -1;
		int i;
		if (6u != 0)
		{
			i = 410;
		}
		for (; i <= 416; i++)
		{
			fld_44[i] = 16;
		}
		fld_44[420] = -1;
		fld_44[421] = -1;
		fld_44[422] = 6;
		fld_44[423] = -1;
		fld_44[424] = 6;
		fld_44[425] = 6;
		fld_44[426] = 6;
		fld_44[427] = -1;
		fld_44[7001] = 17;
		fld_44[7002] = -1;
		fld_44[7003] = 14;
		fld_44[7004] = -1;
		fld_44[7005] = -1;
		fld_44[7006] = 10;
		fld_44[7007] = -1;
		fld_44[7008] = -1;
		fld_44[7009] = -1;
		fld_44[7010] = -1;
		for (int j = 7020; j <= 7023; j++)
		{
			fld_44[j] = -1;
		}
		for (int k = 7030; k < 7040; k++)
		{
			fld_44[k] = -1;
		}
		fld_44[710] = -1;
		fld_44[711] = -1;
		fld_44[712] = -1;
		fld_44[713] = -1;
		fld_44[8001] = 18;
		fld_44[8002] = -1;
		fld_44[8003] = -1;
		fld_44[8004] = -1;
		fld_44[8005] = 10;
		fld_44[8006] = 22;
		fld_44[8007] = -1;
		fld_44[8008] = -1;
		fld_44[8010] = -1;
		fld_44[8011] = -1;
		fld_44[8012] = -1;
		fld_44[8017] = -1;
		fld_44[8018] = 22;
		fld_44[8019] = -1;
		fld_44[8020] = -1;
		fld_44[8100] = 10;
		fld_44[8101] = 14;
		fld_44[8102] = 6;
		fld_44[8110] = -1;
		fld_44[8111] = 8;
		fld_44[8112] = -1;
		fld_44[8200] = -1;
		for (int l = 90; l < 100; l++)
		{
			fld_44[l] = -1;
		}
		fld_42 = new string[106]
		{
			"212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312", "132212", "221213",
			"221312", "231212", "112232", "122132", "122231", "113222", "123122", "123221", "223211", "221132",
			"221231", "213212", "223112", "312131", "311222", "321122", "321221", "312212", "322112", "322211",
			"212123", "212321", "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
			"231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121", "313121", "211331",
			"231131", "213113", "213311", "213131", "311123", "311321", "331121", "312113", "312311", "332111",
			"314111", "221411", "431111", "111224", "111422", "121124", "121421", "141122", "141221", "112214",
			"112412", "122114", "122411", "142112", "142211", "241211", "221114", "413111", "241112", "134111",
			"111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112", "421211", "212141",
			"214121", "412121", "111143", "111341", "131141", "114113", "114311", "411113", "411311", "113141",
			"114131", "311141", "411131", "211412", "211214", "211232"
		};
	}

	public T11()
	{
		string empty = string.Empty;
		if (uint.MaxValue != 0)
		{
			fld_48 = empty;
		}
	}

	public bool mth_71()
	{
		_ = 6;
		if (8 == 0)
		{
		}
		return fld_50;
	}

	public void mth_72(bool p_0)
	{
		bool flag = p_0;
		if (5u != 0)
		{
			fld_50 = flag;
		}
	}

	internal override void mth_1226()
	{
		if (mth_1189() == null || mth_1189().Length == 0)
		{
			throw new BarcodeException(10000);
		}
		string[] array = mth_1189().Split('|');
		string[] array2;
		if (7u != 0)
		{
			array2 = array;
		}
		string p_ = array2[0];
		if (8u != 0)
		{
			base.mth_1190(p_);
		}
		string obj = ((array2.Length > 1) ? array2[1] : string.Empty);
		if (5u != 0)
		{
			fld_48 = obj;
		}
		if (!mth_19(mth_1189()))
		{
			throw new BarcodeException(11000);
		}
		if (fld_48.Length > 0)
		{
			if (!mth_19(fld_48))
			{
				fld_47 = 0;
			}
		}
		else
		{
			fld_47 = 0;
		}
		base.mth_1226();
		mth_74();
	}

	public virtual bool mth_19(string p_0)
	{
		if (mth_71())
		{
			if (5u != 0)
			{
				mth_115(p_0);
			}
			return true;
		}
		return mth_83(p_0);
	}

	protected virtual void mth_74()
	{
		string text2;
		if (mth_1189()[0] == 'Ò' || mth_1189()[0] == 'Ó' || mth_1189()[0] == 'Ô')
		{
			string text = mth_82(mth_75(mth_1189()));
			if (6u != 0)
			{
				text2 = text;
			}
		}
		else
		{
			string text3 = mth_79(mth_75(mth_1189()));
			if (true)
			{
				text2 = text3;
			}
		}
		if (fld_47 > 0)
		{
			char c;
			if (4u != 0)
			{
				c = ' ';
			}
			int num = text2.Length - 1;
			int num2 = default;
			if (0 == 0)
			{
				num2 = num;
			}
			while (num2 >= 0)
			{
				if (text2[num2] == 'g' || text2[num2] == 'h' || text2[num2] == 'i' || text2[num2] == 'c' || text2[num2] == 'd' || text2[num2] == 'e')
				{
					char c2 = text2[num2];
					if (7u != 0)
					{
						c = c2;
					}
					break;
				}
				int num3 = num2 - 1;
				if (0 == 0)
				{
					num2 = num3;
				}
			}
			switch (c)
			{
			case 'e':
			case 'g':
				if (fld_47 == 3)
				{
					string text6 = text2 + "c";
					if (4u != 0)
					{
						text2 = text6;
					}
				}
				else
				{
					string text7 = text2 + "d";
					if (6u != 0)
					{
						text2 = text7;
					}
				}
				break;
			case 'd':
			case 'h':
				if (fld_47 == 3)
				{
					string text4 = text2 + "e";
					if (uint.MaxValue != 0)
					{
						text2 = text4;
					}
				}
				else
				{
					string text5 = text2 + "c";
					if (0 == 0)
					{
						text2 = text5;
					}
				}
				break;
			case 'c':
			case 'i':
				text2 = ((fld_47 != 3) ? (text2 + "e") : (text2 + "d"));
				break;
			}
			fld_46 = text2.Length + 2;
		}
		int num4 = text2[0];
		for (int i = 1; i < text2.Length; i++)
		{
			num4 += i * text2[i];
		}
		num4 %= 103;
		text2 += (char)num4;
		for (int j = 0; j < text2.Length; j++)
		{
			mth_1229(fld_42[(uint)text2[j]], fld_45);
		}
		mth_1229("2331112", "bwbwbwb");
		if (mth_1201())
		{
			if (Regex.IsMatch(mth_1189(), "[Ê-Í]"))
			{
				fld_43 = mth_81(mth_1189().Replace('È'.ToString(), string.Empty));
			}
			else
			{
				fld_43 = mth_80(mth_1189());
			}
			mth_1186(fld_43);
		}
		if (fld_47 <= 0 || fld_46 < 9)
		{
			return;
		}
		T172 t = null;
		if (fld_47 == 1)
		{
			try
			{
				t = new T174();
				((T174)t).fld_1311 = 4;
				t.mth_1190(fld_48);
				t.mth_1194(mth_1193());
				t.mth_1196(mth_1195());
				t.mth_1226();
				if (t.mth_1225().Count > 0)
				{
					foreach (object key in t.mth_1225().Keys)
					{
						mth_1225().Add(key, t.mth_1225()[key]);
					}
				}
			}
			catch
			{
				fld_47 = 2;
			}
		}
		if (fld_47 == 2)
		{
			try
			{
				t = new T198();
				((T198)t).fld_1400 = 4;
				t.mth_1190(fld_48);
				t.mth_1194(mth_1193());
				t.mth_1196(mth_1195());
				t.mth_1226();
				if (t.mth_1225().Count > 0)
				{
					foreach (object key2 in t.mth_1225().Keys)
					{
						mth_1225().Add(key2, t.mth_1225()[key2]);
					}
				}
			}
			catch
			{
				fld_47 = 3;
			}
		}
		if (fld_47 == 3)
		{
			t = new T5();
			((T5)t).fld_14 = fld_46;
			t.mth_1190(fld_48);
			t.mth_1194(mth_1193());
			t.mth_1196(mth_1195());
			t.mth_1226();
			if (t.mth_1225().Count > 0)
			{
				foreach (object key3 in t.mth_1225().Keys)
				{
					mth_1225().Add(key3, t.mth_1225()[key3]);
				}
			}
		}
		if (t.mth_1224().mth_485().Count <= 0)
		{
			return;
		}
		T119 t2 = new T119();
		t2.mth_485().AddRange(mth_1224().mth_485());
		mth_1224().mth_485().Clear();
		T123 t3 = t.mth_1224().mth_486();
		double num5 = 7.0 * mth_1193();
		if (fld_47 < 3)
		{
			int num6 = (fld_46 - 9) / 2;
			num5 = t2.mth_486().mth_512() - (double)num6 * mth_1193() * 11.0 - 3.0 * mth_1193() - t3.mth_512();
		}
		double num7 = t3.mth_514();
		if (fld_47 != 3)
		{
			for (int k = 0; k < t.mth_1224().mth_485().Count; k++)
			{
				T152 value = t.mth_1224().mth_485()[k];
				value.mth_1009(value.mth_1008() + num5);
				t.mth_1224().mth_485()[k] = value;
			}
		}
		mth_1224().mth_485().AddRange(t.mth_1224().mth_485());
		double num8 = ((fld_47 == 3) ? num5 : 0.0);
		for (int l = 0; l < t2.mth_485().Count - 1; l++)
		{
			T152 t4 = t2.mth_485()[l];
			T152 t5 = t2.mth_485()[l + 1];
			mth_1224().mth_485().Add(new T152(num8 + t4.mth_1008() + t4.mth_1012(), num7, t5.mth_1008() - (t4.mth_1008() + t4.mth_1012()), mth_1193(), _0006: true));
		}
		num7 += mth_1193();
		for (int m = 0; m < t2.mth_485().Count; m++)
		{
			T152 value = t2.mth_485()[m];
			if (fld_47 == 3)
			{
				value.mth_1009(value.mth_1008() + num5);
			}
			value.mth_1011(value.mth_1010() + num7);
			t2.mth_485()[m] = value;
		}
		mth_1224().mth_485().AddRange(t2.mth_485());
	}

	internal static string mth_75(string p_0)
	{
		string text3;
		if (p_0.StartsWith("("))
		{
			int num;
			if (3u != 0)
			{
				num = 0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2;
			if (8u != 0)
			{
				stringBuilder2 = stringBuilder;
			}
			string text2 = default;
			while (num >= 0)
			{
				int num2 = p_0.IndexOf(')', num);
				int num3;
				if (5u != 0)
				{
					num3 = num2;
				}
				if (num3 < 0)
				{
					throw new BarcodeException(11000);
				}
				string text = p_0.Substring(num + 1, num3 - (num + 1));
				if (0 == 0)
				{
					text2 = text;
				}
				if (text2.Length < 2)
				{
					throw new BarcodeException(11000);
				}
				int num4 = int.Parse(text2);
				int num5;
				if (2u != 0)
				{
					num5 = num4;
				}
				int num6 = ((fld_44[num5] != null) ? ((int)fld_44[num5]) : 0);
				if (num6 == 0)
				{
					throw new BarcodeException(11000);
				}
				text2 = num5.ToString();
				if (text2.Length == 1)
				{
					text2 = "0" + text2;
				}
				num = p_0.IndexOf('(', num3);
				int num7 = ((num < 0) ? p_0.Length : num);
				stringBuilder2.Append(text2 + p_0.Substring(num3 + 1, num7 - (num3 + 1)));
				if (num6 < 0 || fld_49.Contains("(" + text2 + ")"))
				{
					if (num >= 0)
					{
						stringBuilder2.Append('È');
					}
				}
				else if (num7 - num3 - 1 + text2.Length != num6)
				{
					throw new BarcodeException(11000);
				}
			}
			text3 = stringBuilder2.ToString();
		}
		else
		{
			text3 = p_0;
		}
		return text3.Replace('Ê'.ToString(), string.Empty).Replace('Ë'.ToString(), string.Empty).Replace('Ì'.ToString(), string.Empty)
			.Replace('Í'.ToString(), string.Empty);
	}

	private static string mth_76(string p_0)
	{
		int length = p_0.Length;
		int num;
		if (2u != 0)
		{
			num = length;
		}
		StringBuilder stringBuilder = new StringBuilder(num);
		StringBuilder stringBuilder2;
		if (3u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		for (; i < num; i++)
		{
			char c = p_0[i];
			if (c >= ' ' && c <= '~')
			{
				stringBuilder2.Append(c);
			}
		}
		return stringBuilder2.ToString();
	}

	private bool mth_77(string p_0, int p_1, int p_2)
	{
		int length = p_0.Length;
		int num;
		if (uint.MaxValue != 0)
		{
			num = length;
		}
		int num4 = default;
		while (p_1 < num && p_2 > 0)
		{
			if (p_0[p_1] == 'È')
			{
				int num2 = p_1 + 1;
				if (3u != 0)
				{
					p_1 = num2;
				}
				continue;
			}
			int num3 = Math.Min(2, p_2);
			if (0 == 0)
			{
				num4 = num3;
			}
			if (p_1 + num4 > num)
			{
				return false;
			}
			while (num4-- > 0)
			{
				char c = p_0[p_1++];
				if (c < '0' || c > '9')
				{
					return false;
				}
				p_2--;
			}
		}
		return p_2 == 0;
	}

	private string mth_78(string p_0, int p_1, int p_2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (2u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num = p_1;
		int num2 = default;
		if (0 == 0)
		{
			num2 = num;
		}
		while (p_2 > 0)
		{
			if (p_0[p_1] == 'È')
			{
				stringBuilder2.Append('f');
				int num3 = p_1 + 1;
				if (0 == 0)
				{
					p_1 = num3;
				}
			}
			else
			{
				p_2 -= 2;
				int num4 = p_0[p_1++] - 48;
				int num5 = p_0[p_1++] - 48;
				stringBuilder2.Append((char)(num4 * 10 + num5));
			}
		}
		return (char)(p_1 - num2) + stringBuilder2.ToString();
	}

	private string mth_79(string p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (7u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int length = p_0.Length;
		int num = default;
		if (0 == 0)
		{
			num = length;
		}
		if (num == 0)
		{
			stringBuilder2.Append('h');
			stringBuilder2.Append('f');
			return stringBuilder2.ToString();
		}
		char c = p_0[0];
		int num2 = default;
		if (0 == 0)
		{
			num2 = c;
		}
		char c2;
		if (4u != 0)
		{
			c2 = 'h';
		}
		int num3;
		if (4u != 0)
		{
			num3 = 0;
		}
		if (mth_77(p_0, num3, 2))
		{
			if (3u != 0)
			{
				c2 = 'i';
			}
			stringBuilder2.Append(c2);
			stringBuilder2.Append('f');
			string text = mth_78(p_0, num3, 2);
			string text2;
			if (8u != 0)
			{
				text2 = text;
			}
			int num4 = num3 + text2[0];
			if (8u != 0)
			{
				num3 = num4;
			}
			T0.mth_0(stringBuilder2, text2, 1);
		}
		else if (num2 < 32)
		{
			if (5u != 0)
			{
				c2 = 'g';
			}
			stringBuilder2.Append(c2);
			stringBuilder2.Append('f');
			stringBuilder2.Append((char)(num2 + 64));
			int num5 = num3 + 1;
			if (8u != 0)
			{
				num3 = num5;
			}
		}
		else
		{
			stringBuilder2.Append(c2);
			stringBuilder2.Append('f');
			if (num2 == 200)
			{
				stringBuilder2.Append('f');
			}
			else
			{
				stringBuilder2.Append((char)(num2 - 32));
			}
			num3++;
		}
		while (num3 < num)
		{
			switch (c2)
			{
			case 'g':
				if (mth_77(p_0, num3, 4))
				{
					c2 = 'i';
					stringBuilder2.Append('c');
					string text5 = mth_78(p_0, num3, 4);
					num3 += text5[0];
					T0.mth_0(stringBuilder2, text5, 1);
					break;
				}
				num2 = p_0[num3++];
				if (num2 == 200)
				{
					stringBuilder2.Append('f');
				}
				else if (num2 > 95)
				{
					c2 = 'h';
					stringBuilder2.Append('d');
					stringBuilder2.Append((char)(num2 - 32));
				}
				else if (num2 < 32)
				{
					stringBuilder2.Append((char)(num2 + 64));
				}
				else
				{
					stringBuilder2.Append((char)(num2 - 32));
				}
				break;
			case 'h':
				if (mth_77(p_0, num3, 4))
				{
					c2 = 'i';
					stringBuilder2.Append('c');
					string text4 = mth_78(p_0, num3, 4);
					num3 += text4[0];
					T0.mth_0(stringBuilder2, text4, 1);
					break;
				}
				num2 = p_0[num3++];
				if (num2 == 200)
				{
					stringBuilder2.Append('f');
				}
				else if (num2 < 32)
				{
					c2 = 'g';
					stringBuilder2.Append('e');
					stringBuilder2.Append((char)(num2 + 64));
				}
				else
				{
					stringBuilder2.Append((char)(num2 - 32));
				}
				break;
			case 'i':
				if (mth_77(p_0, num3, 2))
				{
					string text3 = mth_78(p_0, num3, 2);
					num3 += text3[0];
					T0.mth_0(stringBuilder2, text3, 1);
					break;
				}
				num2 = p_0[num3++];
				if (num2 == 200)
				{
					stringBuilder2.Append('f');
				}
				else if (num2 < 32)
				{
					c2 = 'g';
					stringBuilder2.Append('e');
					stringBuilder2.Append((char)(num2 + 64));
				}
				else
				{
					c2 = 'h';
					stringBuilder2.Append('d');
					stringBuilder2.Append((char)(num2 - 32));
				}
				break;
			}
		}
		return stringBuilder2.ToString();
	}

	internal static string mth_80(string p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (3u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		char c;
		if (3u != 0)
		{
			c = 'È';
		}
		string text = c.ToString();
		string value;
		if (8u != 0)
		{
			value = text;
		}
		try
		{
			while (true)
			{
				if (p_0.StartsWith(value))
				{
					p_0 = p_0.Substring(1);
					continue;
				}
				int num = 0;
				int num2 = 0;
				for (int i = 2; i < 5 && p_0.Length >= i; i++)
				{
					object obj = fld_44[int.Parse(p_0.Substring(0, i))];
					if (obj != null && (num = (int)obj) != 0)
					{
						num2 = i;
						break;
					}
				}
				if (num2 == 0)
				{
					break;
				}
				stringBuilder2.Append('(').Append(p_0, 0, num2).Append(')');
				p_0 = p_0.Substring(num2);
				if (num > 0)
				{
					num -= num2;
					if (p_0.Length <= num)
					{
						break;
					}
					stringBuilder2.Append(mth_76(p_0.Substring(0, num)));
					p_0 = p_0.Substring(num);
				}
				else
				{
					int num3 = p_0.IndexOf('È');
					if (num3 < 0)
					{
						break;
					}
					stringBuilder2.Append(p_0, 0, num3);
					p_0 = p_0.Substring(num3 + 1);
				}
			}
		}
		catch
		{
		}
		stringBuilder2.Append(mth_76(p_0));
		return stringBuilder2.ToString();
	}

	internal static string mth_81(string p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (5u != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		int num;
		if (uint.MaxValue != 0)
		{
			num = 0;
		}
		while (num < p_0.Length)
		{
			char c = p_0[num];
			char c2;
			if (8u != 0)
			{
				c2 = c;
			}
			if (c2 == 'Ê' || c2 == 'Ë' || c2 == 'Ì' || c2 == 'Í')
			{
				stringBuilder2.Append('(');
				stringBuilder2.Append(p_0, num + 1, c2 - 200);
				stringBuilder2.Append(')');
				num += 1 + c2 - 200;
			}
			else
			{
				stringBuilder2.Append(c2);
				num++;
			}
		}
		return stringBuilder2.ToString();
	}

	private string mth_82(string p_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (uint.MaxValue != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		string text = p_0.Replace('Ò', 'g').Replace('Ó', 'h').Replace('Ô', 'i');
		string text2 = default;
		if (0 == 0)
		{
			text2 = text;
		}
		char c = text2[0];
		char c2 = default;
		if (0 == 0)
		{
			c2 = c;
		}
		stringBuilder2.Append(c2);
		int length = text2.Length;
		int num;
		if (true)
		{
			num = length;
		}
		int num2;
		if (2u != 0)
		{
			num2 = 1;
		}
		while (num2 < num)
		{
			char c3 = text2[num2];
			int num3;
			if (3u != 0)
			{
				num3 = c3;
			}
			switch (c2)
			{
			case 'g':
				if (text2[num2] == 'i')
				{
					if (5u != 0)
					{
						c2 = 'i';
					}
					stringBuilder2.Append('c');
				}
				else if (text2[num2] == 'h')
				{
					c2 = 'h';
					stringBuilder2.Append('d');
				}
				else if (num3 == 200)
				{
					stringBuilder2.Append('f');
				}
				else if (num3 < 32)
				{
					stringBuilder2.Append((char)(num3 + 64));
				}
				else
				{
					stringBuilder2.Append((char)(num3 - 32));
				}
				num2++;
				break;
			case 'h':
				if (text2[num2] == 'i')
				{
					c2 = 'i';
					stringBuilder2.Append('c');
				}
				else if (text2[num2] == 'g')
				{
					c2 = 'g';
					stringBuilder2.Append('e');
				}
				else if (num3 == 200)
				{
					stringBuilder2.Append('f');
				}
				else
				{
					stringBuilder2.Append((char)(num3 - 32));
				}
				num2++;
				break;
			case 'i':
				if (text2[num2] == 'h')
				{
					c2 = 'h';
					stringBuilder2.Append('d');
					num2++;
					break;
				}
				if (text2[num2] == 'g')
				{
					c2 = 'g';
					stringBuilder2.Append('e');
					break;
				}
				if (mth_77(text2, num2, 2))
				{
					string text3 = mth_78(text2, num2, 2);
					num2 += text3[0];
					T0.mth_0(stringBuilder2, text3, 1);
					break;
				}
				num3 = text2[num2++];
				if (num3 == 200)
				{
					stringBuilder2.Append('f');
				}
				else if (num3 < 32)
				{
					c2 = 'g';
					stringBuilder2.Append('e');
					stringBuilder2.Append((char)(num3 + 64));
				}
				else
				{
					c2 = 'h';
					stringBuilder2.Append('d');
					stringBuilder2.Append((char)(num3 - 32));
				}
				break;
			}
		}
		return stringBuilder2.ToString();
	}

	internal static bool mth_83(string p_0)
	{
		bool num = p_0 != null && p_0.Length > 0;
		bool result;
		if (5u != 0)
		{
			result = num;
		}
		string text;
		if (4u != 0)
		{
			text = p_0;
		}
		int i = default;
		if (0 == 0)
		{
			i = 0;
		}
		for (; i < text.Length; i++)
		{
			char c = text[i];
			if (!mth_84(c) && c != 'Ê' && c != 'Ë' && c != 'Ì' && c != 'Í' && c != 'Ò' && c != 'Ó' && c != 'Ô')
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private static bool mth_84(char p_0)
	{
		char c = p_0;
		_ = 4;
		if (6 == 0)
		{
		}
		if (c >= '0')
		{
			char c2 = p_0;
			_ = 1;
			if (3 == 0)
			{
			}
			if (c2 <= '9')
			{
				goto IL_00ce;
			}
		}
		char c3 = p_0;
		_ = 3;
		if (4 == 0)
		{
		}
		if ((c3 < 'A' || p_0 > 'Z') && (p_0 < 'a' || p_0 > 'z') && p_0 != 'È' && p_0 != '#' && p_0 != '!' && p_0 != '"' && p_0 != '%' && p_0 != '&' && p_0 != '\'' && p_0 != '(' && p_0 != ')' && p_0 != '*' && p_0 != '+' && p_0 != ',' && p_0 != '-' && p_0 != '.' && p_0 != '/' && p_0 != ':' && p_0 != ';' && p_0 != '<' && p_0 != '=' && p_0 != '>' && p_0 != '?' && p_0 != '_')
		{
			return p_0 == ' ';
		}
		goto IL_00ce;
		IL_00ce:
		return true;
	}

	public override bool mth_1251()
	{
		_ = -1;
		if (7 == 0)
		{
		}
		return fld_47 > 0;
	}

	internal static void mth_86(string p_0)
	{
		if (!T172.mth_1250(p_0, "^\\d{18}$"))
		{
			throw new BarcodeException(30000, "Invalid '(00) Serial Shipping Container Code (SSCC)': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 17));
		int num2;
		if (5u != 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(p_0.Length - 1, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the '(00) Serial Shipping Container Code': " + p_0);
		}
	}

	internal static void mth_87(string p_0)
	{
		if (!T172.mth_1250(p_0, "^\\d{14}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Global Trade Item Number (GTIN)': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 13));
		int num2;
		if (4u != 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(p_0.Length - 1, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the 'Global Trade Item Number (GTIN)': " + p_0);
		}
	}

	internal static void mth_88(int p_0, string p_1, string p_2)
	{
		if (p_1.Length > p_0)
		{
			throw new BarcodeException(30000, "Invalid '" + p_2 + "' length: " + p_1);
		}
		int num;
		if (2u != 0)
		{
			num = 0;
		}
		while (num < p_1.Length)
		{
			if (!"!\"%&'()*+,-./0123456789:;<=>?ABCDEFGHIJKLMNOPQRSTUVWXYZ_abcdefghijklmnopqrstuvwxyz".Contains(p_1.Substring(num, 1)))
			{
				throw new BarcodeException(30000, "Invalid character in the '" + p_2 + "': " + p_1.Substring(num, 1));
			}
			int num2 = num + 1;
			if (8u != 0)
			{
				num = num2;
			}
		}
	}

	internal static void mth_89(int p_0, int p_1, string p_2, string p_3)
	{
		if (p_2.Length < p_0 || p_2.Length > p_1)
		{
			throw new BarcodeException(30000, "Invalid '" + p_3 + "' length: " + p_2);
		}
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		while (num < p_2.Length)
		{
			if (!"!\"%&'()*+,-./0123456789:;<=>?ABCDEFGHIJKLMNOPQRSTUVWXYZ_abcdefghijklmnopqrstuvwxyz".Contains(p_2.Substring(num, 1)))
			{
				throw new BarcodeException(30000, "Invalid character in the '" + p_3 + "': " + p_2.Substring(num, 1));
			}
			int num2 = num + 1;
			if (7u != 0)
			{
				num = num2;
			}
		}
	}

	internal static void mth_90(int p_0, string p_1, string p_2)
	{
		_ = 4;
		if (false)
		{
		}
		if (!T172.mth_1250(p_1, "^\\d{" + p_0 + "}$"))
		{
			_ = 3;
			if (6 == 0)
			{
			}
			_ = 5;
			if (2 == 0)
			{
			}
			throw new BarcodeException(30000, "Invalid '" + p_2 + "': " + p_1);
		}
	}

	internal static void mth_91(int p_0, int p_1, string p_2, string p_3)
	{
		_ = 4;
		if (1 == 0)
		{
		}
		if (!T172.mth_1250(p_2, "^\\d{" + p_0 + "," + p_1 + "}$"))
		{
			_ = 7;
			if (3 == 0)
			{
			}
			_ = 8;
			if (2 == 0)
			{
			}
			throw new BarcodeException(30000, "Invalid '" + p_3 + "': " + p_2);
		}
	}

	internal static void mth_92(string p_0, bool p_1)
	{
		if (p_0.Length != 6)
		{
			throw new BarcodeException(30000, "Invalid 'Date' length: " + p_0);
		}
		if (!T172.mth_1250(p_0.Substring(0, 2), "^\\d{2}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Year number' in date: " + p_0);
		}
		string text = p_0.Substring(2, 2);
		string text2;
		if (8u != 0)
		{
			text2 = text;
		}
		if (!T172.mth_1250(text2, "^(1[0-2]|0[1-9])$"))
		{
			throw new BarcodeException(30000, "Invalid 'Month number' in date: " + p_0);
		}
		string text3;
		if (2u != 0)
		{
			text3 = "^(0[1-9]|1[0-9]|2[0-9]|3[0-1]";
		}
		if (p_1)
		{
			string text4 = text3 + "|00";
			if (true)
			{
				text3 = text4;
			}
		}
		text3 += ")$";
		if (!T172.mth_1250(p_0.Substring(4, 2), text3))
		{
			throw new BarcodeException(30000, "Invalid 'Day number' in date: " + p_0);
		}
		if (p_0.Substring(4, 2) == "31")
		{
			switch (text2)
			{
			case "02":
			case "04":
			case "06":
			case "09":
			case "11":
				throw new BarcodeException(30000, "Invalid 'Day number' in date: " + p_0);
			}
		}
	}

	internal static void mth_93(string p_0)
	{
		if (p_0.Length < 13)
		{
			throw new BarcodeException(30000, "Invalid 'Global Document Type Identifier (GDTI)' length: " + p_0);
		}
		if (!T172.mth_1250(p_0.Substring(0, 13), "^\\d{13}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Global Document Type Identifier (GDTI)': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 12));
		int num2;
		if (4u != 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(p_0.Length - 1, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the 'Global Document Type Identifier (GDTI)': " + p_0);
		}
		if (p_0.Length > 13)
		{
			string p_1 = p_0.Substring(13);
			if (2u != 0)
			{
				mth_88(17, p_1, "Serial Component in the Global Document Type Identifier (GDTI)");
			}
		}
	}

	internal static void mth_94(string p_0)
	{
		if (p_0.Length < 13)
		{
			throw new BarcodeException(30000, "Invalid 'Global Coupon Number (GCN)' length: " + p_0);
		}
		if (!T172.mth_1250(p_0.Substring(0, 13), "^\\d{13}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Global Coupon Number (GCN)': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 12));
		int num2;
		if (2u != 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(12, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the 'Global Coupon Number (GCN)': " + p_0);
		}
		if (p_0.Length > 13)
		{
			string p_1 = p_0.Substring(13);
			if (6u != 0)
			{
				mth_91(1, 12, p_1, "Serial Component in the Global Coupon Number (GCN)");
			}
		}
	}

	internal static void mth_95(string p_0)
	{
		if (p_0.Length < 4)
		{
			throw new BarcodeException(30000, "Invalid 'Amount payable and ISO currency code' length: " + p_0);
		}
		if (!T172.mth_1250(p_0, "^\\d{4,18}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Amount payable and ISO currency code': " + p_0);
		}
		string text = p_0.Substring(0, 3);
		string text2 = default;
		if (0 == 0)
		{
			text2 = text;
		}
		int num;
		if (4u != 0)
		{
			num = 0;
		}
		while (num < fld_51.Length)
		{
			if (fld_51[num] == text2)
			{
				return;
			}
			int num2 = num + 1;
			if (8u != 0)
			{
				num = num2;
			}
		}
		throw new BarcodeException(30000, "Invalid 'ISO currency code': " + text2 + " in element data: " + p_0);
	}

	internal static void mth_96(string p_0)
	{
		if (p_0.Length < 4)
		{
			throw new BarcodeException(30000, "Invalid 'Amount payable for a variable measure trade item and ISO currency code' length: " + p_0);
		}
		if (!T172.mth_1250(p_0, "^\\d{4,18}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Amount payable for a variable measure trade item and ISO currency code': " + p_0);
		}
		string text = p_0.Substring(0, 3);
		string text2;
		if (2u != 0)
		{
			text2 = text;
		}
		int num;
		if (7u != 0)
		{
			num = 0;
		}
		while (num < fld_51.Length)
		{
			if (fld_51[num] == text2)
			{
				return;
			}
			int num2 = num + 1;
			if (4u != 0)
			{
				num = num2;
			}
		}
		throw new BarcodeException(30000, "Invalid 'ISO currency code': " + text2 + " in element data: " + p_0);
	}

	internal static void mth_97(string p_0)
	{
		if (p_0.Length != 17)
		{
			throw new BarcodeException(30000, "Invalid 'Global Shipment Identification Number (GSIN)' length: " + p_0);
		}
		if (!T172.mth_1250(p_0, "^\\d{17}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Global Shipment Identification Number (GSIN)': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 16));
		int num2;
		if (8u != 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(p_0.Length - 1, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the 'Global Shipment Identification Number (GSIN)': " + p_0);
		}
	}

	internal static void mth_98(string p_0)
	{
		if (p_0.Length < 7)
		{
			throw new BarcodeException(30000, "Invalid 'Global Identification Number for Consignment (GINC)' length: " + p_0);
		}
		Match match = new Regex("\\d{7,10}").Match(p_0);
		Match match2;
		if (2u != 0)
		{
			match2 = match;
		}
		if (match2.Success)
		{
			string text = p_0.Substring(match2.Value.Length);
			string text2 = default;
			if (0 == 0)
			{
				text2 = text;
			}
			string p_1 = text2;
			if (4u != 0)
			{
				mth_89(1, 30, p_1, "Invalid Consignment Reference for 'Global Identification Number for Consignment (GINC)'");
			}
			return;
		}
		throw new BarcodeException(30000, "Invalid GS1 Company Prefix for 'Global Identification Number for Consignment (GINC)': " + p_0);
	}

	internal static void mth_99(string p_0, string p_1)
	{
		if (p_0.Length != 13)
		{
			throw new BarcodeException(30000, "Invalid '" + p_1 + "' length: " + p_0);
		}
		if (!T172.mth_1250(p_0, "^\\d{13}$"))
		{
			throw new BarcodeException(30000, "Invalid '" + p_1 + "': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 12));
		int num2;
		if (7u != 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(p_0.Length - 1, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the '" + p_1 + "': " + p_0);
		}
	}

	internal static void mth_100(string p_0)
	{
		if (p_0.Length < 4)
		{
			throw new BarcodeException(30000, "Invalid 'Ship to - Deliver to postal code with three-digit ISO country code' length: " + p_0);
		}
		bool flag;
		if (true)
		{
			flag = false;
		}
		string text = p_0.Substring(0, 3);
		string text2 = default;
		if (0 == 0)
		{
			text2 = text;
		}
		int i;
		if (8u != 0)
		{
			i = 0;
		}
		for (; i < fld_52.Length; i++)
		{
			if (fld_52[i] == text2)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new BarcodeException(30000, "Invalid 'ISO country code': " + text2 + " in element data: " + p_0);
		}
		mth_89(1, 9, p_0.Substring(3), "Ship to - Deliver to postal code with three-digit ISO country code");
	}

	internal static void mth_101(string p_0)
	{
		if (p_0.Length != 3)
		{
			throw new BarcodeException(30000, "Invalid 'ISO Country code' length: " + p_0);
		}
		bool flag;
		if (4u != 0)
		{
			flag = false;
		}
		string text;
		if (true)
		{
			text = p_0;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		for (; i < fld_52.Length; i++)
		{
			if (fld_52[i] == text)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new BarcodeException(30000, "Invalid 'ISO country code': " + text + " in element data: " + p_0);
		}
	}

	internal static void mth_102(string p_0)
	{
		if (p_0.Length < 4)
		{
			throw new BarcodeException(30000, "Invalid 'Country of initial processing' length: " + p_0);
		}
		bool flag;
		if (8u != 0)
		{
			flag = false;
		}
		string text = p_0.Substring(0, 3);
		string text2;
		if (true)
		{
			text2 = text;
		}
		int i;
		if (7u != 0)
		{
			i = 0;
		}
		for (; i < fld_52.Length; i++)
		{
			if (fld_52[i] == text2)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new BarcodeException(30000, "Invalid 'ISO country code': " + text2 + " in element data: " + p_0);
		}
		mth_91(3, 15, p_0, "Country of initial processing");
	}

	internal static void mth_103(string p_0)
	{
		_ = -1;
		if (6 == 0)
		{
		}
		if (p_0.Length != 4)
		{
			_ = 8;
			if (6 == 0)
			{
			}
			if (p_0.Length != 6)
			{
				_ = 2;
				if (8 == 0)
				{
				}
				throw new BarcodeException(30000, "Invalid 'Time' length: " + p_0);
			}
		}
		if (!T172.mth_1250(p_0.Substring(0, 2), "^(0[0-9]|1[0-9]|2[0-3])$"))
		{
			throw new BarcodeException(30000, "Invalid 'Hour' in date: " + p_0);
		}
		if (!T172.mth_1250(p_0.Substring(2, 2), "^(0[0-9]|1[0-9]|2[0-9]|3[0-9]|4[0-9]|5[0-9])$"))
		{
			throw new BarcodeException(30000, "Invalid 'Minute' in date: " + p_0);
		}
		if (p_0.Length == 6 && !T172.mth_1250(p_0.Substring(4, 2), "^(0[0-9]|1[0-9]|2[0-9]|3[0-9]|4[0-9]|5[0-9])$"))
		{
			throw new BarcodeException(30000, "Invalid 'Second' in date: " + p_0);
		}
	}

	internal static void mth_104(string p_0)
	{
		if (p_0.Length != 10)
		{
			throw new BarcodeException(30000, "Invalid 'Date & Time' length: " + p_0);
		}
		string p_1 = p_0.Substring(0, 6);
		if (5u != 0)
		{
			mth_92(p_1, p_1: false);
		}
		string p_2 = p_0.Substring(6, 4);
		if (6u != 0)
		{
			mth_103(p_2);
		}
	}

	internal static void mth_105(string p_0)
	{
		if (p_0.Length != 12)
		{
			throw new BarcodeException(30000, "Invalid 'Date' length: " + p_0);
		}
		string p_1 = p_0.Substring(0, 6);
		if (3u != 0)
		{
			mth_92(p_1, p_1: false);
		}
		string p_2 = p_0.Substring(6, 6);
		if (0 == 0)
		{
			mth_92(p_2, p_1: false);
		}
	}

	internal static void mth_106(string p_0)
	{
		_ = -1;
		if (-1 == 0)
		{
		}
		if (!T172.mth_1250(p_0, "^(0[1-4])$"))
		{
			_ = 4;
			if (7 == 0)
			{
			}
			throw new BarcodeException(30000, "Invalid 'Production method' length: " + p_0);
		}
	}

	internal static void mth_107(string p_0)
	{
		if (p_0.Length < 4)
		{
			throw new BarcodeException(30000, "Invalid 'Number of processor with three-digit ISO country code' length: " + p_0);
		}
		bool flag;
		if (uint.MaxValue != 0)
		{
			flag = false;
		}
		string text = p_0.Substring(0, 3);
		string text2;
		if (6u != 0)
		{
			text2 = text;
		}
		int i;
		if (6u != 0)
		{
			i = 0;
		}
		for (; i < fld_52.Length; i++)
		{
			if (fld_52[i] == text2)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new BarcodeException(30000, "Invalid 'ISO country code': " + text2 + " in element data: " + p_0);
		}
		mth_89(1, 27, p_0.Substring(3), "Number of processor with three-digit ISO country code");
	}

	internal static void mth_108(string p_0)
	{
		if (p_0.Length < 14)
		{
			throw new BarcodeException(30000, "Invalid 'Global Returnable Asset Identifier (GRAI)' length: " + p_0);
		}
		if (!T172.mth_1250(p_0.Substring(0, 14), "^0\\d{13}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Global Returnable Asset Identifier (GRAI)': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 13));
		int num2;
		if (5u != 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(13, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the 'Global Returnable Asset Identifier (GRAI)': " + p_0);
		}
		if (p_0.Length > 14)
		{
			string p_1 = p_0.Substring(14);
			if (2u != 0)
			{
				mth_89(1, 16, p_1, "Serial Component in the Global Returnable Asset Identifier (GRAI)");
			}
		}
	}

	internal static void mth_109(string p_0)
	{
		if (p_0.Length < 7)
		{
			throw new BarcodeException(30000, "Invalid 'Global Individual Asset Identifier (GIAI)' length: " + p_0);
		}
		Match match = new Regex("\\d{7,10}").Match(p_0);
		Match match2;
		if (7u != 0)
		{
			match2 = match;
		}
		if (match2.Success)
		{
			string text = p_0.Substring(match2.Value.Length);
			string p_1;
			if (uint.MaxValue != 0)
			{
				p_1 = text;
			}
			if (6u != 0)
			{
				mth_89(1, 30, p_1, "Invalid Consignment Reference for 'Global Individual Asset Identifier (GIAI)'");
			}
			return;
		}
		throw new BarcodeException(30000, "Invalid GS1 Company Prefix for 'Global Individual Asset Identifier (GIAI)': " + p_0);
	}

	internal static void mth_110(string p_0)
	{
		if (p_0.Length != 18)
		{
			throw new BarcodeException(30000, "Invalid 'Identification of the components of a trade item' length: " + p_0);
		}
		if (!T172.mth_1250(p_0, "^\\d{18}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Identification of the components of a trade item': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 13));
		int num2;
		if (uint.MaxValue != 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(13, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the 'GTIN of the Identification of the components of a trade item': " + p_0);
		}
	}

	internal static void mth_111(string p_0)
	{
		if (p_0.Length != 12)
		{
			throw new BarcodeException(30000, "Invalid 'Date & Time' length: " + p_0);
		}
		string p_1 = p_0.Substring(0, 6);
		if (true)
		{
			mth_92(p_1, p_1: false);
		}
		string p_2 = p_0.Substring(6, 6);
		if (7u != 0)
		{
			mth_103(p_2);
		}
	}

	internal static void mth_112(string p_0)
	{
		if (p_0.Length < 7)
		{
			throw new BarcodeException(30000, "Invalid 'Component / Part Identifier (CPID)' length: " + p_0);
		}
		Match match = new Regex("\\d{7,10}").Match(p_0);
		Match match2;
		if (2u != 0)
		{
			match2 = match;
		}
		if (match2.Success)
		{
			string text = p_0.Substring(match2.Value.Length);
			string p_1;
			if (2u != 0)
			{
				p_1 = text;
			}
			if (5u != 0)
			{
				mth_89(1, 30, p_1, "Invalid C/P reference number for 'Component / Part Identifier (CPID)'");
			}
			return;
		}
		throw new BarcodeException(30000, "Invalid GS1 Company Prefix for 'Component / Part Identifier (CPID)': " + p_0);
	}

	internal static void mth_113(string p_0)
	{
		if (p_0.Length != 18)
		{
			throw new BarcodeException(30000, "Invalid 'Global Service Relation Number (GSRN)' length: " + p_0);
		}
		if (!T172.mth_1250(p_0, "^\\d{18}$"))
		{
			throw new BarcodeException(30000, "Invalid 'Global Service Relation Number (GSRN)': " + p_0);
		}
		int num = T172.mth_1242(p_0.Substring(0, 17));
		int num2 = default;
		if (0 == 0)
		{
			num2 = num;
		}
		if (num2.ToString() != p_0.Substring(17, 1))
		{
			throw new BarcodeException(30000, "Invalid Checkdigit in the 'Global Service Relation Number (GSRN)': " + p_0);
		}
	}

	internal static void mth_114(string p_0)
	{
		if (p_0.Length < 5 || p_0.Length > 30)
		{
			throw new BarcodeException(30000, "Invalid 'Global Individual Asset Identifier of an assembly' length: " + p_0);
		}
		int length = p_0.Length;
		if (2u != 0)
		{
			mth_89(1, length, p_0, "Global Individual Asset Identifier of an assembly");
		}
		string p_1 = p_0.Substring(0, 4);
		if (8u != 0)
		{
			mth_90(4, p_1, "GS Company Prefix in Global Individual Asset Identifier of an assembly");
		}
	}

	internal static void mth_115(string p_0)
	{
		char c;
		if (true)
		{
			c = 'Ê';
		}
		string text = p_0.Replace(c.ToString(), string.Empty);
		if (7u != 0)
		{
			c = 'Ë';
		}
		string text2 = text.Replace(c.ToString(), string.Empty);
		if (true)
		{
			c = 'Ì';
		}
		string text3 = text2.Replace(c.ToString(), string.Empty);
		if (6u != 0)
		{
			c = 'Í';
		}
		string text4 = text3.Replace(c.ToString(), string.Empty);
		if (8u != 0)
		{
			c = 'Ò';
		}
		string text5 = text4.Replace(c.ToString(), string.Empty);
		if (uint.MaxValue != 0)
		{
			c = 'Ó';
		}
		string text6 = text5.Replace(c.ToString(), string.Empty);
		if (7u != 0)
		{
			c = 'Ô';
		}
		string text7 = text6.Replace(c.ToString(), string.Empty);
		if (7u != 0)
		{
			c = 'È';
		}
		string text8 = mth_80(text7.Replace(c.ToString(), string.Empty));
		int startIndex;
		if (4u != 0)
		{
			startIndex = 0;
		}
		if (text8[0] == '(')
		{
			if (0 == 0)
			{
				startIndex = 1;
			}
		}
		string[] array = text8.Substring(startIndex).Split('(');
		int num = 0;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num2 = 0;
		for (startIndex = 0; startIndex < array.Length; startIndex++)
		{
			num = array[startIndex].IndexOf(')');
			empty = array[startIndex].Substring(0, num);
			empty2 = array[startIndex].Substring(num + 1);
			num2 = int.Parse(empty);
			switch (empty)
			{
			case "00":
				mth_86(empty2);
				continue;
			case "01":
			case "02":
				mth_87(empty2);
				continue;
			case "10":
				mth_88(20, empty2, "(" + empty + ") Batch or lot number");
				continue;
			case "11":
			case "12":
			case "13":
			case "15":
			case "16":
			case "17":
				mth_92(empty2, p_1: true);
				continue;
			case "20":
				mth_90(2, empty2, "(" + empty + ") Product variant");
				continue;
			case "21":
				mth_88(20, empty2, "(" + empty + ") Serial Number");
				continue;
			case "240":
				mth_88(30, empty2, "(" + empty + ") Additional product identification assigned by the manufacturer");
				continue;
			case "241":
				mth_88(30, empty2, "(" + empty + ") Customer part number");
				continue;
			case "242":
				mth_91(1, 6, empty2, "(" + empty + ") Made-to-Order variation number");
				continue;
			case "243":
				mth_88(20, empty2, "(" + empty + ") Packaging component number");
				continue;
			case "250":
				mth_88(30, empty2, "(" + empty + ") Secondary serial number");
				continue;
			case "251":
				mth_88(30, empty2, "(" + empty + ") Reference to source entity");
				continue;
			case "253":
				mth_93(empty2);
				continue;
			case "254":
				mth_88(20, empty2, "(" + empty + ") GLN extension component");
				continue;
			case "255":
				mth_94(empty2);
				continue;
			case "30":
				mth_91(1, 8, empty2, "(" + empty + ") Variable count");
				continue;
			}
			if ((num2 >= 3100 && num2 <= 3169) || (num2 >= 3200 && num2 <= 3299) || (num2 >= 3500 && num2 <= 3579) || (num2 >= 3600 && num2 <= 3669))
			{
				mth_90(6, empty2, "(" + empty + ") Trade measure");
				continue;
			}
			if ((num2 >= 3300 && num2 <= 3369) || (num2 >= 3400 && num2 <= 3499) || (num2 >= 3530 && num2 <= 3559) || (num2 >= 3620 && num2 <= 3699))
			{
				mth_90(6, empty2, "(" + empty + ") Logistic measure");
				continue;
			}
			if (num2 >= 3370 && num2 <= 3379)
			{
				mth_90(6, empty2, "(" + empty + ") Kilograms per square metre");
				continue;
			}
			if (empty == "37")
			{
				mth_91(1, 8, empty2, "(" + empty + ") Count of trade items contained in a logistic unit");
				continue;
			}
			if (num2 >= 3900 && num2 <= 3909)
			{
				mth_91(1, 15, empty2, "(" + empty + ") Amount payable or coupon value");
				continue;
			}
			if (num2 >= 3910 && num2 <= 3919)
			{
				mth_95(empty2);
				continue;
			}
			if (num2 >= 3920 && num2 <= 3929)
			{
				mth_91(1, 15, empty2, "(" + empty + ") Amount payable for a variable measure trade item");
				continue;
			}
			if (num2 >= 3930 && num2 <= 3939)
			{
				mth_96(empty2);
				continue;
			}
			if (num2 >= 3940 && num2 <= 3949)
			{
				mth_90(4, empty2, "Percentage discount of a coupon");
				continue;
			}
			switch (empty)
			{
			case "400":
				mth_89(1, 30, empty2, "(" + empty + ") Customer’s purchase order number");
				continue;
			case "401":
				mth_98(empty2);
				continue;
			case "402":
				mth_97(empty2);
				continue;
			case "403":
				mth_89(1, 30, empty2, "(" + empty + ") Routing code");
				continue;
			case "410":
				mth_99(empty2, "Ship to - Deliver to Global Location Number");
				continue;
			case "411":
				mth_99(empty2, "Bill to - Invoice to Global Location Number");
				continue;
			case "412":
				mth_99(empty2, "Purchased from Global Location Number");
				continue;
			case "413":
				mth_99(empty2, "Ship for - Deliver for - Forward to Global Location Number");
				continue;
			case "414":
				mth_99(empty2, "Identification of a physical location - Global Location Number");
				continue;
			case "415":
				mth_99(empty2, "Global Location Number of the invoicing party");
				continue;
			case "416":
				mth_99(empty2, "GLN of the production or service location");
				continue;
			case "420":
				mth_89(1, 20, empty2, "(" + empty + ") Ship to - Deliver to postal code within a single postal authority");
				continue;
			case "421":
				mth_100(empty2);
				continue;
			case "422":
			case "424":
			case "425":
			case "426":
				mth_101(empty2);
				continue;
			case "423":
				mth_102(empty2);
				continue;
			case "427":
				mth_89(1, 3, empty2, "(" + empty + ") Country subdivision of origin code for a trade item");
				continue;
			case "7001":
				mth_90(13, empty2, "(" + empty + ") NATO Stock Number (NSN)");
				continue;
			case "7002":
				mth_89(1, 30, empty2, "(" + empty + ") UN/ECE meat carcasses and cuts classification");
				continue;
			case "7003":
				mth_104(empty2);
				continue;
			case "7004":
				mth_91(1, 4, empty2, "(" + empty + ") Active potency");
				continue;
			case "7005":
				mth_89(1, 12, empty2, "(" + empty + ") Catch area");
				continue;
			case "7006":
				mth_92(empty2, p_1: false);
				continue;
			case "7007":
				mth_105(empty2);
				continue;
			case "7008":
				mth_89(1, 3, empty2, "(" + empty + ") Species for fishery purposes");
				continue;
			case "7009":
				mth_89(1, 10, empty2, "(" + empty + ") Fishing gear type");
				continue;
			case "7010":
				mth_106(empty2);
				continue;
			}
			if (num2 >= 7020 && num2 <= 7022)
			{
				string text9 = "Refurbishment lot ID";
				if (num2 == 7021)
				{
					text9 = "Functional status";
				}
				if (num2 == 7022)
				{
					text9 = "Revision status";
				}
				mth_89(1, 20, empty2, "(" + empty + ") " + text9);
				continue;
			}
			switch (num2)
			{
			case 7023:
				mth_114(empty2);
				continue;
			case 7030:
			case 7031:
			case 7032:
			case 7033:
			case 7034:
			case 7035:
			case 7036:
			case 7037:
			case 7038:
			case 7039:
				mth_107(empty2);
				continue;
			}
			if (num2 >= 710 && num2 <= 713)
			{
				mth_89(1, 20, empty2, "(" + empty + ") National Healthcare Reimbursement Number (NHRN)");
				continue;
			}
			switch (empty)
			{
			case "8001":
				mth_90(14, empty2, "Roll products - width, length, core diameter, direction, splices");
				continue;
			case "8002":
				mth_89(1, 20, empty2, "(" + empty + ") Cellular mobile telephone identifier");
				continue;
			case "8003":
				mth_108(empty2);
				continue;
			case "8004":
				mth_109(empty2);
				continue;
			case "8005":
				mth_90(6, empty2, "Price per unit of measure");
				continue;
			case "8006":
				mth_110(empty2);
				continue;
			case "8007":
				mth_89(1, 34, empty2, "(" + empty + ") International Bank Account Number (IBAN)");
				continue;
			case "8008":
				mth_111(empty2);
				continue;
			case "8010":
				mth_112(empty2);
				continue;
			case "8011":
				mth_91(1, 12, empty2, "(" + empty + ") Component / Part Identifier serial number");
				continue;
			case "8012":
				mth_89(1, 20, empty2, "(" + empty + ") Software version");
				continue;
			case "8017":
			case "8018":
				mth_113(empty2);
				continue;
			case "8019":
				mth_91(1, 10, empty2, "(" + empty + ") Service Relation Instance Number (SRIN)");
				continue;
			case "8020":
				mth_89(1, 25, empty2, "(" + empty + ") Payment slip reference number");
				continue;
			case "8110":
				mth_89(1, 70, empty2, "(" + empty + ") Coupon code identification for use in North America");
				continue;
			case "8111":
				mth_90(4, empty2, "(" + empty + ") Loyalty points of a coupon");
				continue;
			case "8200":
				mth_89(1, 70, empty2, "(" + empty + ") Extended packaging URL");
				continue;
			case "90":
				mth_89(1, 30, empty2, "(" + empty + ") Information mutually agreed between trading partners");
				continue;
			}
			if (num2 >= 91 && num2 <= 99)
			{
				mth_89(1, 30, empty2, "(" + empty + ") Company internal information");
			}
			else if (empty == "8112")
			{
				mth_89(1, 70, empty2, "(" + empty + ") Paperless coupon code identification for use in North America");
			}
			else
			{
				new BarcodeException(30000, "Invalid Application Identifier (AI): " + empty);
			}
		}
	}
}
