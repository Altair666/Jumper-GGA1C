// Новый пустой шаблон .ezpx с нуля (П17.4). Схема — PrintJob/Label/Setup того же
// XmlSerializer'а QLabelSDK: недостающие элементы читаются значениями конструкторов
// (QLabel(), Setup()), но массивы форматов и масштаб GoLabel пишет всегда — повторяем их
// в полном виде, как в файлах GoLabel (эталон sample2). Размеры страницы — миллиметры.
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public static class EzpxTemplateFactory
{
    /// <summary>
    /// Пустой шаблон: страница шириной × высотой в мм, носитель «с зазором» 3 мм,
    /// 203 dpi (ZX430i), прямая печать (^AD). Принтер не привязан — выбирается в настройках
    /// страницы редактора. Возвращает документ; запись в файл — как у EzpxEditor.Save.
    /// </summary>
    public static XDocument Create(float widthMm, float heightMm)
    {
        var n = EzpxXml.Num;
        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("PrintJob",
                new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi),
                new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"),
                new XElement("GraphicMode", false),
                new XElement("FormatVersion", 1),
                new XElement("QLabelSDKVersion", "1.0.0.8"),
                new XElement("GoLabelZoomFactor", 0.5f),
                Label(),
                Setup(widthMm, heightMm),
                RootTail()));
        return doc;
    }

    private static XElement Label()
    {
        return new XElement("Label",
            new XElement("Scale",
                new XElement("ComName"),
                new XElement("Baudrate", 9600),
                new XElement("Parity", "N"),
                new XElement("DataBit", 8),
                new XElement("StopBit", 1),
                new XElement("TCPServerPort", 23),
                new XElement("TCPClientPort", 23)),
            Strings("SerialFormat", 100),
            Ints("SerialLeadingCode", 100),
            Strings("SerialCustomSequence", 100),
            Bools("bSerialSpecialCarry", 100),
            Strings("VariableFormat", 100),
            Strings("VariableDisplayName", 100),
            new XElement("GroupList"),
            new XElement("UnitPriceType", "None"),
            new XElement("UnitPrice", 0),
            new XElement("PricePromptMode", "Always"),
            new XElement("TaraType", "None"),
            new XElement("Tara", 0),
            new XElement("TaraPromptMode", "Always"),
            new XElement("qlabel"),
            new XElement("VariableOpFormat"),
            new XElement("VariableOption"),
            new XElement("DateFormat", "y2-me-dd"),
            new XElement("TimeFormat", "h:m:s"),
            new XElement("DataBaseFormat", "None"),
            new XElement("DataBaseFilePath"),
            new XElement("DataBaseSelection"),
            new XElement("UserID"),
            new XElement("Password"),
            new XElement("EncryptPwd", false),
            new XElement("DatabaseNoHeader", false),
            new XElement("IntegratedSecurity", false),
            new XElement("RowIndex", 0));
    }

    private static XElement Setup(float widthMm, float heightMm)
    {
        var n = EzpxXml.Num;
        return new XElement("Setup",
            new XAttribute("bInfinityPrint", false),
            new XAttribute("LabelLength", n(heightMm)),
            new XAttribute("LabelWidth", n(widthMm)),
            new XAttribute("LeftMargin", 0),
            new XAttribute("TopMargin", 0),
            new XAttribute("LabelType", 0),
            new XAttribute("GapLength", n(3f)),
            new XAttribute("FeedLength", n(10f)),
            new XAttribute("ZSign", 43),
            new XAttribute("BlackMark", 0),
            new XAttribute("Position", 0),
            new XAttribute("Speed", 4),
            new XAttribute("Copy", 1),
            new XAttribute("bCopyDataBase", false),
            new XAttribute("CopyField", "None"),
            new XAttribute("Stripper", 0),
            new XAttribute("LabelsPerCut", 0),
            new XAttribute("DoubleCut_Enable", false),
            new XAttribute("DoubleCut_OffsetLen", 0),
            new XAttribute("DoubleCut_FirstCutMode", 1),
            new XAttribute("Rotate180", 300),
            new XAttribute("Stop", n(12f)),
            new XAttribute("Darkness", 5),
            new XAttribute("Number", 1),
            new XAttribute("bCutDataBase", false),
            new XAttribute("bBatchCut", false),
            new XAttribute("bPartialCut", false),
            new XAttribute("bFullCutLast", false),
            new XAttribute("bFullCutEachRecord", false),
            new XAttribute("bNumberDataBase", false),
            new XAttribute("NumberField", "None"),
            new XAttribute("PageDirection", "Portrait"),
            new XAttribute("PrintMode", 1),
            new XAttribute("bUsePrinterRFIDCfg", true),
            new XAttribute("PowerRFID", 10),
            new XAttribute("LengthRFID", 0),
            new XAttribute("RetryRFID", 3),
            new XAttribute("DrawMode", 0),
            new XElement("Layout",
                new XAttribute("Shape", 0),
                new XAttribute("AcrossType", "Copied"),
                new XAttribute("PageDirection", "Portrait"),
                new XAttribute("HorAcross", 1),
                new XAttribute("VerAcross", 1),
                new XAttribute("HorGap", 0),
                new XAttribute("VerGap", 0),
                new XAttribute("HorAcrossMode1", 1),
                new XAttribute("VerAcrossMode1", 1),
                new XAttribute("LabelMode", 0),
                new XAttribute("HorGapMode1", 0),
                new XAttribute("VerGapMode1", 0),
                new XAttribute("BottomMargin", 0),
                new XAttribute("RightMargin", 0)),
            new XElement("Description", "Создано в GGA1C.Sync"),
            new XElement("UnitType", "Mm"),
            new XElement("Dpi", 203));
    }

    /// <summary>Хвост PrintJob: BLE, модель принтера (пустая — привязка в настройках страницы),
    /// транспорт. Все элементы — прямые дети PrintJob, как в файлах GoLabel.</summary>
    private static object[] RootTail()
    {
        return
        [
            new XElement("DriverName"),
            new XElement("BLE_MAC"),
            new XElement("BLE_Address", 0),
            new XElement("BLE_AutoMTU", true),
            new XElement("BLE_MTU", 20),
            new XElement("PrinterModel"),
            new XElement("PrinterLanguage", "EZPL"),
            new XElement("USBName", "00000000"),
            new XElement("COMName", "None"),
            new XElement("CommunicationType", "Network"),
            new XElement("NetworkIPAddress", 2130706433),
            new XElement("NetworkPort", 9100),
            new XElement("BaudRate", 9600),
            new XElement("ComSettings", "N81"),
            new XElement("StandaloneDbSearchKey"),
            new XElement("StandaloneDbEnable", false),
            new XElement("StandaloneDbMode", "PrintByFieldInput"),
        ];
    }

    /// <summary>Массив строк с xsi:nil — как пишет XmlSerializer для string?[] из null.</summary>
    private static XElement Strings(string name, int count) =>
        ArrayOf(name, count, () => new XElement("string", new XAttribute(EzpxXml.Xsi + "nil", "true")));

    private static XElement Ints(string name, int count) =>
        ArrayOf(name, count, () => new XElement("int", 0));

    private static XElement Bools(string name, int count) =>
        ArrayOf(name, count, () => new XElement("boolean", false));

    private static XElement ArrayOf(string name, int count, Func<XElement> item)
    {
        var array = new XElement(name);
        for (int i = 0; i < count; i++)
        {
            array.Add(item());
        }

        return array;
    }
}
