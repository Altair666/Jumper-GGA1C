using System;
using System.Collections.Generic;

namespace Neodynamic.SDK.Barcode;

internal class BarcodeException : Exception
{
	private int fld_1484;

	private static Dictionary<int, string> fld_1485;

	public const int fld_1486 = 10000;

	public const int fld_1487 = 11000;

	public const int fld_1488 = 11001;

	public const int fld_1489 = 11002;

	public const int fld_1490 = 12000;

	public const int fld_1491 = 13000;

	public const int fld_1492 = 14000;

	public const int fld_1493 = 14001;

	public const int fld_1494 = 14002;

	public const int fld_1495 = 14003;

	public const int fld_1496 = 14004;

	public const int fld_1497 = 14005;

	public const int fld_1498 = 14006;

	public const int fld_1499 = 15000;

	public const int fld_1500 = 16000;

	public const int fld_1501 = 17000;

	public const int fld_1502 = 20000;

	public const int fld_1503 = 30000;

	public int prp_1504
	{
		get
		{
			_ = 2;
			if (3 == 0)
			{
			}
			return fld_1484;
		}
		set
		{
			if (0 == 0)
			{
				fld_1484 = value;
			}
		}
	}

	public static Dictionary<int, string> prp_1505 => fld_1485;

	public BarcodeException(int errorCode)
		: base(prp_1505[errorCode])
	{
		if (0 == 0)
		{
			fld_1484 = errorCode;
		}
	}

	public BarcodeException(int errorCode, string message)
		: base(message)
	{
		if (0 == 0)
		{
			fld_1484 = errorCode;
		}
	}

	static BarcodeException()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		if (0 == 0)
		{
			fld_1485 = dictionary;
		}
		fld_1485.Add(10000, "The value to encode is null or empty.");
		fld_1485.Add(11000, "The value to encode does not match the current symbology data requirements.");
		fld_1485.Add(11001, "The value to encode for the Composite Component is not valid.");
		fld_1485.Add(11002, "The value to encode for the EAN/UPC Supplement is not valid.");
		fld_1485.Add(12000, "The Reed-Solomon Error Correction generator failed.");
		fld_1485.Add(13000, "The Checksum generation failed.");
		fld_1485.Add(14000, "The Tilde Processing algorithm failed.");
		fld_1485.Add(14001, "Invalid ECI.");
		fld_1485.Add(14002, "Invalid byte char in decimal notation. Allowed range is 000 to 255.");
		fld_1485.Add(14003, "Invalid byte char in hexadecimal notation. Allowed range is 00 to FF.");
		fld_1485.Add(14004, "Invalid use of Data Matrix Reader Programming char.");
		fld_1485.Add(14005, "Invalid use of Data Matrix Macro char.");
		fld_1485.Add(14006, "Invalid Kanji char. Allowed range is 0x8140 to 0x9ffc and from 0xe040 to 0xebbf.");
		fld_1485.Add(15000, "Too much data to be encoded into a symbol of the specified symbology.");
		fld_1485.Add(16000, "Barcode Generation failed.");
		fld_1485.Add(20000, "The Data Matrix File ID specified is invalid. File ID format should be AAABBB where both AAA and BBB must be in the 001 to 254 range.");
		fld_1485.Add(17000, "The specified Barcode Setting is not valid.");
	}
}
