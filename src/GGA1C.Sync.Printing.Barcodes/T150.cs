using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Neodynamic.SDK.Barcode;

internal class T150
{
	private string fld_1067;

	private string fld_1068;

	private Color fld_1069;

	private Color fld_1070;

	private bool fld_1071;

	private bool fld_1072;

	private bool fld_1073;

	private bool fld_1074;

	private string fld_1075;

	private Color fld_1076;

	private double fld_1077;

	private double fld_1078;

	private double fld_1079;

	private double fld_1080;

	private Rotate fld_1081;

	private double fld_1082;

	private bool fld_1083;

	private Alignment fld_1084;

	private Alignment fld_1085;

	private double fld_1086;

	private Color fld_1087;

	private bool fld_1088;

	private double fld_1089;

	private double fld_1090;

	private double fld_1091;

	private double fld_1092;

	private double fld_1093;

	private double fld_1094;

	private bool fld_1095;

	private double fld_1096;

	private bool fld_1097;

	private bool fld_1098;

	private double fld_1099;

	private double fld_1100;

	private double fld_1101;

	private bool fld_1102;

	private BearerBarStyle fld_1103;

	private double fld_1104;

	private BarcodeUnit fld_1105;

	private double fld_1106;

	private bool fld_1107;

	private T119 fld_1108;

	private Symbology fld_1109;

	private CodabarStartStopChar fld_1110;

	private CodabarStartStopChar fld_1111;

	private bool fld_1112;

	private T214 fld_1113;

	private T215 fld_1114;

	private bool fld_1115;

	private DataMatrixFormat fld_1116;

	private DataMatrixEncoding fld_1117;

	private Supplement fld_1118;

	private double fld_1119;

	private double fld_1120;

	private string fld_1121;

	private UpcE fld_1122;

	private int fld_1123;

	private int fld_1124;

	private T218 fld_1125;

	private T219 fld_1126;

	private bool fld_1127;

	private bool fld_1128;

	private QRCodeEncoding fld_1129;

	private QRCodeErrorCorrectionLevel fld_1130;

	private QRCodeVersion fld_1131;

	private string fld_1132;

	private MicroQRCodeVersion fld_1133;

	private FIM fld_1134;

	private int fld_1135;

	private TelepenEncoding fld_1136;

	private double fld_1137;

	private double fld_1138;

	private double fld_1139;

	private double fld_1140;

	private double fld_1141;

	private double fld_1142;

	private AztecCodeFormat fld_1143;

	private int fld_1144;

	private int fld_1145;

	private int fld_1146;

	private int fld_1147;

	private string fld_1148;

	private double fld_1149;

	private string fld_1150;

	private T217 fld_1151;

	private T216 fld_1152;

	private bool fld_1153;

	private bool fld_1154;

	private bool fld_1155;

	private MsiChecksum fld_1156;

	private Margin fld_1157;

	private Color fld_1158;

	private bool fld_1159;

	private bool fld_1160;

	private bool fld_1161;

	private bool fld_1162;

	private string fld_1163;

	private double fld_1164;

	private string fld_1165;

	private int fld_1166;

	private MaxiCodeModes fld_1167;

	private bool fld_1168;

	private int fld_1169;

	private int fld_1170;

	private string fld_1171;

	private int fld_1172;

	private int fld_1173;

	private string fld_1174;

	private string fld_1175;

	private double fld_1176;

	private string fld_1177;

	private bool fld_1178;

	internal double fld_1179;

	internal string fld_1180;

	internal bool fld_1181;

	internal bool fld_1182;

	internal string fld_1183;

	internal string fld_1184;

	private bool fld_1185;

	private string fld_1186;


	private bool fld_1188;

	private string fld_1189;

	private string fld_1190;

	private bool fld_1191;

	private bool fld_1192;

	private HanXinCodeEncoding fld_1193;

	private HanXinCodeErrorCorrectionLevel fld_1194;

	private HanXinCodeVersion fld_1195;

	private string fld_1196;

	private double fld_1197;

	private ItfHmark fld_1198;

	private ItfHmark fld_1199;

	private bool fld_1200;

	private Hashtable fld_1201;

	private string fld_1202;

	private string fld_1203;

	private LogoPosition fld_1204;

	private int fld_1205;

	private int fld_1206;

	private bool fld_1207;

	private bool fld_1208;

	private int fld_1209;

	private int fld_1210;

	private bool fld_1211;

	private double fld_1212;

	private string fld_1213;

	private DotCodeModuleShape fld_1214;

	private double fld_1215;

	private bool fld_1216;

	internal bool fld_1217;

	public T150()
	{
		if (uint.MaxValue != 0)
		{
			fld_1102 = true;
		}
		if (5u != 0)
		{
			fld_1107 = true;
		}
		if (true)
		{
			fld_1109 = Symbology.Code39;
		}
		if (5u != 0)
		{
			fld_1112 = true;
		}
		if (5u != 0)
		{
			fld_1115 = true;
		}
		if (7u != 0)
		{
			fld_1119 = 0.15;
		}
		if (3u != 0)
		{
			fld_1120 = 0.15;
		}
		if (true)
		{
			fld_1121 = "0";
		}
		if (0 == 0)
		{
			fld_1126 = T219.fld_1995;
		}
		fld_1130 = QRCodeErrorCorrectionLevel.fld_2010;
		fld_1132 = "ISO-8859-1";
		fld_1135 = 10;
		fld_1137 = 0.0417;
		fld_1138 = 0.0417;
		fld_1139 = 0.0417;
		fld_1140 = 0.0208;
		fld_1141 = 0.0625;
		fld_1142 = 0.0417;
		fld_1144 = 23;
		fld_1145 = -1;
		fld_1148 = "000";
		fld_1150 = "ISO-8859-1";
		fld_1153 = true;
		fld_1157 = new Margin(0.0);
		fld_1158 = Color.Black;
		fld_1163 = "Arial";
		fld_1164 = 8.0;
		fld_1165 = string.Empty;
		fld_1166 = 4;
		fld_1167 = MaxiCodeModes.fld_1938;
		fld_1169 = 1;
		fld_1170 = 1;
		fld_1171 = "ISO-8859-1";
		fld_1172 = 1;
		fld_1173 = 1;
		fld_1174 = "001001";
		fld_1175 = string.Empty;
		fld_1177 = string.Empty;
		fld_1180 = string.Empty;
		fld_1183 = string.Empty;
		fld_1184 = string.Empty;
		fld_1186 = "ISO-8859-1";
		fld_1189 = string.Empty;
		fld_1190 = string.Empty;
		fld_1196 = "ISO-8859-1";
		fld_1197 = 0.0417;
		fld_1201 = new Hashtable();
		fld_1202 = string.Empty;
		fld_1203 = string.Empty;
		fld_1205 = 20;
		fld_1206 = 100;
		fld_1207 = true;
		fld_1212 = 0.0417;
		fld_1213 = string.Empty;
		fld_1217 = true;
		fld_1067 = string.Empty;
		mth_718(Color.Black);
		mth_722(Color.Black);
		fld_1077 = 8.0;
		fld_1078 = 0.2;
		fld_1093 = 0.2;
		fld_1094 = 0.1;
		fld_1079 = 1.0 / 96.0;
		fld_1080 = 2.0;
		fld_1081 = Rotate.fld_2056;
		fld_1068 = "1234567890";
		fld_1082 = 0.1;
		fld_1071 = false;
		fld_1072 = false;
		fld_1073 = false;
		fld_1074 = false;
		fld_1075 = "Arial";
		fld_1083 = true;
		fld_1084 = Alignment.fld_1438;
		fld_1085 = Alignment.fld_1442;
		fld_1086 = 0.0;
		mth_754(Color.Black);
		fld_1088 = true;
		fld_1089 = 0.0;
		fld_1090 = 0.0;
		fld_1091 = 1.0;
		fld_1092 = 1.0;
		mth_720(Color.White);
		fld_1095 = true;
		fld_1096 = 0.25;
		fld_1097 = false;
		fld_1098 = true;
		fld_1101 = 0.0313;
		fld_1099 = 0.08;
		fld_1100 = 0.0208;
		fld_1103 = BearerBarStyle.fld_1682;
		fld_1104 = 0.05;
	}

	internal T119 mth_699()
	{
		if (fld_1108 == null)
		{
			T119 t = new T119();
			if (2u != 0)
			{
				fld_1108 = t;
			}
		}
		return fld_1108;
	}

	internal void mth_700(T119 p_0)
	{
		if (8u != 0)
		{
			fld_1108 = p_0;
		}
	}

	public bool mth_701()
	{
		_ = 1;
		if (2 == 0)
		{
		}
		return fld_1107;
	}

	public void mth_702(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_1107 = flag;
		}
	}

	public BarcodeUnit mth_703()
	{
		_ = 8;
		if (false)
		{
		}
		return fld_1105;
	}

	public void mth_704(BarcodeUnit p_0)
	{
		if (true)
		{
			fld_1105 = p_0;
		}
	}

	public Margin mth_705()
	{
		_ = 6;
		if (5 == 0)
		{
		}
		return fld_1157;
	}

	public void mth_706(Margin p_0)
	{
		if (2u != 0)
		{
			fld_1157 = p_0;
		}
		if (uint.MaxValue != 0)
		{
			mth_702(p_0: true);
		}
	}

	public double mth_707()
	{
		_ = 6;
		if (7 == 0)
		{
		}
		return fld_1106;
	}

	public void mth_708(double p_0)
	{
		if (fld_1106 != p_0)
		{
			if (true)
			{
				fld_1106 = p_0;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_709()
	{
		_ = 8;
		if (4 == 0)
		{
		}
		return fld_1171;
	}

	public void mth_710(string p_0)
	{
		if (fld_1171 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1171 = p_0;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public MsiChecksum mth_711()
	{
		_ = 6;
		if (1 == 0)
		{
		}
		return fld_1156;
	}

	public void mth_712(MsiChecksum p_0)
	{
		if (fld_1156 != p_0)
		{
			if (8u != 0)
			{
				fld_1156 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_713()
	{
		_ = 6;
		if (-1 == 0)
		{
		}
		return fld_1067;
	}

	public void mth_714(string p_0)
	{
		if (3u != 0)
		{
			fld_1067 = p_0;
		}
	}

	public string mth_715()
	{
		_ = 5;
		if (3 == 0)
		{
		}
		return fld_1068;
	}

	public void mth_716(string p_0)
	{
		if (fld_1068 != p_0)
		{
			if (0 == 0)
			{
				fld_1068 = p_0;
			}
			if (2u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public Color mth_717()
	{
		_ = 0;
		if (5 == 0)
		{
		}
		return fld_1070;
	}

	public void mth_718(Color p_0)
	{
		if (4u != 0)
		{
			fld_1070 = p_0;
		}
	}

	public Color mth_719()
	{
		_ = 8;
		if (6 == 0)
		{
		}
		return fld_1069;
	}

	public void mth_720(Color p_0)
	{
		if (7u != 0)
		{
			fld_1069 = p_0;
		}
	}

	public Color mth_721()
	{
		_ = 0;
		if (false)
		{
		}
		return fld_1076;
	}

	public void mth_722(Color p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1076 = p_0;
		}
	}

	public double mth_723()
	{
		_ = 6;
		if (6 == 0)
		{
		}
		return fld_1077;
	}

	public void mth_724(double p_0)
	{
		if (8u != 0)
		{
			fld_1077 = p_0;
		}
	}

	public double mth_725()
	{
		_ = 0;
		if (8 == 0)
		{
		}
		return fld_1078;
	}

	public void mth_726(double p_0)
	{
		if (fld_1078 != p_0)
		{
			if (3u != 0)
			{
				fld_1078 = p_0;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_727()
	{
		_ = 2;
		if (1 == 0)
		{
		}
		return fld_1079;
	}

	public void mth_728(double p_0)
	{
		if (fld_1079 != p_0)
		{
			if (7u != 0)
			{
				fld_1079 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_729()
	{
		_ = 1;
		if (-1 == 0)
		{
		}
		return fld_1080;
	}

	public void mth_730(double p_0)
	{
		if (fld_1080 != p_0)
		{
			if (0 == 0)
			{
				fld_1080 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_731()
	{
		_ = 3;
		if (3 == 0)
		{
		}
		return fld_1071;
	}

	public void mth_732(bool p_0)
	{
		bool flag = p_0;
		if (5u != 0)
		{
			fld_1071 = flag;
		}
	}

	public bool mth_733()
	{
		_ = 3;
		if (3 == 0)
		{
		}
		return fld_1072;
	}

	public void mth_734(bool p_0)
	{
		bool flag = p_0;
		if (6u != 0)
		{
			fld_1072 = flag;
		}
	}

	public bool mth_735()
	{
		_ = 4;
		if (3 == 0)
		{
		}
		return fld_1073;
	}

	public void mth_736(bool p_0)
	{
		bool flag = p_0;
		if (7u != 0)
		{
			fld_1073 = flag;
		}
	}

	public bool mth_737()
	{
		_ = 1;
		if (4 == 0)
		{
		}
		return fld_1074;
	}

	public void mth_738(bool p_0)
	{
		bool flag = p_0;
		if (uint.MaxValue != 0)
		{
			fld_1074 = flag;
		}
	}

	public string mth_739()
	{
		_ = 4;
		if (6 == 0)
		{
		}
		return fld_1075;
	}

	public void mth_740(string p_0)
	{
		if (2u != 0)
		{
			fld_1075 = p_0;
		}
	}

	public Rotate mth_741()
	{
		_ = -1;
		if (-1 == 0)
		{
		}
		return fld_1081;
	}

	public void mth_742(Rotate p_0)
	{
		if (0 == 0)
		{
			fld_1081 = p_0;
		}
	}

	public double mth_743()
	{
		_ = 8;
		if (false)
		{
		}
		return fld_1082;
	}

	public void mth_744(double p_0)
	{
		if (7u != 0)
		{
			fld_1082 = p_0;
		}
		if (true)
		{
			mth_702(p_0: true);
		}
	}

	public bool mth_745()
	{
		_ = 3;
		if (4 == 0)
		{
		}
		return fld_1083;
	}

	public void mth_746(bool p_0)
	{
		bool flag = p_0;
		if (8u != 0)
		{
			fld_1083 = flag;
		}
	}

	public Alignment mth_747()
	{
		_ = 8;
		if (8 == 0)
		{
		}
		return fld_1084;
	}

	public void mth_748(Alignment p_0)
	{
		if (p_0.Equals(fld_1085))
		{
			Alignment p_1 = p_0;
			if (6u != 0)
			{
				mth_987(p_1, "Code");
			}
		}
		Alignment alignment = p_0;
		if (6u != 0)
		{
			fld_1084 = alignment;
		}
	}

	public Alignment mth_749()
	{
		_ = 0;
		if (4 == 0)
		{
		}
		return fld_1085;
	}

	public void mth_750(Alignment p_0)
	{
		if (p_0.Equals(fld_1084))
		{
			Alignment p_1 = p_0;
			if (8u != 0)
			{
				mth_987(p_1, "Text");
			}
		}
		Alignment alignment = p_0;
		if (uint.MaxValue != 0)
		{
			fld_1085 = alignment;
		}
	}

	public double mth_751()
	{
		_ = 1;
		if (2 == 0)
		{
		}
		return fld_1086;
	}

	public void mth_752(double p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1086 = p_0;
		}
	}

	public Color mth_753()
	{
		_ = 1;
		if (5 == 0)
		{
		}
		return fld_1087;
	}

	public void mth_754(Color p_0)
	{
		if (true)
		{
			fld_1087 = p_0;
		}
	}

	public bool mth_755()
	{
		_ = 2;
		if (2 == 0)
		{
		}
		return fld_1088;
	}

	public void mth_756(bool p_0)
	{
		if (fld_1088 != p_0)
		{
			bool flag = p_0;
			if (2u != 0)
			{
				fld_1088 = flag;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_757()
	{
		_ = 5;
		if (5 == 0)
		{
		}
		return fld_1089;
	}

	public void mth_758(double p_0)
	{
		if (3u != 0)
		{
			fld_1089 = p_0;
		}
	}

	public double mth_759()
	{
		_ = 7;
		if (4 == 0)
		{
		}
		return fld_1090;
	}

	public void mth_760(double p_0)
	{
		if (7u != 0)
		{
			fld_1090 = p_0;
		}
	}

	public double mth_761()
	{
		_ = 0;
		if (1 == 0)
		{
		}
		return fld_1091;
	}

	public void mth_762(double p_0)
	{
		if (true)
		{
			fld_1091 = p_0;
		}
	}

	public double mth_763()
	{
		_ = 3;
		if (5 == 0)
		{
		}
		return fld_1092;
	}

	public void mth_764(double p_0)
	{
		if (6u != 0)
		{
			fld_1092 = p_0;
		}
	}

	public double mth_765()
	{
		_ = -1;
		if (7 == 0)
		{
		}
		return fld_1093;
	}

	public void mth_766(double p_0)
	{
		if (fld_1093 != p_0)
		{
			if (6u != 0)
			{
				fld_1093 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_767()
	{
		_ = -1;
		if (1 == 0)
		{
		}
		return fld_1094;
	}

	public void mth_768(double p_0)
	{
		if (fld_1094 != p_0)
		{
			if (2u != 0)
			{
				fld_1094 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_769()
	{
		_ = 5;
		if (4 == 0)
		{
		}
		return fld_1095;
	}

	public void mth_770(bool p_0)
	{
		if (fld_1095 == p_0)
		{
			return;
		}
		bool flag = p_0;
		if (3u != 0)
		{
			fld_1095 = flag;
		}
		if (p_0)
		{
			if (true)
			{
				mth_750(Alignment.fld_1442);
			}
		}
		if (uint.MaxValue != 0)
		{
			mth_702(p_0: true);
		}
	}

	public double mth_771()
	{
		_ = 3;
		if (4 == 0)
		{
		}
		return fld_1096;
	}

	public void mth_772(double p_0)
	{
		if (fld_1096 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1096 = p_0;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_773()
	{
		_ = 2;
		if (2 == 0)
		{
		}
		return fld_1097;
	}

	public void mth_774(bool p_0)
	{
		bool flag = p_0;
		if (4u != 0)
		{
			fld_1097 = flag;
		}
	}

	public bool mth_775()
	{
		_ = 3;
		if (8 == 0)
		{
		}
		return fld_1098;
	}

	public void mth_776(bool p_0)
	{
		if (fld_1098 != p_0)
		{
			bool flag = p_0;
			if (6u != 0)
			{
				fld_1098 = flag;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public BearerBarStyle mth_777()
	{
		_ = 7;
		if (1 == 0)
		{
		}
		return fld_1103;
	}

	public void mth_778(BearerBarStyle p_0)
	{
		if (fld_1103 != p_0)
		{
			if (true)
			{
				fld_1103 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_779()
	{
		_ = 6;
		if (8 == 0)
		{
		}
		return fld_1104;
	}

	public void mth_780(double p_0)
	{
		if (fld_1104 != p_0)
		{
			if (7u != 0)
			{
				fld_1104 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_781()
	{
		_ = 8;
		if (3 == 0)
		{
		}
		return fld_1154;
	}

	public void mth_782(bool p_0)
	{
		bool flag = p_0;
		if (true)
		{
			fld_1154 = flag;
		}
	}

	public CodabarStartStopChar mth_783()
	{
		_ = 6;
		if (3 == 0)
		{
		}
		return fld_1110;
	}

	public void mth_784(CodabarStartStopChar p_0)
	{
		if (fld_1110 != p_0)
		{
			if (true)
			{
				fld_1110 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public CodabarStartStopChar mth_785()
	{
		_ = 5;
		if (7 == 0)
		{
		}
		return fld_1111;
	}

	public void mth_786(CodabarStartStopChar p_0)
	{
		if (fld_1111 != p_0)
		{
			if (5u != 0)
			{
				fld_1111 = p_0;
			}
			if (3u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_787()
	{
		_ = -1;
		if (2 == 0)
		{
		}
		return fld_1112;
	}

	public void mth_788(bool p_0)
	{
		if (fld_1112 != p_0)
		{
			bool flag = p_0;
			if (true)
			{
				fld_1112 = flag;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public T214 mth_789()
	{
		_ = 7;
		if (6 == 0)
		{
		}
		return fld_1113;
	}

	public void mth_790(T214 p_0)
	{
		if (fld_1113 != p_0)
		{
			if (5u != 0)
			{
				fld_1113 = p_0;
			}
			if (3u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public Symbology mth_791()
	{
		_ = 1;
		if (4 == 0)
		{
		}
		return fld_1109;
	}

	public void mth_792(Symbology p_0)
	{
		if (fld_1109 != p_0)
		{
			if (4u != 0)
			{
				fld_1109 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public T215 mth_793()
	{
		_ = 1;
		if (-1 == 0)
		{
		}
		return fld_1114;
	}

	public void mth_794(T215 p_0)
	{
		if (fld_1114 != p_0)
		{
			if (4u != 0)
			{
				fld_1114 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_795()
	{
		_ = 4;
		if (false)
		{
		}
		return fld_1115;
	}

	public void mth_796(bool p_0)
	{
		if (fld_1115 != p_0)
		{
			bool flag = p_0;
			if (8u != 0)
			{
				fld_1115 = flag;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_797()
	{
		_ = 3;
		if (false)
		{
		}
		return fld_1139;
	}

	public void mth_798(double p_0)
	{
		if (fld_1139 != p_0)
		{
			if (2u != 0)
			{
				fld_1139 = p_0;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_799()
	{
		_ = 7;
		if (8 == 0)
		{
		}
		return fld_1138;
	}

	public void mth_800(double p_0)
	{
		if (fld_1138 != p_0)
		{
			if (8u != 0)
			{
				fld_1138 = p_0;
			}
			if (2u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_801()
	{
		_ = -1;
		if (2 == 0)
		{
		}
		return fld_1137;
	}

	public void mth_802(double p_0)
	{
		if (fld_1137 != p_0)
		{
			if (2u != 0)
			{
				fld_1137 = p_0;
			}
			if (5u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_803()
	{
		_ = 2;
		if (2 == 0)
		{
		}
		return fld_1155;
	}

	public void mth_804(bool p_0)
	{
		if (fld_1155 != p_0)
		{
			bool flag = p_0;
			if (0 == 0)
			{
				fld_1155 = flag;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public DataMatrixFormat mth_805()
	{
		_ = 6;
		if (5 == 0)
		{
		}
		return fld_1116;
	}

	public void mth_806(DataMatrixFormat p_0)
	{
		if (fld_1116 != p_0)
		{
			if (0 == 0)
			{
				fld_1116 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public DataMatrixEncoding mth_807()
	{
		_ = 0;
		if (6 == 0)
		{
		}
		return fld_1117;
	}

	public void mth_808(DataMatrixEncoding p_0)
	{
		if (fld_1117 != p_0)
		{
			if (3u != 0)
			{
				fld_1117 = p_0;
			}
			if (8u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public Supplement mth_809()
	{
		_ = 8;
		if (5 == 0)
		{
		}
		return fld_1118;
	}

	public void mth_810(Supplement p_0)
	{
		if (fld_1118 != p_0)
		{
			if (3u != 0)
			{
				fld_1118 = p_0;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_811()
	{
		_ = 6;
		if (1 == 0)
		{
		}
		return fld_1120;
	}

	public void mth_812(double p_0)
	{
		if (fld_1120 != p_0)
		{
			if (0 == 0)
			{
				fld_1120 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_813()
	{
		_ = 4;
		if (3 == 0)
		{
		}
		return fld_1119;
	}

	public void mth_814(double p_0)
	{
		if (fld_1119 != p_0)
		{
			if (true)
			{
				fld_1119 = p_0;
			}
			if (3u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_815()
	{
		_ = 1;
		if (6 == 0)
		{
		}
		return fld_1121;
	}

	public void mth_816(string p_0)
	{
		if (fld_1121 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1121 = p_0;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public UpcE mth_817()
	{
		_ = 8;
		if (3 == 0)
		{
		}
		return fld_1122;
	}

	public void mth_818(UpcE p_0)
	{
		if (fld_1122 != p_0)
		{
			if (0 == 0)
			{
				fld_1122 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_819()
	{
		_ = -1;
		if (7 == 0)
		{
		}
		return fld_1124;
	}

	public void mth_820(int p_0)
	{
		if (fld_1124 != p_0)
		{
			if (7u != 0)
			{
				fld_1124 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_821()
	{
		_ = 5;
		if (1 == 0)
		{
		}
		return fld_1123;
	}

	public void mth_822(int p_0)
	{
		if (fld_1123 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1123 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public T219 mth_823()
	{
		_ = 4;
		if (-1 == 0)
		{
		}
		return fld_1126;
	}

	public void mth_824(T219 p_0)
	{
		if (fld_1126 != p_0)
		{
			if (5u != 0)
			{
				fld_1126 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public T218 mth_825()
	{
		_ = 0;
		if (1 == 0)
		{
		}
		return fld_1125;
	}

	public void mth_826(T218 p_0)
	{
		if (fld_1125 != p_0)
		{
			if (4u != 0)
			{
				fld_1125 = p_0;
			}
			if (3u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_827()
	{
		_ = -1;
		if (3 == 0)
		{
		}
		return fld_1127;
	}

	public void mth_828(bool p_0)
	{
		if (fld_1127 != p_0)
		{
			bool flag = p_0;
			if (uint.MaxValue != 0)
			{
				fld_1127 = flag;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_829()
	{
		_ = 5;
		if (1 == 0)
		{
		}
		return fld_1099;
	}

	public void mth_830(double p_0)
	{
		if (fld_1099 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1099 = p_0;
			}
			if (8u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_831()
	{
		_ = -1;
		if (6 == 0)
		{
		}
		return fld_1100;
	}

	public void mth_832(double p_0)
	{
		if (fld_1100 != p_0)
		{
			if (0 == 0)
			{
				fld_1100 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_833()
	{
		_ = 1;
		if (7 == 0)
		{
		}
		return fld_1101;
	}

	public void mth_834(double p_0)
	{
		if (fld_1101 != p_0)
		{
			if (0 == 0)
			{
				fld_1101 = p_0;
			}
			if (2u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_835()
	{
		_ = 5;
		if (8 == 0)
		{
		}
		return fld_1102;
	}

	public void mth_836(bool p_0)
	{
		if (fld_1102 != p_0)
		{
			bool flag = p_0;
			if (0 == 0)
			{
				fld_1102 = flag;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_837()
	{
		_ = 0;
		if (false)
		{
		}
		return fld_1128;
	}

	public void mth_838(bool p_0)
	{
		if (fld_1128 != p_0)
		{
			bool flag = p_0;
			if (2u != 0)
			{
				fld_1128 = flag;
			}
		}
	}

	public QRCodeEncoding mth_839()
	{
		_ = 6;
		if (false)
		{
		}
		return fld_1129;
	}

	public void mth_840(QRCodeEncoding p_0)
	{
		if (fld_1129 != p_0)
		{
			if (5u != 0)
			{
				fld_1129 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public QRCodeErrorCorrectionLevel mth_841()
	{
		_ = 3;
		if (5 == 0)
		{
		}
		return fld_1130;
	}

	public void mth_842(QRCodeErrorCorrectionLevel p_0)
	{
		if (fld_1130 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1130 = p_0;
			}
			if (5u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public QRCodeVersion mth_843()
	{
		_ = -1;
		if (false)
		{
		}
		return fld_1131;
	}

	public void mth_844(QRCodeVersion p_0)
	{
		if (fld_1131 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1131 = p_0;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_845()
	{
		_ = 4;
		if (2 == 0)
		{
		}
		return fld_1132;
	}

	public void mth_846(string p_0)
	{
		if (fld_1132 != p_0)
		{
			if (4u != 0)
			{
				fld_1132 = p_0;
			}
			if (3u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public FIM mth_847()
	{
		_ = 4;
		if (-1 == 0)
		{
		}
		return fld_1134;
	}

	public void mth_848(FIM p_0)
	{
		if (fld_1134 != p_0)
		{
			if (0 == 0)
			{
				fld_1134 = p_0;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_849()
	{
		_ = 1;
		if (7 == 0)
		{
		}
		return fld_1135;
	}

	public void mth_850(int p_0)
	{
		if (fld_1135 != p_0)
		{
			if (true)
			{
				fld_1135 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public TelepenEncoding mth_851()
	{
		_ = -1;
		if (4 == 0)
		{
		}
		return fld_1136;
	}

	public void mth_852(TelepenEncoding p_0)
	{
		if (fld_1136 != p_0)
		{
			if (5u != 0)
			{
				fld_1136 = p_0;
			}
			if (8u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_853()
	{
		_ = 6;
		if (1 == 0)
		{
		}
		return fld_1140;
	}

	public void mth_854(double p_0)
	{
		if (fld_1140 != p_0)
		{
			if (3u != 0)
			{
				fld_1140 = p_0;
			}
			if (5u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_855()
	{
		_ = 1;
		if (2 == 0)
		{
		}
		return fld_1141;
	}

	public void mth_856(double p_0)
	{
		if (fld_1141 != p_0)
		{
			if (5u != 0)
			{
				fld_1141 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_857()
	{
		_ = 4;
		if (4 == 0)
		{
		}
		return fld_1142;
	}

	public void mth_858(double p_0)
	{
		if (fld_1142 != p_0)
		{
			if (true)
			{
				fld_1142 = p_0;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public AztecCodeFormat mth_859()
	{
		_ = 7;
		if (-1 == 0)
		{
		}
		return fld_1143;
	}

	public void mth_860(AztecCodeFormat p_0)
	{
		if (fld_1143 != p_0)
		{
			if (0 == 0)
			{
				fld_1143 = p_0;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_861()
	{
		_ = 6;
		if (6 == 0)
		{
		}
		return fld_1144;
	}

	public void mth_862(int p_0)
	{
		if (fld_1144 != p_0)
		{
			if (8u != 0)
			{
				fld_1144 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_863()
	{
		_ = 0;
		if (-1 == 0)
		{
		}
		return fld_1145;
	}

	public void mth_864(int p_0)
	{
		if (fld_1145 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1145 = p_0;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_865()
	{
		_ = 1;
		if (2 == 0)
		{
		}
		return fld_1146;
	}

	public void mth_866(int p_0)
	{
		if (fld_1146 != p_0)
		{
			if (0 == 0)
			{
				fld_1146 = p_0;
			}
			if (5u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_867()
	{
		_ = 3;
		if (false)
		{
		}
		return fld_1147;
	}

	public void mth_868(int p_0)
	{
		if (fld_1147 != p_0)
		{
			if (5u != 0)
			{
				fld_1147 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_869()
	{
		_ = 2;
		if (3 == 0)
		{
		}
		return fld_1148;
	}

	public void mth_870(string p_0)
	{
		if (fld_1148 != p_0)
		{
			if (8u != 0)
			{
				fld_1148 = p_0;
			}
			if (2u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_871()
	{
		_ = -1;
		if (8 == 0)
		{
		}
		return fld_1149;
	}

	public void mth_872(double p_0)
	{
		if (fld_1149 != p_0)
		{
			if (0 == 0)
			{
				fld_1149 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public T217 mth_873()
	{
		_ = 6;
		if (8 == 0)
		{
		}
		return fld_1151;
	}

	public void mth_874(T217 p_0)
	{
		if (fld_1151 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1151 = p_0;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public T216 mth_875()
	{
		_ = 5;
		if (8 == 0)
		{
		}
		return fld_1152;
	}

	public void mth_876(T216 p_0)
	{
		if (fld_1152 != p_0)
		{
			if (2u != 0)
			{
				fld_1152 = p_0;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_877()
	{
		_ = 3;
		if (-1 == 0)
		{
		}
		return fld_1153;
	}

	public void mth_878(bool p_0)
	{
		if (fld_1153 != p_0)
		{
			bool flag = p_0;
			if (6u != 0)
			{
				fld_1153 = flag;
			}
			if (5u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public Color mth_879()
	{
		_ = 3;
		if (3 == 0)
		{
		}
		return fld_1158;
	}

	public void mth_880(Color p_0)
	{
		if (4u != 0)
		{
			fld_1158 = p_0;
		}
	}

	public bool mth_881()
	{
		_ = 4;
		if (5 == 0)
		{
		}
		return fld_1159;
	}

	public void mth_882(bool p_0)
	{
		bool flag = p_0;
		if (8u != 0)
		{
			fld_1159 = flag;
		}
	}

	public bool mth_883()
	{
		_ = -1;
		if (6 == 0)
		{
		}
		return fld_1160;
	}

	public void mth_884(bool p_0)
	{
		bool flag = p_0;
		if (2u != 0)
		{
			fld_1160 = flag;
		}
	}

	public bool mth_885()
	{
		_ = 5;
		if (5 == 0)
		{
		}
		return fld_1161;
	}

	public void mth_886(bool p_0)
	{
		bool flag = p_0;
		if (3u != 0)
		{
			fld_1161 = flag;
		}
	}

	public bool mth_887()
	{
		_ = 3;
		if (-1 == 0)
		{
		}
		return fld_1162;
	}

	public void mth_888(bool p_0)
	{
		bool flag = p_0;
		if (4u != 0)
		{
			fld_1162 = flag;
		}
	}

	public string mth_889()
	{
		_ = 3;
		if (2 == 0)
		{
		}
		return fld_1163;
	}

	public void mth_890(string p_0)
	{
		if (8u != 0)
		{
			fld_1163 = p_0;
		}
	}

	public double mth_891()
	{
		_ = 1;
		if (false)
		{
		}
		return fld_1164;
	}

	public void mth_892(double p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1164 = p_0;
		}
	}

	public string mth_893()
	{
		_ = 7;
		if (1 == 0)
		{
		}
		return fld_1165;
	}

	public void mth_894(string p_0)
	{
		if (2u != 0)
		{
			fld_1165 = p_0;
		}
	}

	public int mth_895()
	{
		_ = -1;
		if (1 == 0)
		{
		}
		return fld_1166;
	}

	public void mth_896(int p_0)
	{
		if (fld_1166 == p_0)
		{
			return;
		}
		if (p_0 >= 2 && p_0 <= 22 && p_0 % 2 == 0)
		{
			if (3u != 0)
			{
				fld_1166 = p_0;
			}
		}
		else if (3u != 0)
		{
			fld_1166 = 4;
		}
		if (5u != 0)
		{
			mth_702(p_0: true);
		}
	}

	public MaxiCodeModes mth_897()
	{
		_ = 1;
		if (2 == 0)
		{
		}
		return fld_1167;
	}

	public void mth_898(MaxiCodeModes p_0)
	{
		if (fld_1167 != p_0)
		{
			if (2u != 0)
			{
				fld_1167 = p_0;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_899()
	{
		_ = 2;
		if (3 == 0)
		{
		}
		return fld_1168;
	}

	public void mth_900(bool p_0)
	{
		if (fld_1168 != p_0)
		{
			bool flag = p_0;
			if (true)
			{
				fld_1168 = flag;
			}
			if (3u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_901()
	{
		_ = 1;
		if (-1 == 0)
		{
		}
		return fld_1169;
	}

	public void mth_902(int p_0)
	{
		if (fld_1169 != p_0)
		{
			if (3u != 0)
			{
				fld_1169 = p_0;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_903()
	{
		_ = 1;
		if (5 == 0)
		{
		}
		return fld_1170;
	}

	public void mth_904(int p_0)
	{
		if (fld_1170 != p_0)
		{
			if (true)
			{
				fld_1170 = p_0;
			}
			if (8u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public MicroQRCodeVersion mth_905()
	{
		_ = 1;
		if (1 == 0)
		{
		}
		return fld_1133;
	}

	public void mth_906(MicroQRCodeVersion p_0)
	{
		if (fld_1133 != p_0)
		{
			if (6u != 0)
			{
				fld_1133 = p_0;
			}
			if (5u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_907()
	{
		_ = -1;
		if (4 == 0)
		{
		}
		return fld_1150;
	}

	public void mth_908(string p_0)
	{
		if (fld_1150 != p_0)
		{
			if (true)
			{
				fld_1150 = p_0;
			}
			if (5u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_909()
	{
		_ = 4;
		if (1 == 0)
		{
		}
		return fld_1172;
	}

	public void mth_910(int p_0)
	{
		if (fld_1172 != p_0)
		{
			if (0 == 0)
			{
				fld_1172 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_911()
	{
		_ = 6;
		if (1 == 0)
		{
		}
		return fld_1173;
	}

	public void mth_912(int p_0)
	{
		if (fld_1173 != p_0)
		{
			if (0 == 0)
			{
				fld_1173 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_913()
	{
		_ = 6;
		if (2 == 0)
		{
		}
		return fld_1174;
	}

	public void mth_914(string p_0)
	{
		if (fld_1174 != p_0)
		{
			if (4u != 0)
			{
				fld_1174 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_915()
	{
		_ = 8;
		if (3 == 0)
		{
		}
		return fld_1175;
	}

	public void mth_916(string p_0)
	{
		if (fld_1175 != p_0)
		{
			if (0 == 0)
			{
				fld_1175 = p_0;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_917()
	{
		_ = 5;
		if (3 == 0)
		{
		}
		return fld_1176;
	}

	public void mth_918(double p_0)
	{
		if (fld_1176 != p_0)
		{
			if (5u != 0)
			{
				fld_1176 = p_0;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_919()
	{
		_ = 4;
		if (1 == 0)
		{
		}
		return fld_1177;
	}

	public void mth_920(string p_0)
	{
		if (fld_1177 != p_0)
		{
			if (4u != 0)
			{
				fld_1177 = p_0;
			}
			if (4u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_921()
	{
		_ = 2;
		if (false)
		{
		}
		return fld_1185;
	}

	public void mth_922(bool p_0)
	{
		if (fld_1185 != p_0)
		{
			bool flag = p_0;
			if (0 == 0)
			{
				fld_1185 = flag;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_923()
	{
		_ = 8;
		if (8 == 0)
		{
		}
		return fld_1178;
	}

	public void mth_924(bool p_0)
	{
		if (fld_1178 != p_0)
		{
			bool flag = p_0;
			if (uint.MaxValue != 0)
			{
				fld_1178 = flag;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_925()
	{
		_ = 7;
		if (7 == 0)
		{
		}
		return fld_1186;
	}

	public void mth_926(string p_0)
	{
		if (fld_1186 != p_0)
		{
			if (0 == 0)
			{
				fld_1186 = p_0;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}



	public bool mth_929()
	{
		_ = 2;
		if (-1 == 0)
		{
		}
		return fld_1188;
	}

	public void mth_930(bool p_0)
	{
		bool flag = p_0;
		if (5u != 0)
		{
			fld_1188 = flag;
		}
	}

	public string mth_931()
	{
		_ = 1;
		if (7 == 0)
		{
		}
		return fld_1189;
	}

	public void mth_932(string p_0)
	{
		if (8u != 0)
		{
			fld_1189 = p_0;
		}
	}

	public string mth_933()
	{
		_ = 4;
		if (false)
		{
		}
		return fld_1190;
	}

	public void mth_934(string p_0)
	{
		if (7u != 0)
		{
			fld_1190 = p_0;
		}
	}

	public bool mth_935()
	{
		_ = 0;
		if (7 == 0)
		{
		}
		return fld_1191;
	}

	public void mth_936(bool p_0)
	{
		if (fld_1191 != p_0)
		{
			bool flag = p_0;
			if (3u != 0)
			{
				fld_1191 = flag;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_937()
	{
		_ = 8;
		if (1 == 0)
		{
		}
		return fld_1192;
	}

	public void mth_938(bool p_0)
	{
		if (fld_1192 != p_0)
		{
			bool flag = p_0;
			if (2u != 0)
			{
				fld_1192 = flag;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public HanXinCodeEncoding mth_939()
	{
		_ = 3;
		if (3 == 0)
		{
		}
		return fld_1193;
	}

	public void mth_940(HanXinCodeEncoding p_0)
	{
		if (fld_1193 != p_0)
		{
			if (8u != 0)
			{
				fld_1193 = p_0;
			}
			if (uint.MaxValue != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public HanXinCodeErrorCorrectionLevel mth_941()
	{
		_ = 5;
		if (5 == 0)
		{
		}
		return fld_1194;
	}

	public void mth_942(HanXinCodeErrorCorrectionLevel p_0)
	{
		if (fld_1194 != p_0)
		{
			if (5u != 0)
			{
				fld_1194 = p_0;
			}
			if (2u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public HanXinCodeVersion mth_943()
	{
		_ = 0;
		if (8 == 0)
		{
		}
		return fld_1195;
	}

	public void mth_944(HanXinCodeVersion p_0)
	{
		if (fld_1195 != p_0)
		{
			if (7u != 0)
			{
				fld_1195 = p_0;
			}
			if (3u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_945()
	{
		_ = 2;
		if (4 == 0)
		{
		}
		return fld_1196;
	}

	public void mth_946(string p_0)
	{
		if (fld_1196 != p_0)
		{
			if (true)
			{
				fld_1196 = p_0;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_947()
	{
		_ = 6;
		if (5 == 0)
		{
		}
		return fld_1197;
	}

	public void mth_948(double p_0)
	{
		if (fld_1197 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1197 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public ItfHmark mth_949()
	{
		_ = 2;
		if (1 == 0)
		{
		}
		return fld_1198;
	}

	public void mth_950(ItfHmark p_0)
	{
		if (fld_1198 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1198 = p_0;
			}
			if (2u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public ItfHmark mth_951()
	{
		_ = 8;
		if (8 == 0)
		{
		}
		return fld_1199;
	}

	public void mth_952(ItfHmark p_0)
	{
		if (fld_1199 != p_0)
		{
			if (uint.MaxValue != 0)
			{
				fld_1199 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_953()
	{
		_ = 8;
		if (8 == 0)
		{
		}
		return fld_1200;
	}

	public void mth_954(bool p_0)
	{
		bool flag = p_0;
		if (2u != 0)
		{
			fld_1200 = flag;
		}
	}

	public Hashtable mth_955()
	{
		_ = 5;
		if (false)
		{
		}
		return fld_1201;
	}

	public void mth_956(Hashtable p_0)
	{
		if (0 == 0)
		{
			fld_1201 = p_0;
		}
	}

	public string mth_957()
	{
		_ = 7;
		if (6 == 0)
		{
		}
		return fld_1202;
	}

	public void mth_958(string p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1202 = p_0;
		}
	}

	public string mth_959()
	{
		_ = 1;
		if (7 == 0)
		{
		}
		return fld_1203;
	}

	public void mth_960(string p_0)
	{
		if (3u != 0)
		{
			fld_1203 = p_0;
		}
	}

	public LogoPosition mth_961()
	{
		_ = 5;
		if (7 == 0)
		{
		}
		return fld_1204;
	}

	public void mth_962(LogoPosition p_0)
	{
		if (2u != 0)
		{
			fld_1204 = p_0;
		}
	}

	public int mth_963()
	{
		_ = 0;
		if (1 == 0)
		{
		}
		return fld_1205;
	}

	public void mth_964(int p_0)
	{
		if (uint.MaxValue != 0)
		{
			fld_1205 = p_0;
		}
	}

	public int mth_965()
	{
		_ = 7;
		if (1 == 0)
		{
		}
		return fld_1206;
	}

	public void mth_966(int p_0)
	{
		if (8u != 0)
		{
			fld_1206 = p_0;
		}
	}

	public bool mth_967()
	{
		_ = 0;
		if (2 == 0)
		{
		}
		return fld_1207;
	}

	public void mth_968(bool p_0)
	{
		if (fld_1207 != p_0)
		{
			bool flag = p_0;
			if (true)
			{
				fld_1207 = flag;
			}
			if (true)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_969()
	{
		_ = 3;
		if (4 == 0)
		{
		}
		return fld_1208;
	}

	public void mth_970(bool p_0)
	{
		if (fld_1208 != p_0)
		{
			bool flag = p_0;
			if (3u != 0)
			{
				fld_1208 = flag;
			}
			if (0 == 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_971()
	{
		_ = 7;
		if (-1 == 0)
		{
		}
		return fld_1209;
	}

	public void mth_972(int p_0)
	{
		if (fld_1209 != p_0)
		{
			if (0 == 0)
			{
				fld_1209 = p_0;
			}
			if (2u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public int mth_973()
	{
		_ = 4;
		if (8 == 0)
		{
		}
		return fld_1210;
	}

	public void mth_974(int p_0)
	{
		if (fld_1210 != p_0)
		{
			if (6u != 0)
			{
				fld_1210 = p_0;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_975()
	{
		_ = 5;
		if (6 == 0)
		{
		}
		return fld_1211;
	}

	public void mth_976(bool p_0)
	{
		if (fld_1211 != p_0)
		{
			bool flag = p_0;
			if (uint.MaxValue != 0)
			{
				fld_1211 = flag;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_977()
	{
		_ = 0;
		if (false)
		{
		}
		return fld_1212;
	}

	public void mth_978(double p_0)
	{
		if (fld_1212 != p_0)
		{
			if (0 == 0)
			{
				fld_1212 = p_0;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public string mth_979()
	{
		_ = 0;
		if (3 == 0)
		{
		}
		return fld_1213;
	}

	public void mth_980(string p_0)
	{
		if (fld_1213 != p_0)
		{
			if (2u != 0)
			{
				fld_1213 = p_0;
			}
			if (5u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public DotCodeModuleShape mth_981()
	{
		_ = 3;
		if (1 == 0)
		{
		}
		return fld_1214;
	}

	public void mth_982(DotCodeModuleShape p_0)
	{
		if (fld_1214 != p_0)
		{
			if (7u != 0)
			{
				fld_1214 = p_0;
			}
			if (8u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public double mth_983()
	{
		_ = 6;
		if (6 == 0)
		{
		}
		return fld_1215;
	}

	public void mth_984(double p_0)
	{
		if (fld_1215 != p_0)
		{
			if (4u != 0)
			{
				fld_1215 = p_0;
			}
			if (7u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	public bool mth_985()
	{
		_ = 7;
		if (1 == 0)
		{
		}
		return fld_1216;
	}

	public void mth_986(bool p_0)
	{
		if (fld_1216 != p_0)
		{
			bool flag = p_0;
			if (uint.MaxValue != 0)
			{
				fld_1216 = flag;
			}
			if (6u != 0)
			{
				mth_702(p_0: true);
			}
		}
	}

	private void mth_987(Alignment p_0, string p_1)
	{
		Alignment alignment;
		if (8u != 0)
		{
			alignment = Alignment.fld_1438;
		}
		switch (p_0)
		{
		case Alignment.fld_1438:
			if (2u != 0)
			{
				alignment = Alignment.fld_1442;
			}
			break;
		case Alignment.fld_1439:
			if (4u != 0)
			{
				alignment = Alignment.fld_1443;
			}
			break;
		case Alignment.fld_1440:
			alignment = Alignment.fld_1444;
			break;
		case Alignment.fld_1441:
			alignment = Alignment.fld_1445;
			break;
		case Alignment.fld_1442:
			alignment = Alignment.fld_1438;
			break;
		case Alignment.fld_1443:
			alignment = Alignment.fld_1439;
			break;
		case Alignment.fld_1444:
			alignment = Alignment.fld_1440;
			break;
		case Alignment.fld_1445:
			alignment = Alignment.fld_1441;
			break;
		}
		if (p_1 == "Code")
		{
			fld_1085 = alignment;
			fld_1084 = p_0;
		}
		else
		{
			fld_1084 = alignment;
			fld_1085 = p_0;
		}
	}

	public static int mth_988(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (uint.MaxValue != 0)
			{
				num = 0;
			}
			int num2;
			if (4u != 0)
			{
				num2 = 0;
			}
			bool flag;
			if (7u != 0)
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
		throw new Exception();
	}

	public static int mth_989(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (true)
			{
				num = 0;
			}
			int num2;
			if (true)
			{
				num2 = 0;
			}
			bool flag;
			if (uint.MaxValue != 0)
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
		throw new Exception();
	}

	public static int mth_990(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (7u != 0)
			{
				num = 0;
			}
			int num2 = default;
			if (0 == 0)
			{
				num2 = 0;
			}
			bool flag;
			if (6u != 0)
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
		throw new Exception();
	}

	public static int mth_991(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (8u != 0)
			{
				num = 0;
			}
			int num2;
			if (3u != 0)
			{
				num2 = 0;
			}
			bool flag;
			if (6u != 0)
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
		throw new Exception();
	}

	public static int mth_992(string p_0)
	{
		if (p_0 != null && p_0.Length > 0)
		{
			int num;
			if (2u != 0)
			{
				num = 0;
			}
			int num2;
			if (3u != 0)
			{
				num2 = 0;
			}
			bool flag;
			if (6u != 0)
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
		throw new Exception();
	}

	public static bool mth_993(string p_0, string p_1)
	{
		_ = 6;
		if (5 == 0)
		{
		}
		_ = 6;
		if (1 == 0)
		{
		}
		return Regex.IsMatch(p_0, p_1);
	}

	public static bool mth_994(string p_0)
	{
		try
		{
			string text = p_0.Substring(0, 2);
			string text2 = default;
			if (0 == 0)
			{
				text2 = text;
			}
			bool result = text2 == "45" || text2 == "49";
			if (2u != 0)
			{
				return result;
			}
		}
		catch
		{
			goto IL_003a;
		}
		bool result2;
		return result2;
		IL_003a:
		return false;
	}

	public static bool mth_995(string p_0)
	{
		try
		{
			bool result = p_0.Substring(0, 2) == "99";
			if (8u != 0)
			{
				return result;
			}
		}
		catch
		{
			goto IL_001f;
		}
		bool result2;
		return result2;
		IL_001f:
		return false;
	}

	public static string mth_996(string p_0)
	{
		_ = 6;
		if (-1 == 0)
		{
		}
		if (p_0 != null)
		{
			_ = -1;
			if (1 == 0)
			{
			}
			if (p_0.Length != 0)
			{
				_ = 0;
				if (1 == 0)
				{
				}
				if (p_0.Length >= 6)
				{
					return "0" + p_0.Substring(0, 6);
				}
				return p_0.PadLeft(7, '0');
			}
		}
		return "0000000";
	}

	public static string mth_997(string p_0)
	{
		if (p_0 == null || p_0.Length == 0)
		{
			return string.Empty;
		}
		string text = p_0.Replace("-", string.Empty).Replace(" ", string.Empty);
		string text2 = default;
		if (0 == 0)
		{
			text2 = text;
		}
		if (text2.Length == 10)
		{
			return "978" + text2.Substring(0, 9);
		}
		return text2;
	}

	public static string mth_998(string p_0)
	{
		if (p_0 == null || p_0.Length == 0)
		{
			return string.Empty;
		}
		string text = p_0.Replace("-", string.Empty).Replace(" ", string.Empty);
		string text2;
		if (8u != 0)
		{
			text2 = text;
		}
		if (text2.Length == 8)
		{
			return "977" + text2.Substring(0, 7) + "00";
		}
		return text2;
	}

	public static string mth_999(string p_0)
	{
		if (p_0 == null || p_0.Length == 0)
		{
			return string.Empty;
		}
		string text = p_0.Replace("-", string.Empty).Replace(" ", string.Empty);
		string text2 = default;
		if (0 == 0)
		{
			text2 = text;
		}
		if (text2.Length == 10)
		{
			return "9790" + text2.Substring(1, 8);
		}
		return text2;
	}

	public static bool mth_1000(string p_0)
	{
		if (p_0 == null || p_0.Length == 0)
		{
			return false;
		}
		string text = p_0.Replace("-", string.Empty).Replace(" ", string.Empty);
		string text2;
		if (uint.MaxValue != 0)
		{
			text2 = text;
		}
		bool flag = Regex.IsMatch(text2, "(^\\d{9}[\\d|X]$)|(^978\\d{10}$)");
		bool flag2;
		if (uint.MaxValue != 0)
		{
			flag2 = flag;
		}
		if (flag2)
		{
			if (text2.Length == 10)
			{
				char c = mth_1001(text2.Substring(0, 9));
				char c2;
				if (6u != 0)
				{
					c2 = c;
				}
				flag2 = char.Parse(c2.ToString(CultureInfo.InvariantCulture)) == text2[9];
			}
			else
			{
				flag2 = char.Parse(T107.mth_435(text2.Substring(0, 12)).ToString(CultureInfo.InvariantCulture)) == text2[12];
			}
		}
		return flag2;
	}

	public static char mth_1001(string p_0)
	{
		if (p_0 != null && p_0.Length == 9)
		{
			int num;
			if (5u != 0)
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
				int num2 = num;
				char c = p_0[i];
				char c2;
				if (8u != 0)
				{
					c2 = c;
				}
				num = num2 + int.Parse(c2.ToString(CultureInfo.InvariantCulture)) * (10 - i);
			}
			int num3 = num % 11;
			return num3 switch
			{
				0 => '0',
				1 => 'X',
				_ => char.Parse((11 - num3).ToString(CultureInfo.InvariantCulture)),
			};
		}
		throw new ArgumentNullException();
	}

	public static bool mth_1002(string p_0)
	{
		if (p_0 == null || p_0.Length == 0)
		{
			return false;
		}
		string text = p_0.Replace("-", string.Empty).Replace(" ", string.Empty);
		string text2 = default;
		if (0 == 0)
		{
			text2 = text;
		}
		bool flag = Regex.IsMatch(text2, "^\\d{7}[\\d|X]$");
		bool flag2;
		if (true)
		{
			flag2 = flag;
		}
		if (flag2)
		{
			char c = mth_1003(text2.Substring(0, 7));
			char c2 = default;
			if (0 == 0)
			{
				c2 = c;
			}
			flag2 = char.Parse(c2.ToString(CultureInfo.InvariantCulture)) == text2[7];
		}
		return flag2;
	}

	public static char mth_1003(string p_0)
	{
		if (p_0 != null && p_0.Length == 7)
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
				int num2 = num;
				char c = p_0[i];
				char c2;
				if (4u != 0)
				{
					c2 = c;
				}
				num = num2 + int.Parse(c2.ToString(CultureInfo.InvariantCulture)) * (8 - i);
			}
			int num3 = num % 11;
			return num3 switch
			{
				0 => '0',
				1 => 'X',
				_ => char.Parse((11 - num3).ToString(CultureInfo.InvariantCulture)),
			};
		}
		throw new ArgumentNullException();
	}

	public static bool mth_1004(string p_0)
	{
		if (p_0 == null || p_0.Length == 0)
		{
			return false;
		}
		string text = p_0.Replace("-", string.Empty).Replace(" ", string.Empty);
		string text2;
		if (7u != 0)
		{
			text2 = text;
		}
		bool flag = Regex.IsMatch(text2, "^M\\d{9}$");
		bool flag2;
		if (true)
		{
			flag2 = flag;
		}
		if (flag2)
		{
			int num = mth_988("3" + text2.Substring(1, 8));
			int num2;
			if (3u != 0)
			{
				num2 = num;
			}
			flag2 = char.Parse(num2.ToString(CultureInfo.InvariantCulture)) == text2[9];
		}
		return flag2;
	}

	public void mth_1005()
	{
		if (5u != 0)
		{
			mth_956(null);
		}
		try
		{
			ref bool p_ = ref fld_1217;
			if (4u != 0)
			{

			}
			T127 t = new T127();
			T172 t2;
			if (uint.MaxValue != 0)
			{
				t2 = t;
			}
			double num = T110.mth_447(mth_703(), mth_743());
			if (true)
			{
				fld_1179 = num;
			}
			if (3u != 0)
			{
				fld_1181 = false;
			}
			if (5u != 0)
			{
				fld_1182 = false;
			}
			if (!string.IsNullOrEmpty(fld_1189))
			{
				string text = string.Format(fld_1189, fld_1068);
				if (2u != 0)
				{
					fld_1068 = text;
				}
			}
			if (!string.IsNullOrEmpty(fld_1190))
			{
				string text2 = string.Format(fld_1190, fld_1067);
				if (uint.MaxValue != 0)
				{
					fld_1067 = text2;
				}
			}
			Symbology symbology = mth_791();
			Symbology symbology2;
			if (2u != 0)
			{
				symbology2 = symbology;
			}
			switch (symbology2)
			{
			case Symbology.Codabar:
			{
				T83 t3 = new T83();
				if (8u != 0)
				{
					t2 = t3;
				}
				((T83)t2).mth_214(mth_783());
				((T83)t2).mth_216(mth_785());
				t2.mth_1204(mth_755());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			}
			case Symbology.Code11:
				t2 = new T103();
				t2.mth_1204(mth_755());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.Code128:
			case Symbology.SwissPostParcel:
			case Symbology.Isbt128:
			case Symbology.HibcLic128:
			case Symbology.HibcPas128:
			case Symbology.UspsPicCode128:
			case Symbology.AustraliaPostDomesticEParcelBarcode:
			case Symbology.DeutschePostBzl:
				t2 = new T3();
				if (mth_791() == Symbology.SwissPostParcel)
				{
					t2 = new T173();
				}
				else if (mth_791() == Symbology.UspsPicCode128)
				{
					t2 = new T175();
				}
				else if (mth_791() == Symbology.Isbt128)
				{
					t2 = new T168();
					((T168)t2).mth_1168(mth_875());
					t2.mth_1204(mth_755());
					((T168)t2).mth_7(mth_789());
				}
				else if (mth_791() == Symbology.HibcLic128)
				{
					t2 = new T190();
					((T190)t2).mth_1359(mth_877());
					((T190)t2).mth_7(mth_789());
				}
				else if (mth_791() == Symbology.HibcPas128)
				{
					t2 = new T167();
					((T167)t2).mth_1162(mth_877());
					((T167)t2).mth_7(mth_789());
				}
				else if (mth_791() == Symbology.AustraliaPostDomesticEParcelBarcode)
				{
					t2 = new T81();
				}
				else if (mth_791() == Symbology.DeutschePostBzl)
				{
					t2 = new T85();
				}
				else
				{
					t2.mth_1204(mth_755());
					((T3)t2).mth_7(mth_789());
				}
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				t2.mth_1190(mth_715());
				break;
			case Symbology.Code16k:
				t2 = new T156();
				((T156)t2).mth_1087(mth_793());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.Code39:
			case Symbology.HibcLic39:
			case Symbology.HibcPas39:
			case Symbology.DanishPostal39:
			case Symbology.FrenchPostal39AR:
				t2 = new T127();
				if (mth_791() == Symbology.HibcLic39)
				{
					t2 = new T209();
					((T209)t2).mth_1423(mth_877());
					t2.mth_1204(p_0: false);
					((T209)t2).mth_532(p_0: true);
				}
				else if (mth_791() == Symbology.HibcPas39)
				{
					t2 = new T147();
					((T147)t2).mth_683(mth_877());
					t2.mth_1204(p_0: false);
					((T147)t2).mth_532(p_0: true);
				}
				else if (mth_791() == Symbology.DanishPostal39)
				{
					t2 = new T129();
				}
				else if (mth_791() == Symbology.FrenchPostal39AR)
				{
					t2 = new T162();
				}
				else
				{
					t2.mth_1204(mth_755());
					((T127)t2).mth_532(mth_795());
				}
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				break;
			case Symbology.Code93:
				t2 = new T200();
				t2.mth_1204(mth_755());
				((T200)t2).mth_1392(mth_795());
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				break;
			case Symbology.DataMatrix:
			case Symbology.Semacode:
				t2 = new T105();
				((T105)t2).mth_366((mth_791() == Symbology.Semacode) ? DataMatrixEncoding.fld_1703 : mth_807());
				((T105)t2).mth_364(mth_805());
				((T105)t2).mth_362(T110.mth_447(mth_703(), mth_799()));
				((T105)t2).mth_368(mth_803());
				((T105)t2).mth_372(mth_911());
				((T105)t2).mth_370(mth_909());
				((T105)t2).mth_374(mth_913());
				((T105)t2).mth_376(mth_925());
				((T105)t2).fld_886 = mth_985();
				t2.mth_1190(mth_715());
				break;
			case Symbology.Ean13:
			case Symbology.Isbn:
			case Symbology.Jan13:
			case Symbology.Ean99:
			case Symbology.Issn:
			case Symbology.Ismn:
			case Symbology.Ean13CCA:
			case Symbology.Ean13CCB:
				t2 = new T160();
				t2.mth_1204(mth_755());
				((T160)t2).mth_420(mth_809());
				((T160)t2).mth_424(T110.mth_447(mth_703(), mth_813()));
				((T160)t2).mth_422(T110.mth_447(mth_703(), mth_811()));
				((T160)t2).mth_426(mth_815());
				((T160)t2).mth_430(mth_929());
				((T160)t2).mth_434(mth_969());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_791() == Symbology.Jan13 && !mth_994(mth_715()))
				{
					throw new BarcodeException(11000);
				}
				if (mth_791() == Symbology.Ean99 && !mth_995(mth_715()))
				{
					throw new BarcodeException(11000);
				}
				if (mth_791() == Symbology.Isbn)
				{
					t2.mth_1190(mth_997(mth_715()));
				}
				else if (mth_791() == Symbology.Issn)
				{
					t2.mth_1190(mth_998(mth_715()));
				}
				else if (mth_791() == Symbology.Ismn)
				{
					t2.mth_1190(mth_999(mth_715()));
				}
				else
				{
					t2.mth_1190(mth_715());
				}
				((T160)t2).mth_428(mth_837());
				if (mth_791() == Symbology.Ean13CCA)
				{
					((T160)t2).fld_1266 = 1;
				}
				else if (mth_791() == Symbology.Ean13CCB)
				{
					((T160)t2).fld_1266 = 2;
				}
				fld_1181 = true;
				break;
			case Symbology.Ean8:
			case Symbology.EanVelocity:
			case Symbology.Jan8:
			case Symbology.Ean8CCA:
			case Symbology.Ean8CCB:
				t2 = new T131();
				t2.mth_1204(mth_755());
				((T131)t2).mth_420(mth_809());
				((T131)t2).mth_424(T110.mth_447(mth_703(), mth_813()));
				((T131)t2).mth_422(T110.mth_447(mth_703(), mth_811()));
				((T131)t2).mth_426(mth_815());
				((T131)t2).mth_430(mth_929());
				((T131)t2).mth_434(mth_969());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_791() == Symbology.Jan8 && !mth_994(mth_715()))
				{
					throw new BarcodeException(11000);
				}
				if (mth_791() == Symbology.EanVelocity)
				{
					t2.mth_1190(mth_996(mth_715()));
				}
				else
				{
					t2.mth_1190(mth_715());
				}
				((T131)t2).mth_428(mth_837());
				if (mth_791() == Symbology.Ean8CCA)
				{
					((T131)t2).fld_970 = 1;
				}
				else if (mth_791() == Symbology.Ean8CCB)
				{
					((T131)t2).fld_970 = 2;
				}
				fld_1181 = true;
				break;
			case Symbology.Industrial2of5:
				t2 = new T179();
				t2.mth_1204(mth_755());
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				t2.mth_1190(mth_715());
				break;
			case Symbology.Matrix2of5:
				t2 = new T212();
				t2.mth_1204(mth_755());
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				t2.mth_1190(mth_715());
				break;
			case Symbology.Interleaved2of5:
			case Symbology.DeutschePostLeitcode:
			case Symbology.DeutschePostIdentcode:
			case Symbology.UspsTrayLabel:
			case Symbology.UspsSackLabel:
			case Symbology.Opc:
			case Symbology.Itf14:
			case Symbology.ItalianPost25:
			case Symbology.Dun14Itf:
				t2 = new T15();
				if (mth_791() == Symbology.DeutschePostIdentcode)
				{
					t2 = new T93();
				}
				if (mth_791() == Symbology.DeutschePostLeitcode)
				{
					t2 = new T117();
				}
				if (mth_791() == Symbology.Itf14 || mth_791() == Symbology.Dun14Itf)
				{
					t2 = new T211();
					((T211)t2).mth_1437(mth_949());
					((T211)t2).mth_1439(mth_951());
				}
				if (mth_791() == Symbology.Opc)
				{
					t2 = new T194();
				}
				if (mth_791() == Symbology.ItalianPost25)
				{
					t2 = new T192();
				}
				if (mth_791() == Symbology.UspsSackLabel || mth_791() == Symbology.UspsTrayLabel)
				{
					t2.mth_1204(p_0: false);
				}
				else if (mth_791() == Symbology.DeutschePostIdentcode || mth_791() == Symbology.DeutschePostLeitcode || mth_791() == Symbology.Itf14)
				{
					t2.mth_1204(p_0: true);
				}
				else
				{
					t2.mth_1204(mth_755());
				}
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				if (mth_791() == Symbology.UspsSackLabel && !mth_993(mth_715(), "^\\d{8}$"))
				{
					throw new BarcodeException(11000);
				}
				if (mth_791() == Symbology.UspsTrayLabel && !mth_993(mth_715(), "^\\d{10}$"))
				{
					throw new BarcodeException(11000);
				}
				t2.mth_1190(mth_715());
				break;
			case Symbology.Msi:
				t2 = new T121();
				t2.mth_1204(mth_755());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				((T121)t2).mth_504(mth_711());
				break;
			case Symbology.Pdf417:
			case Symbology.CompactPdf417:
			case Symbology.MacroPdf417:
				t2 = new T154();
				((T154)t2).mth_1029(mth_825());
				((T154)t2).mth_1027(mth_823());
				((T154)t2).mth_1023(mth_819());
				((T154)t2).mth_1025(mth_821());
				((T154)t2).mth_1031(mth_827());
				if (mth_791() == Symbology.CompactPdf417)
				{
					((T154)t2).mth_1031(p_0: true);
				}
				if (mth_791() == Symbology.MacroPdf417)
				{
					((T154)t2).mth_1038(mth_867());
					((T154)t2).mth_1036(mth_865());
					((T154)t2).mth_1040(mth_869());
				}
				((T154)t2).mth_1034(mth_871());
				((T154)t2).mth_1021(mth_907());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.MicroPdf417:
				t2 = new T125();
				((T125)t2).mth_523(mth_873());
				((T125)t2).mth_1029(mth_825());
				((T125)t2).mth_1038(mth_867());
				((T125)t2).mth_1036(mth_865());
				((T125)t2).mth_1040(mth_869());
				((T125)t2).mth_1021(mth_907());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.Planet:
			case Symbology.Postnet:
				t2 = new T100();
				if (mth_791() == Symbology.Planet)
				{
					t2 = new T153();
				}
				t2.mth_1204(mth_755());
				((T100)t2).mth_1206(T110.mth_447(mth_703(), mth_765()));
				((T100)t2).mth_1208(T110.mth_447(mth_703(), mth_767()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1196(mth_729());
				t2.mth_1190(mth_715());
				break;
			case Symbology.UpcA:
			case Symbology.UpcACCA:
			case Symbology.UpcACCB:
				t2 = new T82();
				t2.mth_1204(mth_755());
				((T82)t2).mth_420(mth_809());
				((T82)t2).mth_424(T110.mth_447(mth_703(), mth_813()));
				((T82)t2).mth_422(T110.mth_447(mth_703(), mth_811()));
				((T82)t2).mth_426(mth_815());
				((T82)t2).mth_430(mth_929());
				((T82)t2).mth_434(mth_969());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				((T82)t2).mth_428(mth_837());
				if (mth_791() == Symbology.UpcACCA)
				{
					((T82)t2).fld_787 = 1;
				}
				else if (mth_791() == Symbology.UpcACCB)
				{
					((T82)t2).fld_787 = 2;
				}
				fld_1181 = true;
				break;
			case Symbology.UpcE:
			case Symbology.UpcECCA:
			case Symbology.UpcECCB:
				t2 = new T102();
				t2.mth_1204(mth_755());
				((T102)t2).mth_420(mth_809());
				((T102)t2).mth_424(T110.mth_447(mth_703(), mth_813()));
				((T102)t2).mth_422(T110.mth_447(mth_703(), mth_811()));
				((T102)t2).mth_426(mth_815());
				((T102)t2).mth_348(mth_817());
				((T102)t2).mth_430(mth_929());
				((T102)t2).mth_434(mth_969());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				((T102)t2).mth_428(mth_837());
				if (mth_791() == Symbology.UpcECCA)
				{
					((T102)t2).fld_854 = 1;
				}
				else if (mth_791() == Symbology.UpcECCB)
				{
					((T102)t2).fld_854 = 2;
				}
				fld_1181 = true;
				break;
			case Symbology.UccEan128:
			case Symbology.Sscc18:
			case Symbology.Scc14:
			case Symbology.UspsPicUccEan128:
			case Symbology.FedExGround96:
			case Symbology.VicsBol:
			case Symbology.VicsScacPro:
			case Symbology.GS1128:
			case Symbology.UspsIntelligentMailContainerBarcode:
			case Symbology.UccEan128CCA:
			case Symbology.UccEan128CCB:
			case Symbology.UccEan128CCC:
			case Symbology.GS1128CCA:
			case Symbology.GS1128CCB:
			case Symbology.GS1128CCC:
			case Symbology.Ean14:
			case Symbology.Dun14Ean:
			case Symbology.UspsIntelligentMailPackageBarcode:
				t2 = new T11();
				if (mth_791() == Symbology.FedExGround96)
				{
					t2 = new T89();
				}
				else if (mth_791() == Symbology.UspsPicUccEan128 || mth_791() == Symbology.UspsIntelligentMailPackageBarcode)
				{
					t2 = new T199();
				}
				else if (mth_791() == Symbology.VicsBol)
				{
					t2 = new T6();
				}
				else if (mth_791() == Symbology.VicsScacPro)
				{
					t2 = new T84();
				}
				else if (mth_791() == Symbology.UspsIntelligentMailContainerBarcode)
				{
					t2 = new T126();
				}
				t2.mth_1204(mth_755());
				if (mth_791() == Symbology.UccEan128CCA || mth_791() == Symbology.UccEan128CCB || mth_791() == Symbology.UccEan128CCC || mth_791() == Symbology.GS1128CCA || mth_791() == Symbology.GS1128CCB || mth_791() == Symbology.GS1128CCC)
				{
					mth_780(0.0);
				}
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				if (mth_791() == Symbology.Sscc18)
				{
					if (!mth_993(mth_715(), "^00\\d{17}$"))
					{
						throw new BarcodeException(11000);
					}
					t2.mth_1190(mth_715() + mth_988(mth_715()));
				}
				else if (mth_791() == Symbology.Scc14 || mth_791() == Symbology.Ean14 || mth_791() == Symbology.Dun14Ean)
				{
					if (!mth_993(mth_715(), "^01\\d{13}$"))
					{
						throw new BarcodeException(11000);
					}
					t2.mth_1190(mth_715() + mth_988(mth_715().Substring(2)));
				}
				else
				{
					t2.mth_1190(mth_715());
				}
				if (mth_791() == Symbology.UccEan128CCA || mth_791() == Symbology.GS1128CCA)
				{
					((T11)t2).fld_47 = 1;
				}
				else if (mth_791() == Symbology.UccEan128CCB || mth_791() == Symbology.GS1128CCB)
				{
					((T11)t2).fld_47 = 2;
				}
				else if (mth_791() == Symbology.UccEan128CCC || mth_791() == Symbology.GS1128CCC)
				{
					((T11)t2).fld_47 = 3;
				}
				((T11)t2).mth_72(mth_969());
				break;
			case Symbology.UspsOneCode4CB:
			case Symbology.UspsIntelligentMail:
				t2 = new T4();
				((T4)t2).mth_1220(T110.mth_447(mth_703(), mth_833()));
				((T4)t2).mth_1216(T110.mth_447(mth_703(), mth_829()));
				((T4)t2).mth_1218(T110.mth_447(mth_703(), mth_831()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.RoyalMail:
			case Symbology.RoyalTpgPostKix:
			case Symbology.SingaporePost:
				t2 = new T124();
				((T124)t2).mth_1220(T110.mth_447(mth_703(), mth_833()));
				((T124)t2).mth_1216(T110.mth_447(mth_703(), mth_829()));
				((T124)t2).mth_1218(T110.mth_447(mth_703(), mth_831()));
				if (mth_791() == Symbology.RoyalTpgPostKix)
				{
					((T124)t2).mth_517(p_0: false);
					t2.mth_1204(p_0: false);
				}
				else
				{
					((T124)t2).mth_517(mth_835());
					t2.mth_1204(mth_755());
				}
				t2.mth_1190(mth_715());
				break;
			case Symbology.AustraliaPost:
				t2 = new T196();
				((T196)t2).mth_1220(T110.mth_447(mth_703(), mth_833()));
				((T196)t2).mth_1216(T110.mth_447(mth_703(), mth_829()));
				((T196)t2).mth_1218(T110.mth_447(mth_703(), mth_831()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.Pzn:
				t2 = new T2();
				t2.mth_1204(mth_755());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.NumlyNumber:
				t2 = new T170();
				((T170)t2).mth_532(p_0: false);
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.QRCode:
				t2 = new T189();
				((T189)t2).mth_592(mth_839());
				((T189)t2).mth_1340(mth_843());
				((T189)t2).mth_594(mth_841());
				((T189)t2).mth_590(T110.mth_447(mth_703(), mth_801()));
				((T189)t2).mth_588(mth_845());
				((T189)t2).mth_596(mth_921());
				t2.mth_1190(mth_715());
				break;
			case Symbology.UspsFim:
				t2 = new T109();
				((T109)t2).mth_444(mth_847());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				break;
			case Symbology.UspsHorizontalBars:
				t2 = new T155();
				((T155)t2).mth_1084(mth_849());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				break;
			case Symbology.Telepen:
				t2 = new T197();
				t2.mth_1204(mth_755());
				((T197)t2).mth_1381(mth_851());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.Pharmacode:
				t2 = new T80();
				t2.mth_1204(mth_755());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				((T80)t2).mth_197(T110.mth_447(mth_703(), mth_855()));
				((T80)t2).mth_195(T110.mth_447(mth_703(), mth_853()));
				((T80)t2).mth_199(T110.mth_447(mth_703(), mth_857()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.Code32:
				t2 = new T176();
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1196(mth_729());
				t2.mth_1190(mth_715());
				break;
			case Symbology.AztecCode:
				t2 = new T101();
				((T101)t2).mth_312(mth_859());
				((T101)t2).mth_310(mth_861());
				((T101)t2).mth_314(mth_863());
				((T101)t2).mth_308(T110.mth_447(mth_703(), mth_797()));
				((T101)t2).mth_316(mth_709());
				((T101)t2).mth_318(mth_923());
				t2.mth_1190(mth_715());
				break;
			case Symbology.EanUpcAddOn2:
			case Symbology.EanUpcAddOn5:
				t2 = new T204((mth_791() == Symbology.EanUpcAddOn2) ? 2 : 5);
				((T204)t2).mth_430(mth_929());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.GS1DataBarOmnidirectional:
			case Symbology.GS1DataBar14:
			case Symbology.Rss14:
			case Symbology.GS1DataBarTruncated:
			case Symbology.GS1DataBar14Truncated:
			case Symbology.Rss14Truncated:
			case Symbology.GS1DataBarOmnidirectionalCCA:
			case Symbology.GS1DataBar14CCA:
			case Symbology.Rss14CCA:
			case Symbology.GS1DataBarOmnidirectionalCCB:
			case Symbology.GS1DataBar14CCB:
			case Symbology.Rss14CCB:
			case Symbology.GS1DataBarTruncatedCCA:
			case Symbology.GS1DataBar14TruncatedCCA:
			case Symbology.Rss14TruncatedCCA:
			case Symbology.GS1DataBarTruncatedCCB:
			case Symbology.GS1DataBar14TruncatedCCB:
			case Symbology.Rss14TruncatedCCB:
				t2 = new T133();
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1196(mth_729());
				t2.mth_1190(mth_715());
				if (mth_791() == Symbology.GS1DataBar14CCA || mth_791() == Symbology.GS1DataBarOmnidirectionalCCA || mth_791() == Symbology.Rss14CCA || mth_791() == Symbology.GS1DataBarTruncatedCCA || mth_791() == Symbology.GS1DataBar14TruncatedCCA || mth_791() == Symbology.Rss14TruncatedCCA)
				{
					((T133)t2).fld_994 = 1;
				}
				else if (mth_791() == Symbology.GS1DataBar14CCB || mth_791() == Symbology.GS1DataBarOmnidirectionalCCB || mth_791() == Symbology.Rss14CCB || mth_791() == Symbology.GS1DataBarTruncatedCCB || mth_791() == Symbology.GS1DataBar14TruncatedCCB || mth_791() == Symbology.Rss14TruncatedCCB)
				{
					((T133)t2).fld_994 = 2;
				}
				((T133)t2).mth_569(mth_969());
				break;
			case Symbology.GS1DataBarStacked:
			case Symbology.GS1DataBar14Stacked:
			case Symbology.Rss14Stacked:
			case Symbology.GS1DataBarStackedCCA:
			case Symbology.GS1DataBar14StackedCCA:
			case Symbology.Rss14StackedCCA:
			case Symbology.GS1DataBarStackedCCB:
			case Symbology.GS1DataBar14StackedCCB:
			case Symbology.Rss14StackedCCB:
				t2 = new T91();
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1196(mth_729());
				t2.mth_1190(mth_715());
				if (mth_791() == Symbology.GS1DataBarStackedCCA || mth_791() == Symbology.GS1DataBar14StackedCCA || mth_791() == Symbology.Rss14StackedCCA)
				{
					((T91)t2).fld_994 = 1;
				}
				else if (mth_791() == Symbology.GS1DataBarStackedCCB || mth_791() == Symbology.GS1DataBar14StackedCCB || mth_791() == Symbology.Rss14StackedCCB)
				{
					((T91)t2).fld_994 = 2;
				}
				((T91)t2).mth_569(mth_969());
				break;
			case Symbology.GS1DataBarStackedOmnidirectional:
			case Symbology.GS1DataBar14StackedOmnidirectional:
			case Symbology.Rss14StackedOmnidirectional:
			case Symbology.GS1DataBarStackedOmnidirectionalCCA:
			case Symbology.GS1DataBar14StackedOmnidirectionalCCA:
			case Symbology.Rss14StackedOmnidirectionalCCA:
			case Symbology.GS1DataBarStackedOmnidirectionalCCB:
			case Symbology.GS1DataBar14StackedOmnidirectionalCCB:
			case Symbology.Rss14StackedOmnidirectionalCCB:
				t2 = new T111();
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1196(mth_729());
				t2.mth_1190(mth_715());
				if (mth_791() == Symbology.GS1DataBarStackedOmnidirectionalCCA || mth_791() == Symbology.GS1DataBar14StackedOmnidirectionalCCA || mth_791() == Symbology.Rss14StackedOmnidirectionalCCA)
				{
					((T111)t2).fld_994 = 1;
				}
				else if (mth_791() == Symbology.GS1DataBarStackedOmnidirectionalCCB || mth_791() == Symbology.GS1DataBar14StackedOmnidirectionalCCB || mth_791() == Symbology.Rss14StackedOmnidirectionalCCB)
				{
					((T111)t2).fld_994 = 2;
				}
				((T111)t2).mth_569(mth_969());
				break;
			case Symbology.GS1DataBarLimited:
			case Symbology.RssLimited:
			case Symbology.GS1DataBarLimitedCCA:
			case Symbology.RssLimitedCCA:
			case Symbology.GS1DataBarLimitedCCB:
			case Symbology.RssLimitedCCB:
				t2 = new T13();
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1196(mth_729());
				t2.mth_1190(mth_715());
				if (mth_791() == Symbology.GS1DataBarLimitedCCA || mth_791() == Symbology.RssLimitedCCA)
				{
					((T13)t2).fld_994 = 1;
				}
				else if (mth_791() == Symbology.GS1DataBarLimitedCCB || mth_791() == Symbology.RssLimitedCCB)
				{
					((T13)t2).fld_994 = 2;
				}
				((T13)t2).mth_569(mth_969());
				break;
			case Symbology.GS1DataBarExpanded:
			case Symbology.RssExpanded:
			case Symbology.GS1DataBarExpandedCCA:
			case Symbology.RssExpandedCCA:
			case Symbology.GS1DataBarExpandedCCB:
			case Symbology.RssExpandedCCB:
				t2 = new T185();
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1196(mth_729());
				t2.mth_1190(mth_715());
				if (mth_791() == Symbology.GS1DataBarExpandedCCA || mth_791() == Symbology.RssExpandedCCA)
				{
					((T185)t2).fld_994 = 1;
				}
				else if (mth_791() == Symbology.GS1DataBarExpandedCCB || mth_791() == Symbology.RssExpandedCCB)
				{
					((T185)t2).fld_994 = 2;
				}
				((T185)t2).mth_569(mth_969());
				break;
			case Symbology.GS1DataBarExpandedStacked:
			case Symbology.RssExpandedStacked:
			case Symbology.GS1DataBarExpandedStackedCCA:
			case Symbology.RssExpandedStackedCCA:
			case Symbology.GS1DataBarExpandedStackedCCB:
			case Symbology.RssExpandedStackedCCB:
				t2 = new T206();
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1196(mth_729());
				t2.mth_1190(mth_715());
				((T206)t2).mth_1412(mth_895());
				if (mth_791() == Symbology.GS1DataBarExpandedStackedCCA || mth_791() == Symbology.RssExpandedStackedCCA)
				{
					((T206)t2).fld_994 = 1;
				}
				else if (mth_791() == Symbology.GS1DataBarExpandedStackedCCB || mth_791() == Symbology.RssExpandedStackedCCB)
				{
					((T206)t2).fld_994 = 2;
				}
				((T206)t2).mth_569(mth_969());
				break;
			case Symbology.MaxiCode:
				t2 = new T19((int)fld_1167);
				t2.mth_1190(mth_715());
				((T19)t2).mth_164(mth_899());
				((T19)t2).mth_168(mth_903());
				((T19)t2).mth_166(mth_901());
				break;
			case Symbology.MicroQRCode:
				t2 = new T97();
				((T97)t2).mth_592(mth_839());
				((T97)t2).mth_283(mth_905());
				((T97)t2).mth_594(mth_841());
				((T97)t2).mth_590(T110.mth_447(mth_703(), mth_801()));
				((T97)t2).mth_588(mth_845());
				((T97)t2).mth_596(mth_921());
				t2.mth_1190(mth_715());
				break;
			case Symbology.IATA2of5:
				t2 = new T95();
				t2.mth_1204(mth_755());
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				t2.mth_1190(mth_715());
				break;
			case Symbology.KodakPatchCode:
				t2 = new T96();
				t2.mth_1190(mth_715());
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				break;
			case Symbology.GS1DataMatrix:
				t2 = new T164();
				((T164)t2).mth_366(mth_807());
				((T164)t2).mth_364(mth_805());
				((T164)t2).mth_362(T110.mth_447(mth_703(), mth_799()));
				((T164)t2).mth_372(mth_911());
				((T164)t2).mth_370(mth_909());
				((T164)t2).mth_374(mth_913());
				((T164)t2).mth_376(mth_925());
				((T164)t2).mth_1155(mth_969());
				((T164)t2).fld_886 = mth_985();
				t2.mth_1190(mth_715());
				break;
			case Symbology.MICRE13B:
				t2 = new T169();
				try
				{
					string[] array = fld_1175.Split(',');
					List<double> list = new List<double>();
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(T110.mth_447(mth_703(), Convert.ToDouble(array[i], CultureInfo.InvariantCulture)));
					}
					((T169)t2).mth_1173(list.ToArray());
				}
				catch
				{
				}
				try
				{
					string[] array2 = fld_1177.Split(',');
					List<double> list2 = new List<double>();
					for (int j = 0; j < array2.Length; j++)
					{
						list2.Add(T110.mth_447(mth_703(), Convert.ToDouble(array2[j], CultureInfo.InvariantCulture)));
					}
					((T169)t2).mth_1175(list2.ToArray());
				}
				catch
				{
				}
				t2.mth_1192(T110.mth_447(mth_703(), mth_917()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.GS1QRCode:
				t2 = new T208();
				((T208)t2).mth_592(mth_839());
				((T208)t2).mth_1340(mth_843());
				((T208)t2).mth_594(mth_841());
				((T208)t2).mth_590(T110.mth_447(mth_703(), mth_801()));
				((T208)t2).mth_588(mth_845());
				((T208)t2).mth_1420(mth_969());
				t2.mth_1190(mth_715());
				break;
			case Symbology.Ppn:
			case Symbology.IFAsecurPharm:
				t2 = new T213();
				((T213)t2).mth_366(mth_807());
				((T213)t2).mth_364(mth_805());
				((T213)t2).mth_362(T110.mth_447(mth_703(), mth_799()));
				((T213)t2).mth_372(mth_911());
				((T213)t2).mth_370(mth_909());
				((T213)t2).mth_374(mth_913());
				((T213)t2).mth_376(mth_925());
				((T213)t2).fld_886 = mth_985();
				t2.mth_1190(mth_715());
				break;
			case Symbology.DhlAwb:
				t2 = new T7();
				t2.mth_1204(p_0: true);
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				break;
			case Symbology.HibcLicDataMatrix:
				t2 = new T94();
				((T94)t2).mth_366(mth_807());
				((T94)t2).mth_364(mth_805());
				((T94)t2).mth_362(T110.mth_447(mth_703(), mth_799()));
				((T94)t2).mth_372(mth_911());
				((T94)t2).mth_370(mth_909());
				((T94)t2).mth_374(mth_913());
				((T94)t2).mth_376(mth_925());
				((T94)t2).mth_368(mth_803());
				((T94)t2).mth_274(mth_935());
				((T94)t2).mth_272(mth_877());
				((T94)t2).fld_886 = mth_985();
				t2.mth_1190(mth_715());
				break;
			case Symbology.HibcLicQRCode:
				t2 = new T118();
				((T118)t2).mth_592(mth_839());
				((T118)t2).mth_1340(mth_843());
				((T118)t2).mth_594(mth_841());
				((T118)t2).mth_590(T110.mth_447(mth_703(), mth_801()));
				((T118)t2).mth_588(mth_845());
				((T118)t2).mth_596(mth_803());
				((T118)t2).mth_481(mth_935());
				((T118)t2).mth_479(mth_877());
				t2.mth_1190(mth_715());
				break;
			case Symbology.HibcLicAztecCode:
				t2 = new T16();
				((T16)t2).mth_312(mth_859());
				((T16)t2).mth_310(mth_861());
				((T16)t2).mth_308(T110.mth_447(mth_703(), mth_797()));
				((T16)t2).mth_316(mth_709());
				((T16)t2).mth_318(mth_923());
				((T16)t2).mth_150(mth_935());
				((T16)t2).mth_148(mth_877());
				t2.mth_1190(mth_715());
				break;
			case Symbology.HibcPasDataMatrix:
				t2 = new T210();
				((T210)t2).mth_366(mth_807());
				((T210)t2).mth_364(mth_805());
				((T210)t2).mth_362(T110.mth_447(mth_703(), mth_799()));
				((T210)t2).mth_372(mth_911());
				((T210)t2).mth_370(mth_909());
				((T210)t2).mth_374(mth_913());
				((T210)t2).mth_376(mth_925());
				((T210)t2).mth_368(mth_803());
				((T210)t2).mth_1430(mth_935());
				((T210)t2).mth_1428(mth_877());
				((T210)t2).fld_886 = mth_985();
				t2.mth_1190(mth_715());
				break;
			case Symbology.HibcPasQRCode:
				t2 = new T17();
				((T17)t2).mth_592(mth_839());
				((T17)t2).mth_1340(mth_843());
				((T17)t2).mth_594(mth_841());
				((T17)t2).mth_590(T110.mth_447(mth_703(), mth_801()));
				((T17)t2).mth_588(mth_845());
				((T17)t2).mth_596(mth_803());
				((T17)t2).mth_157(mth_935());
				((T17)t2).mth_155(mth_877());
				t2.mth_1190(mth_715());
				break;
			case Symbology.HibcPasAztecCode:
				t2 = new T191();
				((T191)t2).mth_312(mth_859());
				((T191)t2).mth_310(mth_861());
				((T191)t2).mth_308(T110.mth_447(mth_703(), mth_797()));
				((T191)t2).mth_316(mth_709());
				((T191)t2).mth_318(mth_923());
				((T191)t2).mth_1366(mth_935());
				((T191)t2).mth_1364(mth_877());
				t2.mth_1190(mth_715());
				break;
			case Symbology.Isbt128DataMatrix:
				t2 = new T148();
				((T148)t2).mth_366(mth_807());
				((T148)t2).mth_364(mth_805());
				((T148)t2).mth_362(T110.mth_447(mth_703(), mth_799()));
				((T148)t2).mth_372(mth_911());
				((T148)t2).mth_370(mth_909());
				((T148)t2).mth_374(mth_913());
				((T148)t2).mth_376(mth_925());
				((T148)t2).mth_368(mth_803());
				((T148)t2).mth_688(mth_875());
				((T148)t2).fld_886 = mth_985();
				t2.mth_1190(mth_715());
				break;
			case Symbology.DeutschePostResponsePlusPostMatrix:
				t2 = new T158();
				((T158)t2).mth_366(mth_807());
				((T158)t2).mth_364(mth_805());
				((T158)t2).mth_362(T110.mth_447(mth_703(), mth_799()));
				((T158)t2).mth_372(mth_911());
				((T158)t2).mth_370(mth_909());
				((T158)t2).mth_374(mth_913());
				((T158)t2).mth_376(mth_925());
				((T158)t2).mth_368(mth_803());
				((T158)t2).fld_886 = mth_985();
				t2.mth_1190(mth_715());
				break;
			case Symbology.HanXinCode:
				t2 = new T146();
				((T146)t2).mth_640(mth_939());
				((T146)t2).mth_642(mth_943());
				((T146)t2).mth_644(mth_941());
				((T146)t2).mth_638(T110.mth_447(mth_703(), mth_947()));
				((T146)t2).mth_636(mth_945());
				((T146)t2).mth_646(mth_937());
				t2.mth_1190(mth_715());
				break;
			case Symbology.JapanPost:
				t2 = new T18();
				((T18)t2).mth_1220(T110.mth_447(mth_703(), mth_833()));
				((T18)t2).mth_1216(T110.mth_447(mth_703(), mth_829()));
				((T18)t2).mth_1218(T110.mth_447(mth_703(), mth_831()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.KoreaPost:
				t2 = new T120();
				t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				t2.mth_1190(mth_715());
				break;
			case Symbology.DataLogic2of5:
				t2 = new T202();
				if (mth_777() != BearerBarStyle.fld_1682 && mth_779() > 0.0)
				{
					fld_1182 = true;
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()) + T110.mth_447(mth_703(), 2.0 * mth_779()));
				}
				else
				{
					t2.mth_1192(T110.mth_447(mth_703(), mth_725()));
				}
				t2.mth_1196(mth_729());
				t2.mth_1194(T110.mth_447(mth_703(), mth_727()));
				if (mth_777() == BearerBarStyle.fld_1683 && mth_779() > 0.0)
				{
					fld_1179 = T110.mth_447(mth_703(), mth_743()) + T110.mth_447(mth_703(), mth_779());
				}
				t2.mth_1190(mth_715());
				break;
			case Symbology.MailmarkCMDM:
				t2 = new T193();
				((T193)t2).mth_364(mth_805());
				((T193)t2).mth_362(T110.mth_447(mth_703(), mth_799()));
				((T193)t2).fld_886 = mth_985();
				t2.mth_1190(mth_715());
				break;
			case Symbology.Mailmark4StateC:
			case Symbology.Mailmark4StateL:
				t2 = new T149();
				((T149)t2).mth_1220(T110.mth_447(mth_703(), mth_833()));
				((T149)t2).mth_1216(T110.mth_447(mth_703(), mth_829()));
				((T149)t2).mth_1218(T110.mth_447(mth_703(), mth_831()));
				((T149)t2).mth_693(mth_791() == Symbology.Mailmark4StateL);
				t2.mth_1190(mth_715());
				break;
			case Symbology.DotCode:
				t2 = new T9();
				((T9)t2).mth_30(T110.mth_447(mth_703(), mth_977()));
				((T9)t2).mth_32(mth_975());
				((T9)t2).mth_34(mth_973());
				((T9)t2).mth_36(mth_971());
				((T9)t2).mth_38(mth_979());
				((T9)t2).mth_40(mth_969());
				t2.mth_1190(mth_715());
				break;
			}
			t2.mth_1202(mth_745());
			t2.mth_1200(mth_775());
			t2.mth_1198(mth_787());
			t2.mth_1210(mth_769());
			t2.mth_1212(T110.mth_447(mth_703(), mth_771()));
			t2.mth_1222(T110.mth_447(mth_703(), mth_707()));
			t2.mth_1226();
			mth_700(t2.mth_1224());
			fld_1180 = t2.mth_1185();
			mth_956(t2.mth_1225());
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}


}
