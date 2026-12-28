using System.Text;
using Neodynamic.SDK.Barcode;

internal class T81 : T3
{
	internal static string fld_782;

	private string fld_783;

	public T81()
	{
		string empty = string.Empty;
		if (true)
		{
			fld_783 = empty;
		}
	}

	static T81()
	{
		if (8u != 0)
		{
			fld_782 = "^(997(016|001)\\d{2}[A-Z0-9]{3}\\d{18})$";
		}
	}

	public override string mth_1189()
	{
		_ = 0;
		if (6 == 0)
		{
		}
		return base.mth_1189();
	}

	public override void mth_1190(string p_0)
	{
		string text = p_0.ToUpperInvariant();
		if (3u != 0)
		{
			fld_783 = text;
		}
		if (!T172.mth_1250(fld_783, fld_782))
		{
			throw new BarcodeException(11000);
		}
		if (true)
		{
			base.mth_1190(p_0);
		}
	}

	protected override void mth_11()
	{
		if (2u != 0)
		{
			mth_1204(p_0: true);
		}
		char c;
		if (5u != 0)
		{
			c = 'É';
		}
		char c2 = default;
		if (0 == 0)
		{
			c2 = 'Ë';
		}
		mth_7(T214.fld_1691);
		base.mth_1190(c2 + fld_783.Substring(0, 8) + c + fld_783.Substring(8, 3) + c2 + fld_783.Substring(11));
		base.mth_11();
		if (mth_1201())
		{
			mth_1186("AP Article Id: " + fld_783.Substring(8, 16));
		}
	}

	internal static int mth_207(string p_0)
	{
		string text2;
		if (p_0.Length == 23)
		{
			string text = p_0.Substring(8);
			if (true)
			{
				text2 = text;
			}
		}
		else
		{
			if (p_0.Length != 15)
			{
				throw new BarcodeException(13000);
			}
			if (4u != 0)
			{
				text2 = p_0;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		if (uint.MaxValue != 0)
		{
			stringBuilder2 = stringBuilder;
		}
		for (int i = 0; i < text2.Length; i++)
		{
			if (text2[i] >= '0' && text2[i] <= '9')
			{
				stringBuilder2.Append(text2[i]);
				continue;
			}
			if (text2[i] >= 'A' && text2[i] <= 'E')
			{
				stringBuilder2.Append((byte)text2[i] - 60);
				continue;
			}
			if (text2[i] >= 'F' && text2[i] <= 'O')
			{
				stringBuilder2.Append((byte)text2[i] - 70);
				continue;
			}
			if (text2[i] >= 'P' && text2[i] <= 'Y')
			{
				stringBuilder2.Append((byte)text2[i] - 80);
				continue;
			}
			if (text2[i] == 'Z')
			{
				stringBuilder2.Append('0');
				continue;
			}
			throw new BarcodeException(13000);
		}
		return T172.mth_1242(stringBuilder2.ToString());
	}
}
