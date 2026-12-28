using System.Text.RegularExpressions;

internal class T199 : T11
{
	private static string fld_1401;

	public T199()
	{
		_ = -1;
		if (4 == 0)
		{
		}
	}

	static T199()
	{
		if (4u != 0)
		{
			fld_1401 = "^((420\\d{5}(91|92|93|94|95)(\\d{19}|\\d{20}))|(420\\d{9}(92|93|94|95)(\\d{19}|\\d{20}))|(420\\d{5}(92|93)(\\d{23}|\\d{24}))|((91|92|93|94|95)(\\d{19}|\\d{20}))|((92|93)(\\d{23}|\\d{24})))$";
		}
	}

	public override bool mth_19(string p_0)
	{
		_ = 5;
		if (-1 == 0)
		{
		}
		return Regex.IsMatch(p_0, fld_1401);
	}

	protected override void mth_74()
	{
		int length = mth_1189().Length;
		int num;
		if (true)
		{
			num = length;
		}
		bool flag;
		if (3u != 0)
		{
			flag = false;
		}
		if ((mth_1189().StartsWith("91") || mth_1189().StartsWith("92") || mth_1189().StartsWith("93") || mth_1189().StartsWith("94") || mth_1189().StartsWith("95")) && (num == 21 || num == 25))
		{
			string text = mth_1189();
			int num2 = T172.mth_1242(mth_1189());
			int num3;
			if (5u != 0)
			{
				num3 = num2;
			}
			string p_ = text + num3;
			if (0 == 0)
			{
				base.mth_1190(p_);
			}
		}
		else if (mth_1189().StartsWith("420"))
		{
			switch (num)
			{
			case 29:
			{
				string text8 = mth_1189().Substring(0, 8);
				string text9 = mth_1189().Substring(8);
				int num5 = T172.mth_1242(mth_1189().Substring(8));
				int num3;
				if (6u != 0)
				{
					num3 = num5;
				}
				string p_3 = text8 + "È" + text9 + num3;
				if (5u != 0)
				{
					base.mth_1190(p_3);
				}
				break;
			}
			case 33:
			{
				string text2 = mth_1189().Substring(8, 2);
				string text3;
				if (3u != 0)
				{
					text3 = text2;
				}
				string text4 = mth_1189().Substring(12, 2);
				string text5;
				if (5u != 0)
				{
					text5 = text4;
				}
				if (text3 != "92" && text3 != "93")
				{
					string text6 = mth_1189().Substring(0, 12);
					string text7 = mth_1189().Substring(12);
					int num4 = T172.mth_1242(mth_1189().Substring(12));
					int num3;
					if (7u != 0)
					{
						num3 = num4;
					}
					string p_2 = text6 + "È" + text7 + num3;
					if (3u != 0)
					{
						base.mth_1190(p_2);
					}
					flag = true;
				}
				else
				{
					switch (text5)
					{
					case "92":
					case "93":
					case "94":
					case "95":
						base.mth_1190(mth_1189().Substring(0, 12) + "È" + mth_1189().Substring(12) + T172.mth_1242(mth_1189().Substring(12)));
						flag = true;
						break;
					default:
						base.mth_1190(mth_1189().Substring(0, 8) + "È" + mth_1189().Substring(8) + T172.mth_1242(mth_1189().Substring(8)));
						break;
					}
				}
				break;
			}
			default:
				base.mth_1190(mth_1189().Substring(0, 8) + "È" + mth_1189().Substring(8));
				break;
			}
		}
		else
		{
			base.mth_1190(mth_1189());
		}
		base.mth_74();
		if (!mth_1201())
		{
			return;
		}
		string text10 = base.mth_1189().Replace('È'.ToString(), string.Empty);
		if (text10.StartsWith("91") || text10.StartsWith("92") || text10.StartsWith("93") || text10.StartsWith("94") || text10.StartsWith("95"))
		{
			if (text10.Length == 22)
			{
				fld_43 = $"{text10.Substring(0, 4)} {text10.Substring(4, 4)} {text10.Substring(8, 4)} {text10.Substring(12, 4)} {text10.Substring(16, 4)} {text10.Substring(20)}";
			}
			else
			{
				fld_43 = $"{text10.Substring(0, 4)} {text10.Substring(4, 4)} {text10.Substring(8, 4)} {text10.Substring(12, 4)} {text10.Substring(16, 4)} {text10.Substring(20, 4)} {text10.Substring(24)}";
			}
		}
		else if (text10.Length == 30)
		{
			if (text10.Substring(8, 2) == "91")
			{
				fld_43 = $"{text10.Substring(0, 3)} {text10.Substring(3, 5)} {text10.Substring(8, 4)} {text10.Substring(12, 4)} {text10.Substring(16, 4)} {text10.Substring(20, 4)} {text10.Substring(24, 4)} {text10.Substring(28)}";
			}
			else
			{
				text10 = text10.Substring(8);
				fld_43 = $"{text10.Substring(0, 4)} {text10.Substring(4, 4)} {text10.Substring(8, 4)} {text10.Substring(12, 4)} {text10.Substring(16, 4)} {text10.Substring(20)}";
			}
		}
		else
		{
			text10 = ((!flag) ? text10.Substring(8) : text10.Substring(12));
			if (text10.Length == 22)
			{
				fld_43 = $"{text10.Substring(0, 4)} {text10.Substring(4, 4)} {text10.Substring(8, 4)} {text10.Substring(12, 4)} {text10.Substring(16, 4)} {text10.Substring(20)}";
			}
			else
			{
				fld_43 = $"{text10.Substring(0, 4)} {text10.Substring(4, 4)} {text10.Substring(8, 4)} {text10.Substring(12, 4)} {text10.Substring(16, 4)} {text10.Substring(20, 4)} {text10.Substring(24)}";
			}
		}
		mth_1186(fld_43);
	}
}
