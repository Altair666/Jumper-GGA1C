# Модуль печати — решения

Принято 2026-10-28. Не переоткрывать без новой причины.

## Сценарий

1. Человек в виджете Grist выбирает **базовую платформу** (`Basic_platforms`) — виджет
   показывает шаблоны из хаба для неё. Выбирает **исполнение** (`Modifications`, на этикетке
   поле «Конфигурация» = `mode_code`) — добавляются шаблоны исполнения.
2. На платформу и на исполнение можно прикрепить **несколько шаблонов**; нужный выбирают из
   меню. Сначала платформа, потом исполнение.
3. Шаблона нет или его надо поправить — «Создать / редактировать шаблон» открывает страницу хаба
   с подставленными платформой и исполнением. **Сначала отдельной страницей**, встраивание в
   виджет — отдельная задача позже.
4. Печать:
   - **PDF-этикетки** — как сейчас, через PDF;
   - **наклейки на изделие и на коробку** (`.ezpx`) — кнопка в виджете → команда хабу → хаб по
     сохранённым настройкам шаблона отправляет задание на принтер **от имени нажавшего** и
     пишет в журнал.
5. **Права на все принтеры одинаковые**: кто может печатать на одном, может и на другом.

## Данные

- **Дерево изделий ведёт Grist** (`Basic_platforms`, `Parts`, `Modifications`, `Orders`,
  связаны через `Products`). Хаб хранит только шаблоны и id из Grist — переименование изделия в
  Grist ничего не ломает.
- Шаблоны сейчас лежат в Grist (`Report_template`: `Name`, `GroupCount`, `Fields`, `PdfBase64`,
  `BasicPlatform`, `UpdatedAt`, `UpdatedBy`) и привязаны только к платформе. Колонка
  `BasicPlatform` на стенде имеет тип `Ref:Report_template`, но хранит id `Basic_platforms` —
  виджет берёт сырой id. Два PDF по ~15,6 МБ: лимит JSON-тела Grist — 1 МБ.
- **Переносчик шаблонов не нужен**: на стенде старые шаблоны можно оставить или почистить, на
  боевой машине пользователь переносит сам через создание шаблона в хабе.
- Пример верной привязки: «Этикетка ГКВ-3» и «ГКВ-3 ВМ» висят на «ГКВ-1-OEM (v3)» — это их ядро.

## Вход

Страница шаблонов должна знать, кто пришёл, поэтому **вход в хаб через Keycloak** — часть
модуля печати (сделано в П7: `docs/platform/p7-keycloak-login.md`).

**Встраивание в виджет** (позже): хаб должен разрешить показ в фрейме для адреса Grist, а вход
внутри фрейма — **только по токену**, который виджет передаёт сообщением: кука хаба внутри
чужого сайта считается сторонней, браузеры её режут. На стенде Grist и хаб на одном IP — там
сработает и кука, в бою (db.mp-lab.ru) — нет. Это та же природа, что у бага П1.

## Принтеры

- **GoDEX ZX430i** (EZPL) — сейчас; **CAB EOS1** (JScript) — потом, по бесплатному руководству
  CAB по программированию (cablabel S3 Lite бесплатная, отдельного SDK не найдено).
- Подключение **по Ethernet**, TCP 9100: хаб шлёт задание напрямую, посредник на рабочих местах
  не нужен. Сервер хаба должен видеть сегмент принтеров.
- **Справочник принтеров**: имя, IP, модель → протокол, размер носителя, **загруженные шрифты**.
- Библиотека протоколов с интерфейсом драйвера — CAB добавляется без правки остального.

## Шрифты

Русские шрифты **загружаются в память принтера один раз** при создании шаблона (сейчас через
GoLabel); печать потом ссылается на шрифт по имени — хаб шлёт текст командой EZPL, не картинкой.
На настоящем ZX430i шрифт уже загружен (профиль TA, в эталонах — шрифт `A`, GlavkonGOST Type A).

**Загрузка шрифта в принтер должна быть и в веб-версии** — как в GoLabel (решение пользователя
2026-10-28). В GoLabel её делает нативная `FontFile.dll` (готовит файл шрифта из шрифта Windows,
в т.ч. для EPL), сама загрузка уходит командами EZPL. Как переносить — разобрать отдельной
задачей (П15): по командам, которые GoLabel шлёт при загрузке шрифта на фейк-принтер.
Хаб знает, какие шрифты в каком принтере, — редактор не даёт выбрать шрифт, которого в принтере нет.

## Источник логики — GoLabel II

`C:\Program Files (x86)\GoDEX\GoLabel II`, версия `GoLabel.exe` 2.1. Решение пользователя:
**портировать, а не писать заново** — заново значит собирать баги, которые GoLabel уже вылечил.

| Файл | Что это | Что делаем |
|---|---|---|
| `QLabelSDK.dll` 1.5 | .NET Framework 4.6.2, без обфускации; модель, `.ezpx`, сборка команд EZPL (в нём `^Q`, `^W`, `^L`, `^H`, `^XSET`) | **Декомпилировать и портировать на .NET 10** |
| `QlabelDlg.dll`, `GoLabel.exe`, `GlobalInfo.dll` | .NET, интерфейс и справочники (WinForms) | Источник поведения и настроек; UI делаем заново в вебе |
| `Trace.dll` 1.0.0.24 | Нативная x86 **GoDEX EZio** (внутреннее имя `EZio32.dll`), 2013–2025: связь с принтером, примитивы EZPL, журнал команд. `QLabelSDK` зовёт её **только для USB, COM и LPT**; по сети GoLabel шлёт байты своим .NET-кодом (`SocketSDK`), `OpenNet` не вызывается (П2) | **Не нужна, из проекта исключена** (решение пользователя 2026-10-29). Проверено по `Printer.cs` (стр. 270–285): через `API_EZio` идут только `LPT1/2`, `COM1–4`, `USB`; ветка `Network` — `SocketSDK.OpenPort`/`SendStringToPrinter`. Хаб печатает только по Ethernet |
| `GoLabel.exe` (командная строка) | `GoLabel.exe -f <копия>.ezpx -i <IP>:<порт>` печатает шаблон на любой адрес; после печати перезаписывает `.ezpx` — только с копии (П2) | **Запасной путь печати**, если наш порт окажется багованным или нерабочим: хаб вызывает GoLabel на сервере — это гарантированно его же байты. Он же снимает эталоны |
| `EZio32.dll` 1.0.0.10 | Старая EZio 2013 | Не нужна — её использует только `WiFiTool.exe` (настройка Wi-Fi принтера) |
| `Neodynamic.SDK.Barcode.dll` | Коммерческий Barcode Professional SDK 6.0, работает на лицензионном ключе GoDEX | **Не переносить** — штрихкоды через ZXing.Net (при прямой печати штрихкод рисует сам принтер) | *(уточнено 28.12.2026: сама DLL по-прежнему не переносится; для 2D взят исходный модуль кодирования NeoEncoderCore — см. раздел ниже)*
| `FontFile.dll` | Нативная, делает файлы шрифтов для загрузки в принтер | **Нужна функция** — загрузка шрифта в принтер из веб-версии (П15); способ переноса разобрать по командам на фейк-принтере |

Риск, названный один раз: у GoLabel нет открытой лицензии («Copyright Godex»), EULA в установке
не найдено. Решение принято пользователем для внутреннего использования.

## Проверка порта

**Фейк-принтер** — слушатель TCP (для эталонов порт 9101, чтобы не путать с настоящим 9100), пишет
всё пришедшее в файл. На него печатают GoLabel из командной строки и наш порт. **Шаблоны и эталоны в репозиторий не кладём** (решение пользователя) —
они лежат в `C:\GGA1C\golden\<имя>\`; тесты берут путь из переменной окружения и пропускаются, если
эталонов нет. Эталонные тесты требуют **побайтового совпадения**
(«тот же `.ezpx` → те же байты»). Заодно видно, загружает ли GoLabel шрифт и в какой кодировке
идёт русский текст.

## Редакторы

- **PDF** — переносится из виджета в хаб.
- **Наклейки** — веб-редактор: функции GoLabel + редизайн + часть функций Graphite. Перед
  реализацией — отдельное обсуждение и дизайн.

## Баг, который делаем первым

При синхронизации из виджета всплывает окно входа Keycloak. Виджет держит токены только в
памяти; когда тихий вход во фрейме (`prompt=none`) не удаётся, открывается окно
(`_kcSilentLogin` → `_kcPopupLogin`, `index.html` виджета ~2672). Гипотезы: сессия Keycloak
истекает раньше сессии Grist (по умолчанию 30 минут простоя); браузер не отдаёт куку Keycloak
во фрейм. Сначала найти причину, потом чинить — правка может оказаться в настройках реалма, а не
в коде. Пользователь прямо просил обходиться без этого окна.

## 2D-штрихкоды «Других видов» — NeoEncoderCore + нативный EZPL (28.12.2026, решение пользователя)

Решение пользователя дословно: «**внедряй по варианту 1, печать нативными командами принтера где можно**».
Сняты 11 заглушек подменю «Другие виды штрихкодов» (`/templates/{id}/edit`): QR, Data Matrix, Aztec,
PDF417, Micro PDF417, CODABLOCK F, DotCode, Han Xin, MaxiCode, GS1 DataBar, GS1 Composite.

- **Модуль кодирования `src/GGA1C.Sync.Printing.Barcodes`** (`RootNamespace = NeoEncoderCore`) — чистый
  C#-код логики кодирования, извлечённый из `Neodynamic.SDK.Barcode.dll` (GoLabel II). В нём **нет**
  проверок лицензии/ключей/`appSettings`/RSA, надписей `TRIAL`, GDI/`Bitmap`/`Graphics`, публичного
  фасада `BarcodeProfessional` и **новых NuGet-пакетов**. Эталонная сверка с оригинальной DLL:
  27/27 символик совпадают по модулям; отдельная копия до интеграции лежит в `C:/GGA1C/neo-encoder-core/`.
  Фасад интеграции — `NeoEncoder.Encode(Symbology, string, NeoEncodeOptions?)` (добавлены в т.ч.
  `BarWidth`, `BarHeight`, `BarRatio`; внутри — обёртка над обфусцированными сеттерами `T150` `mth_*`,
  `DisplayCode=false`, `QuietZoneWidth=0`).
- **Сама DLL `Neodynamic.SDK.Barcode.dll` не подключается** и ключи GoDEX не используются. Правовая
  оговорка (как в README отдельной копии модуля): это декомпилированный и переписанный код коммерческой
  библиотеки Neodynamic; вопросы прав на распространение производного кода решаются на стороне проекта —
  перенос сделан для внутреннего использования, как и порт QLabelSDK.
- **Печать — нативными командами EZPL принтера там, где это делает GoLabel** (строки сняты с оригинальной
  x86 `QLabelSDK.dll` и сверены в тестах побайтно):
  `W` (QR/Micro QR), `XRB` (DataMatrix), `P`/`PH` (PDF417/MacroPDF417), `PM` (MicroPDF417),
  `Z` (Aztec), `M` (MaxiCode), `B5…` (GS1 DataBar), `B6…` (GS1 Composite), `B053` (DotCode),
  `B052` (CODABLOCK F).
- **Растр `Q` (GDI через NeoEncoderCore, как в GoLabel)** — когда GoLabel сама уходит в картинку:
  - **Han Xin** — всегда растр `Q` (нативной команды Han Xin в EZPL у GoLabel нет);
  - QR с подписью (`CaptionAlignment != None`) или логотипом; DataMatrix с подписью или
    `GraphicMode`; DotCode и GS1 DataBar при `bBuiltinFont=false` — растр `Q`.
  - Ограничение растрового `Q`-отката: рисуются **только модули кода без текста подписи** (подпись на
    канве и на печати в этом режиме не накладывается).
- **DotCode**: новая фабрика ставит `bBuiltinFont=true` → нативный `B053` (в GoLabel ветка
  `bBuiltinFont=true` в `PrintMyToString` сломана и откатывалась в растр — в нашем порте исправлено).
  В старых шаблонах с `bBuiltinFont=false` остаётся растр `Q`, как в GoLabel.
- **GS1 Composite** при вставке получает стартовое `Data = "0061414199999|12"` (`основной|составной`),
  чтобы код сразу кодировался; одиночное значение без `|` тоже поддерживается в печати.
- **CODABLOCK F**: кодера нет ни у Neodynamic, ни у ZXing — печать **только нативной `B052`**. На канве
  вместо растрового превью рисуется рамка объекта с подписью типа по ненулевому `BoundRect`.
- **Канва и редактор**: фабрика создаёт XML, идентичный сериализованному конструктору `QLabelSDK`
  (проверено `XmlSerializer` оригинальной x86 `QLabelSDK.dll`), встроенные XML лежат в
  `Ezpx/TwoDDefaults/*.xml`. Размер меняется масштабированием модуля (`Multiple` / `Narrow` / `Width`+`Height`),
  поворот — `Direction` (0/90/180/270), превью `RasterPngBase64` обновляется при правке данных, размера и поворота.
- **Настройки 2D (1.0.34, 28.12.2026)** — по запросу пользователя «сделай окно настроек 2D по двойному клику,
  как для 1D, обнови правую (боковую панель)… добавь их к нам в веб редактор»:
  - Единое описание полей `Ezpx/TwoDProperties.cs` (`TwoDFieldSpec`: ключ, подпись, тип Int/Bool/Select/Text,
    группа, вхождение в правую панель `InPanel`, Min/Max, единицы точек `InDots`, видимость/доступность и
    динамические списки по текущим значениям). Поля сопоставлены с диалогами `Barcode.*` и панелями
    `UC_Barcode_*` GoLabel II и с тем, что реально исполняет наш EZPL либо NeoEncoderCore.
  - Запись сохраняет форму узла сериализатора GoLabel (существующий атрибут или прямой дочерний элемент,
    иначе атрибут / `AsElement`). Проверка значений выполняется до записи, связанные инварианты применяются
    в `WithValue`/`Apply`: QR Micro (`Type=3`) запрещает ECC H (H→M) и ограничивает версию 0..4, блокирует Mask;
    `DigitalLink` и `bGS1` взаимоисключаются; у DM `IsRect` сбрасывает прямоугольный формат в `DataMatrixFormat`;
    Aztec ECC Percent/Compact/Full отображаются виртуальным ключом на числовой атрибут `ErrorCorrectionLevel`.
    Кодировка QR — виртуальный `TextEncoding` (`IsUTF8` + `CodePage`), для других типов — `CodePage`.
  - `EzpxShapeEdit` получил `TwoDProperties`; `EzpxEditor.Apply` обновляет XML и вызывает
    `TwoDProperties.RefreshBounds` (пересчёт `BoundRect` по данным/модулю/повороту без сдвига X/Y; для
    `CodaBlockF` и переменных принтера — запасная рамка `CodaBlockFrameDots`).
  - Сервер (`PrintTemplateEditorAppService.TwoD.cs`): `OpenTwoDAsync` (чтение черновика без изменений),
    `PreviewTwoDEditAsync` (предпросмотр на копии в памяти без сохранения; сообщение о режиме печати и причинах
    отсутствия растра) и `UpdateTwoDAsync` (применение через `EzpxEditor.Apply` + `SaveNewVersionAsync` только
    при фактических изменениях XML). Логотип QR хранится в атрибуте `LogoBase64`, не входит в словарь DTO.
  - Правка 1.0.35 (по замечанию пользователя «окно настроек не такое как в golabel2… переработай блок
    справа»): раскладка диалога сверена с живыми формами GoLabel II (`DialogTabs`, `SymbologyPage` в
    `TwoDProperties` — одна группа «Настройки символов», порядок «Символика» / «Символика штрих-кода» →
    «Текст» (DataBar/Composite) → «Основные настройки» последней). Правый блок повторяет `Pnl_Right`
    и разметку 1D: дерево «Содержание данных» + 5 кнопок + панель вставки частей + превью. Части хранятся
    в `ItemInfoList` (`Ezpx/BarcodeDataParts.cs`), `ItemInfoCount` и `LinkMode` синхронизируются; подстановка
    идёт через `EzplJob.FillPrintingData` (`PreviewComposedBarcode`/`PreviewPartValues` расширены до
    `EzpxGraphic`) и в `LabelPreview.RenderShapePng` для 2D. Флажок `bRemovePreZeroAndEmpty` пишется
    дочерним элементом (как в сериализаторе GoLabel) и обновляет модель.
  - Правка 1.0.36 (по замечанию пользователя про Digital Link и переключатели): для QR и DataMatrix
    добавлена вкладка `Digital Link` второй по порядку (`TwoDProperties.DialogTabs`), конструктор URI
    `Ezpx/DigitalLinkBuilder.cs` повторяет `UC_DigitalLink` и таблицу `QlabelDlg.Wizard` (21 AI, квалификаторы
    22/10/21 и 254, 4 пары Data Attributes). Сборка URI записывает части дерева через `BarcodeDataParts.Split`,
    поэтому `Data` и `ItemInfoList` совпадают; флаг `DigitalLink` влияет на печать так же, как в GoLabel SDK
    (снимает `bGS1`, сама строка кодируется напрямую). Переключатели `bGS1` и `DigitalLink` в диалоге и на
    «Основных настройках» — единые `MudSwitch` с общим классом `twod-switch`; подсказки перенесены в `title`.
    Перенесён `bReplaceSpecialCharFromDB` («Преобразование <XX> в базе данных в символы ASCII», дочерний элемент
    XML, только 5 символик как в `BaseObjectForm.BaseInitial`): `SpecialCharConverter` заменяет обозначения
    `<SOH>`…`<DEL>` (включая FNC в `Ê`/`Å`/`Ä`/`É` и вариант `<<US>`/`<US>`) в данных поля `^F`, заглушка
    `NotSupportedException` в `EzplJob` снята. Из диалога убраны «Разбить GS1 AI» и режим «Строка целиком…»,
    из превью — служебные подписи режима/размера и мерцающее «Проверка…». Распечатка на принтере не проверена.
  - Клиент: `TwoDBarcodeDialog.razor` (повторяет разметку и стили `LinearBarcodeDialog`, `InputFile` до 2 МБ),
    `TwoDFieldsEditor.razor` (общий рендерер полей для диалога и панели с пересчётом точек в единицы линейки),
    `TemplateEditor.TwoD.cs` + мост JS `TwoDShapeDoubleClicked` (`data-twod-details="true"`, `?v=twod-edit`).
    Патч панели уходит и в `RenderPreviewAsync`, и в `CurrentShapes()`/`SaveAsync` (`TwoDProperties` в
    `TemplateEditorShapeChangeDto`); после «ОК» диалога серверная модель принимается через `AdoptObjectModel`,
    чтобы несохранённые черновики других объектов и несохранённый перенос X/Y не терялись.
  - Осознанно не вынесены: режим Aztec Rune (нет в опциях NeoEncoderCore), косметика шрифта/переноса подписи
    (`bSingleLine`, `CaptionWidth`, `bWrapBarCodeWidth`, шрифт — растр Q их не рисует). Подписи видны в нативной
    печати и задаются только там, где нативная команда либо влияние на режим реальны.
- **Не проверено на физическом принтере**: нативные команды сверены с выводом GoLabel SDK, но реальная
  распечатка каждой символики на принтере Godex ещё не проводилась. `TLC39` и `HIBC*` из таблицы выше
  в эти 11 типов не входят и по-прежнему не перенесены.

## 1.0.37 (2026-12-28) — единая база настроек 1D/2D и окно текста по GoLabel II

- «Центр при печати» реализован централизованно в `EzplJob` (`PageAlignOffset` в `EzplJob.Center.cs`):
  `PageAlignment=Center` смещает позицию нативной печати по X (и по Y при многостолбцовой раскладке) в пределах
  ширины этикетки без изменения `BoundRect` фигур в файле шаблона.
- Окно текста (`TextObjectDetailsDialog.razor` + `.razor.cs`, `OpenTextAsync`/`PreviewTextEditAsync`/
  `UpdateTextAsync` в `PrintTemplateEditorAppService.Text.cs`, маппинг `TextDialogProperties.cs`) пишет XML
  идемпотентно: значения сравниваются перед записью, списки замены, усечение и `BoundRect` перестраиваются только
  при отличии — иначе `HasXmlChanges` не ставится и «ОК» без правок не создаёт пустую версию.
- Единицы XML: `CharacterSpacingRate` — доля (`"0.1"` = 10 %), `Multiple` в атрибуте — десятые доли (`15` = 1.5).
  Диалог держит в `Values` проценты и отображаемое число, конверсию выполняет `TextDialogProperties`.
- Порядок подготовки текста в печати совпадает с `Graphic.FillPrintingData`: переменные → формат (кроме
  `WindowTextBox`) → `CharFilterRule` → `ReplaceInfoItems` (trim после замены только у `CurvedText`, `WindowText`,
  `WinWordArt`, `WindowTextBox`) → `CharTruncateRule` → AI из Digital Link URL.
- Браузерная проверка — только с закрытием «Отменой» (без «ОК» и без «Сохранить» на странице). На физическом
  принтере не проверялось.

## 1.0.38 (2026-12-29) — векторный текст на холсте и поворот вокруг центра

- В 1.0.37 ветка `case EzpxText` в `LabelPreview.RenderShapePng` превратила `Text` на холсте в растр `<image>`:
  потерялось `text-anchor` (выравнивание Left/Center/Right) и вращение SVG-группы. Теперь `RenderShapePng`
  возвращает растр `Text` только при `includePrinterText: true` (окно текста), на холсте `Text` векторный.
  В `ShapesSvg` ветка `Text` защищена от растра. Группа поворота векторного `Text` помечается
  `data-text-rotate`, а точный pivot ставит JS (`fitTextRotation` перед `fitFrames` в `paint`) по центру
  фактического `text.getBBox()` — той же рамки, что `visualFrame` (рамка выделения) и `fitFrames`.
  Оценка ширины `BboxMm` расходилась с браузерным `getBBox()` на ~1 мм и сдвигала центр при повороте.
- Ядро `EzpxEditor.Apply` не меняет `X`/`Y` при смене `Direction` (этот контракт закреплён тестами
  `RotationThroughEditorPropertiesChangesPreviewAndNativeDirection`, `BoundRectTracksModuleDataAndRotationWithoutMovingPosition`).
  Поэтому сохранение центра для растров вынесено в `RotationSnapshot` (`Ezpx/RotationCenter.cs`) и вызывается
  только сервисом редактора (`RenderPreviewAsync`, `SaveAsync`) и ядрами диалогов 2D/текста. `TemplatePreviewDto.Positions`
  возвращает новые `X`/`Y` на клиент; клиентский пересчёт «верхнего левого края» (`keepRasterOrigin`) убран.
- `RenderPreviewAsync` — stateless: каждый раз стартует с сохранённого файла на сервере. Поэтому при повороте
  `WindowsText`/боксов (`SetWindowsDirectionAsync` → `RefreshDataPreviewAsync(..., forRotation: true)`)
  клиент обязан явно слать `WindowsDirection` в `TextProperties` (даже когда он вернулся к сохранённому `Angle0`
  и diff против `_savedShapes` его опускал) и НЕ слать `X`/`Y`, оставшиеся от предыдущего центрирования,
  иначе сервер сдвигал якорь без смены угла и не возвращал растр. Сохранение `SaveAsync` шлёт diff целиком.
- Дерево «Содержание данных»: вместо `border-left` у `ul` вертикальная пунктирная черта рисуется `li::after`
  (`top:0; bottom:0`), а у `li:last-child::after` `bottom:50%` — последний сегмент имеет вид `└`, без «хвоста» вниз.
- Не проверено на физическом принтере.


## 1.0.39 (2026-12-29) — модель текста GoLabel на холсте, AlignPoint в EZPX и энкодер Codablock F

- Расположение текста на канве (`TextCanvasLayout`, ветка `Text` с `TextEmDots` в `ShapesSvg`): GoLabel
  (`QLabelSDK/Text.cs`, `TTF_Draw_Normal` и `DrawInternalBMPFontEZPL`) рисует не из верхнего левого угла `BoundRect`,
  а из точки привязки `X`/`Y`: `TranslateTransform(X, Y) → RotateTransform(angle) → ScaleTransform(sx, sy) →
  DrawString(DispData, font, brush, 0, 0, sFormat)` (`GenericTypographic`, `Alignment` = Near/Center/Far по `TextAlign`,
  шаг строк `Font.Height`). Для TrueType `em = round(dpi/72*FontHeight)`, `sx = FontWidth/FontHeight`, `sy = 1`;
  для встроенного шрифта кегль берётся из `BuiltInScreenFonts.ScreenFont`, `sx = FontWidth`, `sy = FontHeight`.
  На канве эмитится `<g transform="translate(x, y) rotate(deg) scale(sx, sy)">` с `<text y="Baseline0"
  text-anchor="start|middle|end">` и `<tspan dy="LineStep">`, где `Baseline0 = GetCellAscent*Size/EmHeight` и
  `LineStep = font.Height` сняты через GDI (`MeasureString` на 1×1 bitmap). Метрики едут и в `ToDto` (для правки
  свойств), и в `TemplatePreviewDto.TextMetrics` (для живого предпросмотра данных без перерисовки снимка).
- `SetRectangle()` GoLabel (`FrameRect`) вычисляет `BoundRect` из якоря `X`/`Y`, `size` и `TextAlign`/`Direction`
  отдельно для 0/90/180/270°. `SyncBoundRect` вызывается из `EzpxEditor.Apply` после правок `X`/`Y`/`Data`/
  `FontWidth`/`FontHeight`/`FontHeightPoints`/`TextAlign`/`Direction`, а `RotationSnapshot.ApplyTextRotation`
  (в `RotationCenter.cs`) держит центр визуальной рамки при смене угла: `probe = FrameRect(0, 0, w, h, align, dir)`,
  новый якорь `(cx - probe.W/2) - probe.X`, `(cy - probe.H/2) - probe.Y`. Контракт `EzpxEditor.Apply` (смена угла
  сама по себе не двигает `X`/`Y`) сохранён; центрирование остаётся в слое сервиса/диалогов.
- Почему коды съезжали в GoLabel II в «кучу»: в `GraphicShape` сеттер `X`/`Y` заполняет и `alignPoint`, но при чтении
  XML `AlignPointX`/`AlignPointY` и `<Location>` идут позже атрибутов `X`/`Y` и затирают `alignPoint` старым значением.
  Классы, рисующие от `alignPoint` (`DataMatrix`, `CodaBlockF`, `HanXin`, `GS1DataBar` и др.), уезжали в `(0,0)` или на
  прежнее место. `ShapePositionXml` синхронизирует `AlignPointX/Y` с `X/Y` и `<Location>`/`<Size>`/`BoundRectWidth/Height`
  с `BoundRect` на всех путях правки геометрии (`EzpxEditor.Apply`, `TwoDProperties.RefreshBounds`, `RotationCenter`,
  `EzpxShapeFactory`); дефолт `CodaBlockF.xml` приведён от `AlignPoint=4/4` к `X/Y=40/40`.
- DotCode с `bBuiltinFont=true` на холсте GoLabel II даёт красный крест (`Render2Bmp` для встроенного шрифта
  возвращает 0 → `DrawError`). Фабрика создаёт DotCode с `bBuiltinFont=false`; нативный `B053` включается явно
  и проверяется в тестах с `bBuiltinFont=true`. Для фикстур подписи `CaptionAlignment=None` (у DotCode подпись
  встроенного шрифта иначе рисуется огромным боковым текстом), у HanXin `CaptionAlignment` не входит в `TwoDProperties`
  и ставится атрибутом XML. Валидные данные фикстур: GS1DataBar `0061414199999` (`GS1Omnidir`), GS1Composite
  `0061414199999|12` (`GS1Omnidirectional` — символ `|` между GTIN и AI обязателен).
- Codablock F: `CodablockFEncoder` — перенос `QLabelSDK.GenCodablockF` (`bGS1=false`, сборка строки
  `[103, subset 98/100/99, индикатор строки, слова, сумма mod 103, 106]`). Сверено с дампом `blockmatrix` через
  рефлексию (19/19 строк совпали по кодовым словам, число использованных строк/столбцов и натуральный размер —
  с размером битмапа GoLabel) и попиксельно по 8 наборам данных (0 различающихся пикселей). Печать остаётся
  нативной `B052`; нечитаемые данные показывают прежнюю рамку-заглушку.
- Тестовые фикстуры 2D и Text раскладываются по объединению реального растра GoLabel (`ProbeSavePngs` через
  QLabelSDK `Draw`) и нашего `RenderShapePng` и проверяются повторным прогоном в GoLabel: 0 пересечений растров,
  все объекты внутри листа, все 11 кодов дают реальный штрихкод. Загрузка на сервер — новыми версиями существующих
  шаблонов 9 и 10 через UI (без создания дублей).
- Не проверено на физическом принтере.

## 1.0.40 (2026-12-29) — векторный холст штрихкодов и штриховки, жёсткий fixed для нерастягиваемого текста

- Граница «вектор vs растр» на холсте (по уточнению пользователя 29.12): вектор — `Text` принтера (`<text>` по
  `TextCanvasLayout`), `QRectangle`, `Line`, `TableForm`, контуры `Ellipse`/`RoundRect`/`VarShape` с векторной
  штриховкой, а также 1D `BarCode` и все 2D коды — одним `<path data-barcode-vector>` в точках принтера
  (`VectorPathTrace` сканирует отрисованный штатным рендерером растр с порогом яркости 128 и сливает вертикальные
  участки в прямоугольники; поворот и смещение уже в координатах пути, `shape-rendering="crispEdges"`). Растр
  `<image>` — только `Image` и тексты Windows (`WindowText`, `WindowTextBox`, `GdiWindowTextBox`). Путь печати
  (`RenderShapePng`, EZPL) не менялся: вектор на холсте берётся из тех же точек, что идут на принтер.
- Почему штриховка была «слишком плотной»: GDI+ `HatchBrush` рисует узор 8×8 **экранных** пикселей и игнорирует
  `Graphics.ScaleTransform` (проверено пробой на GDI+: при scale 3,78 в 40 единицах укладывается 19 полос вместо 5
  при scale 1). Раньше холст вставлял PNG-плитку 8×8 **точек принтера** (≈1 мм при 203 dpi против ≈2,1 мм на экране
  96 dpi). Теперь `<pattern>` содержит точную векторную маску 53 стилей (`HatchPatterns`, сгенерирована с GDI+ и
  проверена на периодичность 8×8), без `<image>`; `sync-editor-viewport-left-band.js` в `paint()` держит размер
  плитки `8 * mmPerCssPx` мм и `scale(mmPerCssPx)` внутри, поэтому на экране всегда 8 CSS px, фаза от (0,0) листа.
  Цвета как в GoLabel: передний план чёрный, фон `iBackground_color == 0` → чёрный, иначе белый. Настройки плотности
  в UI нет — в оригинальном GoLabel она не работает.
- Почему ресайз откатывался или оставлял тот же размер:
  1) `BuildDataPreviewChange` не отправлял `X/Y` для не-Windows объектов, а `ApplyDataPreview` перезаписывал их из
     `Positions` сохранённого файла — рамка прыгала на старое место. Теперь `X/Y` отправляются всегда при отличии
     от сохранённого.
  2) 2D не менял `Multiple` в клиентском `TwoDProperties`, а `ScaleToDots` округлял маленький кегль до того же
     целого модуля. Теперь `ScaleTwoDPropertiesForResize` считает целые `Multiple`/`Narrow`/`Width`/`Height` по
     спецификациям `TwoDProperties.FieldsFor` (min/max без исключений валидации), шлёт их патчем без `Width/Height`
     габарита — сервер обновляет `BoundRect` через `RefreshBounds` и возвращает новый векторный путь и размеры.
     При живой проверке на хабе найдена ещё одна причина, почему 2D откатывался на клиенте: `ShapeSnapshot.From`
     хранил в снимке сохранённого шаблона ту же ссылку на словарь `TwoDProperties`, что и `Model.Shapes`.
     Изменение `shape.TwoDProperties["Multiple"]` меняло и `before.TwoDProperties`, `ChangedTwoDProperties`
     возвращал пустой словарь, сервер получал `TwoDProperties = null`. Теперь `ShapeSnapshot.From` копирует
     словари `TwoDProperties`, `FigureProperties` и `ImageProperties` — снимок сохранённого файла не меняется
     при правке модели в памяти.
     `MaxiCode` (`ScaleToDots` не масштабирует) — режим `fixed`.
  3) 1D `Narrow` округляется сервером до целого пикселя (`NarrowInPixel`): клиент сразу округляет `Narrow` до целого
     и масштабирует высоту по `ky`, широкую полосу — пропорционально новому `Narrow`.
  4) Масштабируемый `Text` (`ResizeMode == "text"`) раньше не запрашивал `RenderPreviewAsync`: локальный
     `TextEmDots` не менялся, а JS восстанавливал `font-size` в `finally` — текст визуально прыгал назад. Теперь
     `OnShapeResized` обновляет `FontHeightPoints` и `FontWidth` (пропорционально `kx`, иначе `sx = FontWidth/FontHeight`
     гасит ширину) и вызывает `RefreshDataPreviewAsync`, который возвращает свежие `TextMetrics`/`TextFrames`.
     В `EzpxEditor` `FontScale` больше не умножает `FontWidth` повторно, если `FontWidth` передан в `TextProperties`.
- Треугольники и ромб `VarShape` получили `data-contour="polygon"` и `polygonContour` в `sync-editor-contour.js`
  (те же целочисленные точки, что `EzpxPolygon.Vertices`), поэтому при жесте пересчитываются вершины, а перо и
  заливка не растягиваются матрицей.
- Нерастягиваемые текстовые блоки (`bUseBlock` или `^V` в `Data` — у GoLabel `ToolPointer.ResizeObjectProcedure`
  сам пропускает такие тексты) и `MaxiCode` имеют `ResizeMode = "fixed"`. `resizeHandles`/`pickResizeHandle`/`resizeCursor`
  для `fixed` дают те же 4 угловых квадратика с активным курсором (не скрыты и не отключены), но `resizeTo` при
  `kind === 'fixed'` ничего не меняет в DOM и не выставляет `result`, а `onUp` вызывает только `ShapeClicked`
  (выделение без `ShapeResized`). Серверный `OnShapeResized` дополнительно игнорирует `fixed`.
- Горизонтальная панель: буфер записей (выбор буфера, переход к записи с попапом, первая/предыдущая/следующая/
  последняя, счётчик `1/N`) перенесён в строку «Сохранить / Настройки страницы» на примерно прежний X (класс
  `sync-buffer-group`). В строке групп подряд текст → страница → между объектами → один блок из 6 иконок слоёв и
  группировки (`sync-layer-actions`); между каждыми соседними группами явный вертикальный разделитель
  `.sync-ctrlbar-vsep` (1px, цвет `var(--mud-palette-lines-default)`) и одинаковые отступы. Центрирование `<img>` и
  `<svg>` внутри `MudIconButton` обеспечено `display:inline-flex` на `.mud-typography` с `line-height: 0` и
  `display:block` на иконке. Версия в `<link>`/`import` сброшена новыми `?v=`.
- Не проверено на физическом принтере.

## 1.0.41 — Целые пункты и NormalRatio при ресайзе текста принтера (2026-12-29)

- В 1.0.40 ресайз `Text` умножал `FontHeightPoints` и `FontWidth` на дробный `kx` (получались значения
  вроде 13,64 pt) и для предпросмотра масштабировал `font-size` на `kx` — пользователь указал, что это ломает
  характеристики шрифта. Правильный шаг — целая единица (`шаг привязки = 1`), как целочисленные поля
  «Размер точки» / «Горизонтальный зум» / «Вертикальный зум» диалога `TextObjectDetailsDialog` и целые
  приращения `dW = 1, dH = 1` в `ToolPointer.enlargeTextAngle0`/`ShrinkTextAngle0` GoLabel.
- Определение `NormalRatio` в DTO — вычисляемое (`FontType == TrueType_Font && |FontWidth - FontHeight| < 0.001`),
  совпадает с `TextDialogProperties` и с радиокнопками диалога. XML-элемент `<NormalRatio>` в GoLabel нигде
  не присваивается (остаётся дефолтным `true` даже при `FW=13, FH=14` в реальных шаблонах), поэтому на него
  режим не опирается.
- Правило шага (чистая функция `textResizeSpec` в `sync-editor-geometry.js` + зеркальная защитная проверка
  целых чисел в `TemplateEditor.OnShapeResized`):
  - TTF с `NormalRatio == true` → единая целочисленная величина пунктов `unit ∈ [1, 500]`, `FontHeight = unit`,
    `FontWidth = unit` (совпадает с GoLabel `textObject.FontWidth = textObject.FontHeight` на угловой ручке).
  - TTF с `NormalRatio == false` → независимые `FontHeight ∈ [1, 500]` (от `ky`) и `FontWidth ∈ [1, 500]` (от `kx`),
    `resizeFrame` вызывается с видом `free` и `stepX`/`stepY`, никакой симметрии `kx == ky` (Shift по желанию
    даёт пропорцию — стандартный модификатор `resizeFrame`).
  - Встроенный шрифт принтера → независимые целые множители `FontWidth` и `FontHeight` в диапазоне 1..10
    (в диалоге GoLabel у встроенного шрифта нет переключателя NormalRatio, только оба зума 1..10).
- Предпросмотр во время жеста: вместо мутации `font-size` на дробный множитель группа масштабируется общей
  матрицей вокруг якоря противоположной ручки на точные коэффициенты `previewScales`:
  для TTF `kx = (em1·sx1)/(em0·sx0)`, `ky = em1/em0`, где `em = max(1, roundEven(dpi/72·FH))` (banker's rounding
  как в `TextCanvasLayout.MeasureCore`), `sx = FontWidth/FontHeight`, `sy = 1`; для встроенного `kx = FW1/FW0`,
  `ky = FH1/FH0`. После отпускания JS передаёт в `ShapeResized` явные целые `fh` и `fw`, сервер применяет их через
  `FontHeightPoints` и `TextProperties["FontWidth"]` без `FontScale` и возвращает точные `TextMetrics`/`Positions` —
  предпросмотр и финальный рендер совпадают без отката.
- `EzpxEditor.Apply`: `TextCanvasLayout.SyncBoundRect` перенесён после `EzpxTextProperties.Apply` и `switch`
  `FontScale`, иначе `BoundRect` пересчитывался по старому `FontWidth` до применения патча ширины знака.
- `ResizeScaleBounds` для `text` больше не ограничивает кегль дробным окном `MinCanvasFontMm..MaxCanvasFontMm`
  (0,8..30 мм): диапазон ресайза — нативный GoLabel 1..500 пт (TTF) и 1..10 (встроенный).
- Режим `fixed` для `bUseBlock`/`^V` и `MaxiCode` не менялся: 4 активных угловых квадратика, объект не тянется и не прыгает.
- Не проверено на физическом принтере.

## 1.0.42 — Точное покрытие векторного пути штрихкода на канве (2026-12-29)
- Причина жалобы «QR на листе отличается от настроек и GoLabel2»: канва рисует `<path data-barcode-vector>`, полученный трейсингом PNG (`VectorPathTrace`), а диалог настроек — сам PNG. Алгоритм слияния вертикальных отрезков ключировал их по `y0` и при сужении широкой полосы до короткой с тем же `y0` перезаписывал ключ в `next`, теряя старый длинный прямоугольник (`ContainsKey` оставался true). Для QR 1234 с модулем 5 терялось 1675 из 5800 чёрных пикселей (67 из 441 модулей).
- Активные отрезки теперь хранятся как экземпляры `Run` и сравниваются по ссылке (`ReferenceEquals`): продолжающийся отрезок переносится в `next` тем же экземпляром, любой другой завершается и выводится в `rects`. Путь остаётся в точках принтера, рисуется на канве вектором (без PNG `<image>`) и теперь совпадает с PNG диалога настроек и нашим растром печати по пикселям; параметры самого QR (`Multiple`, версия, ECC, маска, кодировка) не менялись.
- Регрессионные тесты `VectorPathTraceCoverTests` сверяют путь с исходными пикселями по порогу яркости (ровно 1 покрытие тёмных, 0 светлых) на синтетическом сужении полосы, QR 21×21 и 1D-штрихкоде с подписью.
- Не проверено на физическом принтере.

## 1.0.43 — Сверка прочих штрихкодов с настройками и GoLabel2 (2026-12-29)

- Проверены все 11 2D и 1D штрихкоды на шаблонах 9, 12 и 8: `<path data-barcode-vector>` на листе после исправления 1.0.42 совпадает с PNG диалога настроек на 100 % (71 из 71 кодов, `mism = 0`). Параметры кодирования QR, DataMatrix, MicroPdf417 (таблица `mpv`/`Mode`), Aztec (ECC/Format), HanXin (Encoding/ECC/Version), DotCode (`ModuleShape`: Circle=0, Square=1), MaxiCode (`Mode`/`SymbolCount`/`SymbolIndex`) и `Pdf417` (`Columns`/`Rows`/`ErrorCorrectionLevel`) сопоставлены с декомпилированным GoLabel2 — расхождений в самих настройках нет.
- Исправлены отличия геометрии растеризации `TwoDBarcode` от экранного рендера GoLabel2 (меняются сразу превью диалога, векторный `<path>` и растр Q, поэтому они остаются взаимно одинаковыми):
  - **PDF417:** GoLabel задаёт `BarWidth = Width/dpi`, `BarRatio = Height` (ветка EZPL; высота строки = `Height*Width` точек). Раньше мы рисовали строку высотой `Height` точек (на тестовом шаблоне 9 PDF417 `240x12` вместо `240x24`). Теперь `BuildSpec` задаёт `BarWidth`/`BarRatio` и `TryMeasure` использует единый масштаб `sx = sy` (как GDI у GoLabel). MicroPdf417 задаёт `BarRatio = Height/Width` — строка `Height` точек, размер не изменился.
  - **GS1 DataBar:** на экране GoLabel игнорирует XML `Height` и ставит `BarHeight = Narrow * mult` (`mult`: 33 Omnidir, 13 Truncated, 34 Stacked, 33 StackedOmnidir, 12 Limited, 34 Expanded/ExpandedStacked); `Height` используется только для параметра высоты команды EZPL `B5`. Раньше превью растягивалось в `Height` (`190x24` вместо `190x66` при Narrow=2). Теперь высота берётся из прямоугольников движка с `BarHeight = Narrow*mult` (размер зависит от конструкции символики, например у Stacked движок задаёт строки 5 модулей — как и сам `GetBarcodeImage` у GoLabel).
  - **GS1 Composite:** `BarHeight = Narrow*mult`, `BarRatio = 3.0`; общая высота включает блок CC, разделитель и линейный штрихкод (`200x86` для Omnidirectional CCA вместо сжатых ранее `200x66`, `ExpandedStacked CCA` — `202x162`). Растяжение `sy = barH/spanY` удалено.
  - **`SegmentsPerRow`** («Сег. На строку») раньше игнорировался превью/канвой/растром и передавался только в EZPL `B5`/`B6`. Добавлено поле `NeoEncodeOptions.SegmentsPerRow` (`T150.mth_896`): для DataBar ограничение `>20 -> 20` как у GoLabel, движок сам принимает только чётные 2..22 (иначе 4).
  - **DotCode Circle:** раньше круг рисовался диаметром `0.84 * модуль` с `AntiAlias`; теперь `FillEllipse` на полную ячейку модуля `(x, y, w, h)` при `SmoothingMode.None`, как в GDI-рендерере SDK.
- `ScaleToDots` для PDF417 меняет только `Width` (так как высота строки пропорциональна `Width*Height`, масштабирование обоих параметров на `k` давало бы `k^2` по высоте); у MicroPdf417 меняются оба. В подсказки полей `Height` GS1 добавлено пояснение.
- Известные осознанные отличия от экранного PNG GoLabel2 (на настройки символов не влияют): человекочитаемые подписи 2D (`MultiLineCaption` у HanXin/GS1 на экране) в наш превью не добавляются — для нативной печати подпись рисует принтер по параметру `cap` команд `B5`/`B6`, а для HanXin (нет нативной команды) при `CaptionAlignment != None` текст подписи на растре не выводится; белая тихая зона в превью не добавляется (`QuietZoneWidth = 0`); Micro QR в превью кодируется с указанной версией (как печатает EZPL), тогда как экран GoLabel2 ставит `MicroQRCodeVersion.Auto`; MaxiCode рисуется целочисленным шагом гексагонов (`7` точек при 203 dpi против дробного `7.03`), размер отличается на ~1 %.
- Регрессионные тесты `TwoDGoLabelGeometryTests` фиксируют размеры PDF417 (`240x24`, `360x54`), MicroPdf417 (`76x80`), GS1 DataBar (`190x66` и ширины при `SegmentsPerRow` 2/6), GS1 Composite (`200x86`), площадь DotCode Circle (~pi/4 от квадрата) и пиксельное покрытие `<path>` равное PNG.
- Не проверено на физическом принтере.

## 1.0.45 — Загрузка шрифтов в принтер и правки подписей/окна текста (2026-12-29)

- HanXin: ветка `BuildHanXinCaptionPlan` портирует `WindowTextBox` GoLabel (выбор `CaptionWidth` по `bSingleLine`/`bWrapBarCodeWidth`/атрибуту, `WrapText` по словам с переносом длинных слов, `WrapTextHeight` и шаг `LineHeight` по `LineSpacing`), поэтому ширина битмапа подписи (151/301/116/309 для соответствующих случаев) и высота текстового блока совпадают с оригинальным `QLabelSDK.dll`; высота символа остаётся нашей (115 точек против 130 у Neodynamic — геометрия символа не менялась).
- Aztec на боковой панели: `TwoDPanelRow` с `RadioMode` остаётся видом `"aztecRadio"` (совместимость с `TwoDPanelAndCaptionTests`), но рендерится `MudSwitch` (`data-aztec-switch`), а не `<input type="radio">`. Значение для невыбранных строк берётся из режима (`AztecDefaultForMode`: Percent→23, иначе 1), числовое поле имеет `@key=(RadioMode, selected)`, чтобы `MudNumericField` не держал старую 1 при переключении.
- Загрузка шрифтов в принтер: только локальный сервисный вызов (`[RemoteService(IsEnabled = false)]`, `[Authorize(SyncPermissions.Admin)]`), без открытого HTTP-endpoint. Пакеты TTF и таблиц формируются в `PrinterFontPackage` (байтовый формат `TTOTFontDialog.BtnOK_Click` и `FontTableDialog.BtnOK_Click`), передаются сырыми байтами `TcpClient` портом 9100 (или введённым портом) кусками по 1024 байта.
- Мягкие и азиатские растровые `.dat`: `FontFile.dll` из `C:\Program Files (x86)\GoDEX\GoLabel II` существует только 32-битная; её `CreateXXFontFile` внутри вызывает `ChooseFontW` и растеризует кодовые диапазоны (`0xA1A1..0xF7FE` и т.д.), поэтому генерация идёт в отдельном x86 PowerShell `-STA` с WinForms `Application.Run` (C# `FontGenRunner` из встроенного ресурса `fontgen-x86.ps1`): вызов на UI-потоке формы, сторожевой поток подтверждает `#32770` (`IDOK`) и закрывает диалог по таймауту 35–45 с. Важно для сессии 0 (хаб запущен задачей `GGA1C-Hub-Autostart` с `LogonType=S4U`): на неинтерактивной оконной станции `IsWindowVisible` для окна диалога возвращает `false`, поэтому фильтр по видимости не применяется (только свой PID + класс `#32770`), а кнопка OK нажимается через `BM_CLICK` (`GetDlgItem(h, 1)`) с дополнительным `WM_COMMAND/IDOK`. Проверено через живой хаб в сессии 0 на mock TCP `127.0.0.1` (мягкий ~3 с генерации, азиатский CN ~264 КБ с паузой 100 мс/КБ ~29 с общей передачи). Заголовок мягкого `.dat`: `
~MDELE,<L>

~J<L>
` (буква `J` — команда, следом буква слота `A..Z`). Таймаут `SendToPrinterAsync`: 10 с только на `ConnectAsync`, для каждого блока записи отдельный таймаут 30 с (чтобы 10-секундный лимит не обрывал длинные азиатские передачи). Проверка наличия шрифта в `InstalledFontCollection` выполняется до запуска DLL (при отсутствии — мгновенный отказ без диалога). Для JP список кандидатов `MS Mincho|MS Gothic|Yu Gothic` (на стенде `MS Mincho` нет, берётся `MS Gothic`). При `soft` `lfCharSet` для `CreateDownloadFontFile` = 1 (иначе генерируется пустой набор глифов на ~94 байта вместо ~10 КБ). `-ExecutionPolicy Bypass` не используется; процесс при таймауте убивается только по собственному PID; отправленные пакеты проверяются на локальном mock TCP 127.0.0.1, в реальный принтер из автотестов не отправляются.
- Реестр слотов в `C:\ProgramData\GGA1C.Sync\printer-font-slots.json` обновляется только после успешной TCP-передачи. Список азиатских шрифтов сокращён до 4 строк GoLabel `AZ1..AZ4` (`DownLoad_Asia_Font_1..4`), в списках TTOT/Character Set отображаются подписи `Built-in` и `TA: ...` из реестра.

## 1.0.44 — Перестройка боковой панели 2D, Aztec Rune, GS1 Composite и подписи (2026-12-29)

- Раскладка панели задана таблицей `TwoDProperties.PanelLayout(typeName)` (строки `TwoDPanelRow` видов `"fields"`, `"aztecRadio"`, `"gs1FontMode"`), рендерится в `TwoDFieldsEditor` при `Panel="true"`. Диалог двойного клика использует собственные фрагменты и `SymbologyPage`/`DialogTabs` — изменения панели на него не влияют, кроме общих исправлений в `FieldsFor` и движке.
- «Данные» передаётся внутрь `TwoDFieldsEditor` как `RenderFragment DataContent` и выводится строго между `AboveData` и `BelowData` (для 2D блокировка повторного вывода `@DataField` ниже остаётся через `IsTwoDShape`). «базовые параметры» — `MudText Typo.subtitle2 Class="mt-2"`, в точности как «Управление объектами».
- «без проб/0» — тот же ключ `bRemovePreZeroAndEmpty`, что и у 1D/текста (единое название «без проб/0» во всех строках «Управление объектами»), пишется дочерним элементом `<bRemovePreZeroAndEmpty>` и синхронизирует `raster.RemovePreZeroAndEmpty` (`AsElement = true`).
- Aztec ECC: правило чтения XML `ErrorCorrectionLevel` как у GoLabel `Load_ErrorCorrectionLevel`: 0 (и прочие несопоставленные) → Default, 1..99 (<100) → Percent, 101..104 → Compact (слой = `ecc-100`), 201..232 → Full (слой = `ecc-200`), 300 → Rune. При выборе Rune на панели, если текущие «Данные» не валидный номер 0..255 и данные не связаны с переменной, в «Данные» подставляется `"1"`. При невалидных «Данных» `NaturalDotSize` и `RenderBitmap` возвращают `null` (без исключения в UI), под «базовыми параметрами» показывается подсказка про 0–255. Rune кодируется `NeoEncodeOptions.AztecRune` (`mth_864`) + `AztecErrorCorrection=300` (`AztecFormat=0`), размер матрицы 15×15 модулей; нативная команда `Z` уходит с параметром `300` и строкой-номером руны, как в GoLabel `GetCmd_EZPL`.
- Переключатели «Встроенный шрифт» / «Системный» всегда оставляют включённым ровно один (`bBuiltinFont` = true/false). Для `GS1Composite` поле `bBuiltinFont` — наше дополнение (в стоковом `GS1Composite.xml` GoLabel его нет), по умолчанию `true`, пишется атрибутом XML (GoLabel `XmlSerializer` неизвестный атрибут игнорирует, круговой цикл EZPX сохраняется).
- Правило нативной/растровой печати (`TwoDBarcode.PrintsNative`) без вопроса `GraphicMode`:
  - DataMatrix — `CaptionAlignment == None` → `XRB`, иначе растр `Q` с подписью;
  - GS1DataBar — `bBuiltinFont == true` → `B5` с параметром выравнивания подписи `cap`, иначе растр `Q` с подписью выбранным системным шрифтом;
  - GS1Composite — `bBuiltinFont == true` → `B6`, иначе растр `Q` с подписью;
  - QRCode — `CaptionAlignment == None` и нет логотипа → `W`, иначе растр `Q` (логотип как и раньше); DotCode — `bBuiltinFont` (`B053` или `Q`); HanXin — всегда растр `Q` (нативной команды EZPL нет), теперь с цифрами/текстом подписи.
- Подпись в `TwoDBarcode`: `BuildCaptionPlan` + `ComposeCaption` считают размер и рисуют `System.Drawing` с `TextRenderingHint.SingleBitPerPixel` и `SmoothingMode.None` чёрным по белому на неповёрнутый битмап до `RotateFlip` (поэтому подпись поворачивается вместе с кодом). Для GS1 тексты повторяют GoLabel: `(01)` + `Gtin14` (дополнение нулями до 13 знаков + контрольный разряд весами 3,1,…), для Expanded — разбор AI в скобки `(AI)…`, для UPC/EAN/128 в составе Composite берётся первичная часть до `|`. Шрифт системной подписи читается из `<MultiLineCaption FontCmd="…">` (формат `Семейство,Кегль[,B][,I][,S][,U]`), выбор шрифта на панели идёт через `BarcodeCaptionFontDialog` и виртуальный ключ `CaptionFontCmd` в `TwoDProperties.Apply`/`Read` (в `FieldsFor` не включён, чтобы не менять проверку покрытия `SymbologyPage`). Порог тёмного пикселя `VectorPathTrace` совпадает с однобитовым текстом — `<path>`, превью диалога и растр `Q` идентичны по пикселям (проверено тестами точного покрытия).
- GS1 Composite: причина «не отрисовывается» — данные `0061414199999` не проходили `NeoEncoder.Encode` для 7,8,9,10 (`GS1UpcA`/`GS1UpcE`/`GS1Ean13`/`GS1Ean8`: нужны 11/6/12/7 знаков без контрольного разряда либо 12/7/13/8 с верным контрольным разрядом), исключение кодера перехватывалось как ошибка кодирования и давало `null`. Исправлено `SampleData`/`CompositeSampleData` (официальные Sample GoLabel), авто-подстановкой Sample при смене `Symbology` (только если нет связанных данных и текущие данные не кодируются), кнопкой Sample по текущему подвиду и подсказкой формата, когда код намеренно пуст/ошибочен. Для EAN/UPC `ApplyInvariants` принудительно держит `CaptionAlignment` в пределах `EffectiveOptions` (`CaptionJustifyOptions`).
- В диалоге 2D строки вида `check` на вкладке символов теперь рисуют общий `SwitchControl` (`twod-switch`, `MudSwitch`) вместо чекбоксов; `GraphicMode` удалён из `FieldsFor`/`SymbologyPage` DataMatrix и GS1DataBar. Из `TextObjectDetailsDialog` убран блок с кнопкой «Назад к настройкам» (переход в настройки по клику на «Содержание данных» сохранён, кнопка «Назад» в верхнем тулбаре остаётся); в `TwoDBarcodeDialog` её кнопка «Назад к настройкам» оставлена, так как в ТЗ речь шла только про редактор текста.
- Не проверено на физическом принтере.
## 1.0.46 — Единый блок шрифта, фиксированное «Данные» и шрифт Windows-текста в тулбаре (2026-12-29)

- Из всех трёх редакторов частей (`LinearBarcodeDialog`, `TwoDBarcodeDialog`, `TextObjectDetailsDialog`) удалены обе кнопки возврата («Назад к настройкам» и иконка `@Tool("icons_qlabel_undo", "Назад", ...)`); возврат к настройкам остаётся на корне дерева «Содержание данных» (`LeavePart`) и прямом переключении частей. Полю части добавлен класс `linear-part-editor` (`width:100%; box-sizing:border-box`) и `twod-full-input`.
- «Digital Link» → «Цифровая ссылка» (в `TwoDProperties.DialogTabs`, вкладке `dl` и legend в `TwoDBarcodeDialog`); блок логотипа переведён (`Логотип` / `Выбрать логотип` / `Очистить логотип`, кнопки получили `min-width:126px; width:auto` вместо `98px`, чтобы длинные русские подписи не обрезались). В `SymbologyPage("Aztec")` строка `CodePage` стоит перед строкой `check` `bECIC` — это зафиксировано unit-тестом.
- `BarcodeCaptionFontPicker` получил параметр `Disabled`: все его input/select и MudSwitch выключаются, контейнер получает класс `sync-font-grid-disabled` (opacity .56). Блок `<fieldset>` «Выбор системного шрифта» больше нигде не удаляется по `@if (!BuiltinFont)` — он всегда на месте. Для подписи GS1 DataBar/Composite в диалоге 2D шрифт подписи хранится в `CaptionFontCmd` через `TwoDProps.CaptionFontValues`/`MakeCaptionFontCmd` (виртуальный ключ `TwoDProperties.Apply`, не попадает в `FieldsFor`), `@key` пикера привязан к текущему `CaptionFontCmd`, чтобы пересоздавать внутренний черновик пикера при внешнем изменении.
- В боковой панели `TwoDFieldsEditor` строка `gs1FontMode` показывает «Встроенный шрифт» / «Системный шрифт» и кнопку «Шрифт» (`Disabled="@(Disabled || builtin)"` — кнопка не скрывается). В `TemplateEditor` блок «Данные» выводится сразу после строки X/Y (`@if (dataBelowCoordinates && Selected.ShowsData)`) и для 2D; из `TwoDFieldsEditor` убрано использование `DataContent` (сам параметр компонента оставлен с прежней проверкой null для обратной совместимости), поэтому верх блока «Данные» больше не зависит от количества строк `AboveData` конкретной 2D-символики. Проверка «Базовые параметры» относится только к `MudText` в 2D-панели (`EzpxFigureProperties.Basic` = «Базовый параметр» не менялся).
- 1D боковая панель: вместо `MudRadioGroup` два `MudSwitch` (`data-linear-font-switches="true"`, подписи «Встроенный» и «Системный»), взаимное отключение через `BuiltinFont = v || !HasFontMode(codeType)`. Поле `Шрифт` и кнопка «Выбрать шрифт» всегда отрисованы; при `BuiltinFont` или отсутствии `HasFontMode` выключены. «Печать встроенным шрифтом» DotCode — в `sync-prop-row sync-prop-row-single` (`grid-template-columns: minmax(0,1fr)`) с `white-space:nowrap` у подписи переключателя.
- Windows-текст (`WindowText`, `GdiWindowTextBox`, `WindowTextBox` — `EzpxTextProperties.IsWindowsText`) в верхнем тулбаре группы «Текст»: `IsTextSelected` включает эти типы (поэтому активны выравнивания, жирный/курсив/подчёркнутый, стиль), `FontFieldsAvailable` — для них без условия `FontIsTrueType` (для `Text` принтера проверка `FontIsTrueType` и защита `Locked` сохранены). Тулбар правит `FontFamily`/`FontHeightPoints`/`Bold`/`Italic`/`Underline`/`TextAlign`, которые попадают в `ChangedTextProperties` как ключи `FontFamily`, `FontSize`, `Alignment` (`Left`/`Center`/`Right`) и флаги `Bold`/`Italic`/`Underline`. Ключ `"TextAlign"` для боковой панели и диалога текста не перепутан с `"Alignment"`, который понимает `EzpxTextProperties.Apply`.
- В `EzpxTextProperties.Apply` для Windows-текста добавлены ветки `FontFamily`, `FontSize` (1..500 пт), `Bold`/`Italic`/`Underline`/`Strikeout` — они переписывают `FontCmd` (`Семейство,Кегль,Флаги B/I/U/S`), а не `FontHeight` (у Windows-текста `FontHeight` = нейтральный множитель 1000). Ветка `Alignment` разрешена также для `WindowText` (`Left`/`Center`/`Right`, `Distributed` только у `GdiWindowTextBox`), т.к. `WindowTextRaster` уже рисует по `shape.Alignment`; в тесте `Rejects_settings_of_other_text_types` негативный случай `WindowText`/`Alignment` заменён с `Left` на `Distributed`. В DTO `PrintTemplateEditorAppService` `FontHeightPoints`/`TextAlign`/`Bold`/`Italic`/`Underline` для Windows-текста читаются из `FontCmd` и `Alignment`, иначе открытие редактора давало ложное расхождение с `_savedShapes` (было `1f` вместо кегля). Живой пересчёт картинки на холсте — через `RefreshDataPreviewAsync` (превью эндпоинт перерисовывает растр при непустом `TextProperties`).
- Не проверено на физическом принтере.

## 1.0.47 — Единое окно настроек объектов (2026-12-30)

- **Правило дальнейшей доработки:** общие блоки окон настроек существуют в одной реализации. При правке/обновлении вида, полей или логики этих блоков менять ТОЛЬКО общие компоненты ниже; не копировать разметку или методы частей/дерева/шрифта/основных настроек в диалоги конкретных типов. Специфичные для вида вкладки и блоки остаются в самих диалогах (`LinearBarcodeDialog`, `TwoDBarcodeDialog`, `TextObjectDetailsDialog`) и не смешиваются с общими (в частности, «Шрифты» текста принтера не объединяются с «Текстом»; «Цифровая ссылка», «Настройки текстового поля», `fmt`, `filter`, `trunc` не объединяются между собой).
- Общие компоненты (`src/GGA1C.Sync.Blazor/Components/Pages/Settings/`, namespace `GGA1C.Sync.Blazor.Components.Pages`):
  - `ObjectSettingsShell.razor` — сетка окна (левая полоса вкладок + левое тело, правые «Содержимое данных» и «Предпросмотр»), показ `DataPartEditor` при выбранной части, возврат в корень по смене вкладки и фокус в поле части.
  - `SettingsDataPanel.cs` — единое состояние и операции частей данных (`Parts`, `SelectedIndex`, `BufferId`/`RecordIndex`/`Record`, `PartValues`, `DateFormat`/`TimeFormat`/`UseDisplayedValue`), колбэки `Preview` и `LeftPart`. `SymbologyItem` объявлен здесь же.
  - Уведомления перерисовки: клики/ввод внутри `DataContentPanel` и `DataPartEditor` сами перерисовывают только эти дочерние компоненты. Поэтому обе панели после каждой операции над `Panel` вызывают `EventCallback PanelChanged`, проброшенный через `ObjectSettingsShell` от диалога (`OnDataPanelChanged` — метод диалога, поэтому `InvokeAsync` вызывает `StateHasChanged` у диалога и обновляет `_png`/ветки вкладок/все параметры). Без этого клик по части менял `aria-pressed` в дереве, но `DataPartEditor` слева не появлялся.
  - `DataContentPanel.razor` — блок «Содержимое данных» (корень с подписью «Содержимое данных», список частей, 4 кнопки up/down/pencil/delete, строка вставки с меню для видов 2/3: «Вставить» и «Поле буфера…» только у вида 3). Метод `CloseMenu()` вызывается оболочкой по клику вне меню. Кнопки «Разбить GS1 AI» (`config_28`) в общем блоке нет.
  - `DataPartEditor.razor` — единый редактор части видов 1–7; дополнения передаются параметрами (`ShowControlTokens` + `ControlTokens` для 1D `UsesControlTokens`, `ShowCompositePipeHint` для 2D `GS1Composite`).
  - `SymbologyPanel.razor` — подблок «Символика» образца 1D: поиск (`Поиск`, `aria-label="Поиск символики"`) и открытый список `<select size="9" class="linear-barcode-symbols" aria-label="Символика">` (НЕ выпадающее меню). Показывается там, где вкладка «Символика» уже была и в ней есть список символики: 1D всегда (`EzpxBarcodeSymbologies.Options`, значения `Type.ToString()`), 2D `GS1DataBar`/`GS1Composite` (`Symbology` — опции DataBar / 13 опций DataBar+CC), 2D `Pdf417` (`Symbology` — PDF417/Macro PDF417; строка `Symbology` в цикле `symPage.Rows` диалога пропускается, чтобы поле не дублировалось). Остальные 2D рисуют прежние строки `SymbologyPage` без изменений; «Sample Data» над списком — где `symPage.SampleAndSymbologyAbove` (у Pdf417 не добавлялся).
  - `FontSettingsPanel.razor` — образец «Текст» GS1 Composite: `<fieldset data-twod-font-mode="true">` с переключателями «Встроенный шрифт» / «Системный шрифт» и `<fieldset data-twod-system-font="true">` «Выбор системного шрифта» (`BarcodeCaptionFontPicker`, серый класс `twod-font-picker-wrap is-disabled` и `Disabled` при встроенном шрифте или `!CanUseSystem`). Параметры `BuiltinFont`, `CanUseBuiltin`, `CanUseSystem`, `BuiltinFontChanged(bool)`, `Original`, `Changed`. Применение в:
    - 1D «Текст» — `CanUseBuiltin=true`, `CanUseSystem=HasFontMode(Type)`, ниже неизменное поле «Настройка кода» (выравнивание, компенсировать, задание встроенного размера); старые radio `name="linear-font"` удалены;
    - 2D `GS1DataBar`/`GS1Composite` «Текст» (`cap`) — над ним прежний fieldset «Выравнивание» (`CaptionAlignment`), `CaptionFontCmd` через `MakeCaptionFontCmd`/`CaptionFontValues` (диапазон кегля подписи 4..200);
    - `WindowText` «Текст» и поля (`WindowTextBox`/`GdiWindowTextBox`) «Текст» (id вкладки `"para"`, заголовок «Текст») — `BuiltinFont=false CanUseBuiltin=false CanUseSystem=true` (встроенный выкл и недоступен, системный вкл и заблокирован на системном, пикер активен); ниже неизменные «Настройка текста» (`FontRatio` через `FontWidth`/`FontHeight`, CharacterSpacing, Kerning, обрезка, иврит, угол) и «Интервал между абзацами». Старый `FontGroup()` удалён. Пикер пишет сразу `_values["FontFamily"/"FontSize"/"Bold"/"Italic"/"Underline"/"Strikeout"/"FontStyle"]` и вызывает один `PreviewAsync()` — НЕ через `MakeCaptionFontCmd` (иначе кегль >200 пт обрезался бы до 11). В `TextDialogProperties.ApplyValues` Windows-ветка `FontCmd` (`строки 646–655`) берёт `FontSize` 1..500 и пишет `Семейство,Кегль[,B][I][U][S]` через `SetFontCmdSem`/`BuildFontCmd`, `FontHeight` (=1000 у `WindowText`) не трогает.
  - `BasicSettingsPanel.razor` — «Основные настройки» (id `base` / 1D `_tab == 2`): `Имя объекта`, `Повернуть` (опции и формат значения передаёт диалог: для текста `DirectionOptions(TypeName)` с `"Angle0"` и т.д., для 1D/2D `"0"/"90"/"180"/"270"`), переключатели `Заблокировать объект`, `Не печатать объект`, `Центр при печати` (`ShowCenterOnPrint`), `Удалять пробелы и 0 перед серийным номером` (константа `BasicSettingsPanel.RemovePaddingLabel`). Специфичное ниже — через `ExtraRows` и `ExtraChecks`. В боковой панели `TemplateEditor.razor` остаётся краткое «без проб/0», и в `TwoDProperties.FieldsFor` `Label` поля `bRemovePreZeroAndEmpty` тоже остался «без проб/0».
- `BarcodeCaptionFontPicker` — тексты переключателей эффектов «Зачеркнутый» и «Подчеркнутый» (без «ё»). Добавлена синхронизация внешнего `Original` в `OnParametersSet` через ссылку `_appliedOriginal`: собственное эхо `Changed` не сбрасывает `_sizeText` и фокус при посимвольном наборе кегля, внешняя смена (`Original` другой ссылки) обновляет черновик пикера. Поэтому `@key` с кеглем в `FontSettingsPanel` не ставится. В `OnParametersSet` сравнение `Equals(Original, _appliedOriginal)` — ПО ЗНАЧЕНИЮ record (не `ReferenceEquals`: `TextFontDraft`/`CaptionFontDraft` создают новый DTO на каждый рендер). Пока поле кегля в фокусе (`_sizeFocused`), текст ввода вообще не перезаписывается из `Original` — иначе ограничение диапазона владельца (2D подпись 4..200 в `MakeCaptionFontCmd`) обрезает первую цифру при наборе «30» (3→4). Нормализация текста кегля под применённый `Original` делается на `@onblur` (`OnSizeBlur`), а при невалидном вводе на blur восстанавливается последний валидный `Original` и эмитится владельцу для снятия флага ошибки.
- Заголовки: 1D (двойной клик и новый штрихкод) — `TemplateEditor.Barcode.cs` `ShowLinearBarcodeDialogAsync` «Настройки 1D штрихкода»; 2D — `TemplateEditor.TwoD.cs` «Настройки 2D штрихкода» (без суффикса вида); текст — `TextDialogProperties.FormTitle` («Настройки текста шрифтами принтера», «Настройки текста шрифтами Windows», «Настройки текстового поля Windows» для обоих видов полей). Первая вкладка в `TwoDProperties.DialogTabs` — всегда «Символика». Вкладка текстовых полей `"para"` — «Текст».
- Из 1D-диалога удалены кнопка «Разбить GS1 AI», inline-панель и обработчики разбора GS1; `EzpxGs1Text` остаётся (используется энкодером GS1 и `BarcodeCompositionTests`).
- Геометрия в `sync-editor-viewport.css` (`.settings-shell-grid` и классы `.settings-shell-*`, `.settings-part-editor`, `.settings-part-textarea`): строка 1 — вкладки слева и пустой правый спейсер с одинаковым нижним padding 6px, поэтому верх левого блока контента и верх «Содержимого данных» всегда на одной Y. Строка 2 — `minmax(0, 1fr)`; ``.settings-preview-fieldset` фиксированной высоты (`flex: 0 0 auto`), `.linear-barcode-preview` внутри него — фиксированные 233px с `<img>` абсолютно центрированной (`position: absolute; inset: 0; margin: auto; max-width/height: 100%`), иначе `img { height: 100% }` из `.twod-barcode-dialog` раздувал бы превью. Строка сообщения `.linear-barcode-message` имеет фиксированную высоту 34px (2 строки по 16px + padding-top 2px, overflow hidden, полный текст в `title`), чтобы её появление/перенос не меняло высоту строки сетки. `.settings-part-editor` заполняет высоту левой колонки (`flex: 1 1 auto`), поэтому нижние края редактора части и «Предпросмотра» всегда совпадают. У `.settings-part-textarea` `resize: none !important`, `flex: 1 1 0; height: 0; min-height: 0` — размер textarea задаётся только контейнером и не зависит от ввода или длины сообщений. При ширине ≤700px сетка переходит в одну колонку.
- Тесты: обновлены ожидания заголовков/вкладок в `TextDialogPropertiesTests` и `TwoDDialogLayoutTests`; новый `UnifiedSettingsKeysAndRoundTripTests` проверяет, что ключи общих блоков меняют только целевые XML-узлы GoLabel2, `FontSize` 250 пт не обрезается до 11 и не пишет `FontHeight`, оба читателя `FontCmd` (`TextDialogProperties` и `EzpxTextProperties.WindowsFont*`) видят одно и то же, и значения переживают цикл `EzpxEditor.Save` → `EzpxEditor.Load`. Итого 762 теста `Printing.Tests` зелёные.
- Не проверено на физическом принтере.

## 1.0.48 — Правки по ревью единого окна (2026-12-30)

- Правило про общие блоки из 1.0.47 действует без изменений: правим только `Components/Pages/Settings/` и общий `wwwroot/sync-editor-viewport.css`.
- `FontSettingsPanel.razor` (1.0.48): пара переключателей работает как radio-группа с заблокированным активным состоянием:
  - «Встроенный шрифт»: `Value="@EffectiveBuiltin"`, `Disabled="@(EffectiveBuiltin || !CanUseBuiltin)"`;
  - «Системный шрифт»: `Value="@(!EffectiveBuiltin)"`, `Disabled="@(!EffectiveBuiltin || !CanUseSystem)"`;
  - `EffectiveBuiltin => CanUseBuiltin && BuiltinFont`. Активный переключатель нельзя выключить (Disabled), неактивный доступен для перехода в его режим, если `CanUseSystem`/`CanUseBuiltin` позволяют. ChinaPost (`CanUseBuiltin=true, CanUseSystem=false`, `BuiltinFont=true`): встроенный вкл+Disabled, системный выкл+Disabled, пикер серый. Чистый Windows-текст (`CanUseBuiltin=false, CanUseSystem=true`): встроенный выкл+Disabled, системный вкл+Disabled, пикер активен. Двухрежимные (1D с `HasFontMode`, GS1 DataBar/Composite `cap`): активный вкл+Disabled, другой выкл и доступен; клик по другому вызывает `BuiltinFontChanged(true/false)`.
- Геометрия рамок (`sync-editor-viewport.css`):
  - У fieldset с `<legend>` в Chrome видимая верхняя линия рамки проходит на ~8px ниже `getBoundingClientRect().top` (середина коробки legend высотой ~16.9px). Без legend рамка `.settings-data-fieldset` рисовала верхнюю линию на `rect.top`. Поэтому в `.settings-shell-rightbody .settings-data-fieldset` задан `margin-top: 8px` — видимая линия рамки попадает ровно на линию левых fieldset с legend (проверено пиксельным сканом скриншота: обе линии на одной Y). Класс `margin-top` не добавлять другим блокам — проверять именно видимую линию border-top пиксельным сканом, а не только rect.
  - `.settings-preview-fieldset`: `position: relative; display: flex; flex-direction: column; flex: 1 1 auto; min-height: 0; margin-bottom: 0 !important` — растягивается на остаток высоты `.settings-shell-rightbody` (grid row 2 растянута на высоту левой колонки), поэтому нижний край «Предпросмотра» всегда равен нижнему краю левого тела / `.settings-part-editor` без вычислений высот.
  - `.settings-preview-fieldset .linear-barcode-preview`: `flex: 1 1 auto; height: auto; min-height: 233px; max-height: none` (заменяет жёсткие 233px из 1.0.47) — белое поле заполняет рамку до внутреннего нижнего padding (8px), пустой полосы снизу нет. `img` остаётся `position: absolute; inset: 0; margin: auto; width/height: auto; max-width/max-height: 100%` — его размер не влияет на размер контейнера.
  - `.settings-preview-fieldset .linear-barcode-message`: абсолютно наложена (`position: absolute; left/right/bottom: 10px; max-height: 36px; background: rgba(255,255,255,.94); pointer-events: none`), `:empty { display: none }`. Полоса не занимает высоту в потоке и не двигает ни превью, ни textarea при появлении ошибки (полный текст в `title`).
- `DataContentPanel.razor` (1.0.48): в `.linear-barcode-actions` вместо `pencil` («Изменить») возвращена кнопка `@Tool("icons_qlabel_undo", "Назад", Panel.SelectedPart != null, LeavePartAsync)` (иконка `wwwroot/images/golabel-data/icons_qlabel_undo.png`). Метод `EditAsync` удалён как неиспользуемый; `EditPartAsync` оставлен для `@ondblclick` по части в списке. Порядок 4 кнопок: up, down, `icons_qlabel_undo` («Назад»), delete. Подпись корня дерева остаётся «Содержимое данных». `LeavePart()` сбрасывает `SelectedIndex = -1` и вызывает `LeftPart` (оболочка скрывает редактор части).
- `BasicSettingsPanel.razor` (1.0.48): порядок детей в `<fieldset class="twod-basic settings-basic-fieldset">` — `.twod-rows` (Имя/Повернуть) → `.twod-basic-checks` (общие переключатели) → `.settings-basic-extra-checks` (`ExtraChecks`) → `.settings-basic-extra-rows` (`ExtraRows`). Новые дополнительные поля ввода добавлять ТОЛЬКО в `ExtraRows` (вниз списка), дополнительные переключатели — в `ExtraChecks`.
  - Scoped-правила `.settings-basic-fieldset` в `sync-editor-viewport.css`: `display: flex; flex-direction: column; gap: 6px`; у `.twod-basic-checks` `margin: 0; margin-left: 0` (иначе отступ 2px смещает переключатели относительно подписей полей), у `ExtraChecks`/`ExtraRows`/`twod-switches-inline` `margin: 0`; `.settings-basic-extra-checks > div` и `.twod-switches-inline` — `flex-direction: column; align-items: flex-start; gap: 6px` (вертикально, друг под другом, включая `<span class="twod-switch-item">`); у `> .twod-rows` `gap: 6px`. Все вертикальные интервалы между строками и переключателями одинаковы (6px), без дополнительных зазоров между общими и дополнительными блоками. Неперекрывающиеся вкладки и «Шрифты» принтера не объединяются.
- Не проверено на физическом принтере.

## 1.0.49 — Порядок кнопок в «Содержимом данных» (2026-12-30)

- В `DataContentPanel.razor` в `.linear-barcode-actions` порядок кнопок теперь: `up` («Переместить вверх»), `down` («Переместить вниз»), `delete` («Удалить»), `icons_qlabel_undo` («Назад» — ПОСЛЕДНЯЯ кнопка в столбце). В 1.0.48 стрелка «Назад» ошибочно встала на третье место вместо «Удалить»; в исходном ряду GoLabel (`git show 2871317`) `icons_qlabel_undo` была последней (тогда пять кнопок с pencil третьим; pencil в 1.0.46/1.0.48 убран окончательно и не возвращается). Не менять этот порядок.
- Не проверено на физическом принтере.

## 1.0.50 — Чёткость превью штрихкодов (2026-12-30)

- Симптом после 1.0.48/1.0.49: подписи штрихкодов и полосы в окне предпросмотра «все пикселят». Растр диалога (`LabelPreview.RenderShapePng`) рендерится в точках принтера (`NarrowInPixel` — точки принтера), шрифт подписи рисуется GDI+ с `TextRenderingHint.AntiAlias` размером в 96-dpi эквиваленте (`emPixels = points * 96/72`). Менять DPI в `RenderShapePng` НЕЛЬЗЯ: `BarcodeEncoder.Encode` берёт `b.NarrowInPixel` (не масштабируется от параметра `dpi`), а пропорции букв/полос и эталонные тесты сломаются.
- Браузерная причина пикселения: на `.linear-barcode-preview img` стоит `image-rendering: pixelated` (ближайший сосед). С 1.0.47 картинка центрируется абсолютным позиционированием (`position: absolute; inset: 0; margin: auto; width: auto; height: auto`) — для растров нечётной ширины (например, 89px) центрирование даёт дробную позицию `x.5px`. Ближайший сосед при дробном смещении (и при любом нецелочисленном масштабе) выборочно дублирует/пропускает столбцы пикселей: 1px полосы сливаются или пропадают, сглаженные штрихи букв превращаются в рваные пиксели. Проверено скриншотами при DPR=1 на одном и том же месте и размере (`89×84` при `x=1135.5`): с `pixelated` полосы и «4321A» рваные, с `auto` — ровные и чёткие. Вариант растягивания `width:100%; height:100%; object-fit:contain` (подгонка под весь бокс) дал мыльные края текста от билинейного апскейла и касание краёв бокса — отклонён.
- Итоговое общее правило в `sync-editor-viewport.css` (менять только там, оно перекрывает и `.linear-barcode-preview img`, и `.twod-barcode-dialog .linear-barcode-preview img`):
  `.settings-preview-fieldset .linear-barcode-preview img { position: absolute; inset: 0; margin: auto; width: auto; height: auto; max-width: calc(100% - 16px); max-height: calc(100% - 16px); object-fit: contain; image-rendering: auto; }`
  - `image-rendering: auto` — обязателен для превью штрихкодов в диалогах, `pixelated` туда НЕ возвращать (палитры штриховки `.sync-hatch-swatch` в `global-styles.css` к этому не относятся и не трогаются);
  - `width/height: auto` + `max-*` — картинка показывается в натуральном размере 1:1 без увеличения мелкого растра, а при большем размере уменьшается плавно с внутренним белым полем 8px до рамки.
- Кэш-бастер в `App.razor`: ссылка на CSS жёстко содержала `?v=toolbar-groups-1`, поэтому правки одного только `sync-editor-viewport.css` могли не доходить до браузера с кэшем. При любой правке `sync-editor-viewport.css` менять `?v=` у этого `<link>` в `src/GGA1C.Sync.Blazor/Components/App.razor` (сейчас `?v=settings-preview-1050`).
- Геометрия из 1.0.48/1.0.49 не изменилась: высота поля превью по-прежнему задаётся контейнером (`flex: 1 1 auto; min-height: 233px`), `img` абсолютно позиционирован и не влияет на высоту бокса и textarea; сообщение ошибки остаётся наложением без высоты в потоке.
- Не проверено на физическом принтере.

## 1.0.51 — Предпросмотр 1D высокого разрешения, сабкоды и специальные блоки символик (2026-12-30)

- Чёткость подписей 1D в окне настроек обеспечивается разрешением исходного растра, а не только CSS: `BarcodeRaster.Render` получил необязательный параметр `renderScale` (по умолчанию `1f` — растр и пропорции печати/канвы/эталонных тестов побайтово прежние). При `renderScale < 0` выбирается целочисленный множитель `k` (3..16, длинная сторона ~1200 px, бюджет до 24 млн пикселей) и применяется `g.ScaleTransform(k, k)` при `SmoothingMode.None` для полос и прежнем `TextRenderingHint.AntiAlias` для текста. Целочисленность `k` важна: целочисленные координаты и ширины полос `BarcodePattern` умножаются на целое и не получают дробных рваных границ; браузер затем плавно уменьшает PNG в боксе предпросмотра с `image-rendering: auto`. Повышать параметр `dpi` для этого НЕЛЬЗЯ (`BarcodeEncoder` использует `b.NarrowInPixel` независимо от `dpi` — пропорции шрифта и точек сломаются).
- Предпросмотр в окне 1D вызывает `LabelPreview.RenderShapePng(..., barcodeRenderScale: -1f, transparentWhite: false)` только в `PrintTemplateEditorAppService.PreviewBarcode` (и редактирование, и новый штрихкод проходят через него). `transparentWhite: false` оставляет фон чисто белым без альфа-канала, чтобы плавное уменьшение в браузере не давало серой каймы вокруг сглаженных букв. Холст (`RenderPreviewAsync`/`RenderShapePng` с параметрами по умолчанию) сохраняет `MakeTransparent(Color.White)` и масштаб 1.
- Сабкоды существуют только у типов из `EzpxBarcodeText.UsesControlTokens`: `Code128Auto`, `Code128Subset`, `Code128CheckDigit` (все 6 знаков `<CR>`..`<FNC4>`) и `EAN128` / в списке «GS1-128» (только `<FNC1>`). Блок рисуется общим компонентом `Settings/DataPartEditor.razor` (класс `settings-part-has-tokens`): textarea фиксированной высоты 215px (вдвое меньше прежних ~418–442px), слева `.linear-subcode-buttons` — CSS grid на 2 столбца, справа `.linear-subcode-descriptions` — русские пояснения. В `Part.Value` по-прежнему дописывается сырой токен `<CR>` и т. д. (строковый формат EZPX не менялся), после чего вызывается `PanelChanged`.
- «Набор Code 128» (только `Code128Subset`) — зависимые `MudSwitch` (`data-subset-switch="A|B|C"`): активный `Value=true, Disabled=true` (как `FontSettingsPanel`), переключение через `OnSubsetSwitchAsync` меняет `Subset` и перерисовывает превью. Сохранены `Subset = "A"` по умолчанию и валидация DTO.
- Кнопка «Соотношение» (`.linear-barcode-ratio-toggle`) во всех 1D символиках: ширина 148px, высота 24px, прижата к левому краю своей ячейки сетки — соответствует ширине «узкая линия» (`input` 120px + отступ 4px + подпись единицы).
- DUN-14 ITF «Ограничительная рамка»: `.linear-bearer-fields` — 3 равные колонки с одинаковым зазором 10px, подписи сверху над `select` (`flex-direction: column`), ширина каждого `select` = ширине колонки (~156px), что больше ширины надписи «Свободная зона» и прежних 58px.
- EAN/UPC «Защитные полосы» и ISBT «ISBT»: вместо чекбоксов общие `MudSwitch` (`data-guard-custom-switch`, `data-isbt-checksum-switch`) внутри `.linear-inline-switch-row` (`justify-content: space-between`, без переноса) в одной строке с полем высоты/толщины. Прочие блоки `Check(...)` (например «Задать размер») не менялись.
- Всплывающие уведомления `Notify` (ABP `INotifier` → `MudSnackbar`) позиционируются правилом в `sync-editor-viewport.css` для `.mud-snackbar-location-bottom-right` / `.mud-snackbar-location-bottom-left`: `position: fixed` (от MudBlazor), `left: 0`, `bottom: 40px`, `width: 300px` — сразу над строкой `.sync-sidebar-version` (её верх ~1065px при высоте окна 1100px) и точно по ширине левого `MudDrawer` (`Width="300px"`). У самой `.mud-snackbar` сброшен `max-width` MudBlazor (500px). Правила с `body` и `!important` перекрывают класс расположения MudBlazor независимо от порядка загрузки тем.
- Обновлён кэш-бастер `?v=settings-1051` у `sync-editor-viewport.css` в `App.razor`.
- Не проверено на физическом принтере.

## 1.0.52 — Подписи на канве без пикселения, вид переключателей и вкладка fmt (2026-12-30)

- **Холст vs превью и печать.** Подписи 1D на холсте пикселились не из-за CSS и не из-за превью диалога (его супермасштаб 1.0.51 пользователь подтвердил), а потому что `PrintTemplateEditorAppService` трассировал растр масштаба 1 через `VectorPathTrace.FromPng` в `<path shape-rendering="crispEdges">` — сглаженные глифы превращались в ступенчатые пиксельные прямоугольники. Теперь и в начальной карте DTO, и в `RenderPreviewAsync` для `EzpxBarCode` с реально рисуемой подписью (критерий `HasCanvasCaption` повторяет `BarcodeRaster.Render`: `alignment != None` после почтового сдвига и `Symbology != FIM`) отдаётся прозрачный PNG `RenderShapePng(..., barcodeRenderScale: -1f, transparentWhite: true)` при `VectorPath = null, IsRaster = true`. Важно: `WidthDots`, `HeightDots`, `OffsetXDots`, `OffsetYDots` и `sizes`/`offsets` берутся из растра МАСШТАБА 1, а не из увеличенного PNG — иначе `BboxMm`/`frameX`/`frameY` и ресайз раздулись бы в k раз. 1D без подписи и все 2D по-прежнему идут через `VectorPathTrace` (полосы и модули остаются идеальными векторными прямоугольниками). Размер векторного DTO на холсте рисуется в `<image>` с `image-rendering: auto`. Печать и параметры `RenderShapePng` по умолчанию не менялись.
- **Переключатели MudBlazor и ловушка `opacity` на `:disabled`.** Нативный `<input class="mud-switch-input">` в MudBlazor скрыт через `opacity: 0` (но `appearance: auto` и размер 24×24 остаются). Правило `.sync-linear-barcode-dialog :disabled { opacity: .56; }` перекрывало `opacity: 0` у заблокированного (`Disabled=true`) включённого переключателя — поверх трека и ползунка отрисовывался серый нативный чекбокс с галочкой (из-за того что у нас зависимые свитчи активного варианта всегда `Disabled`, «ломались» именно включённые зависимые свитчи в 1D/2D/тексте, т. к. все три диалога имеют класс `sync-linear-barcode-dialog`). Правило сужено до `:is(button, select, textarea, fieldset):disabled` и текстовых `input` без checkbox/radio, а в конец CSS добавлена страховка `input.mud-switch-input, input.mud-checkbox-input, input.mud-radio-input { opacity: 0 !important; }`. Никогда не задавать `opacity` напрямую на скрытых input-ах MudSwitch/MudCheckBox/MudRadio.
- **Фиксация «Только встроенный шрифт»** в общем `Settings/FontSettingsPanel.razor`: `EffectiveBuiltin => CanUseBuiltin && (BuiltinFont || !CanUseSystem)`. Так даже если модель принесла `BuiltinFont=false` для символики без системного шрифта, визуально и логически выбран встроенный; активный переключатель `Disabled` (не выключается), системный тоже `Disabled`, а обработчики проверяют `value` и `CanUseSystem`. Вне зоны двойного клика (`TwoDFieldsEditor` в боковой панели `TemplateEditor.razor`, `gs1FontMode`) правки не делались по явному указанию пользователя менять только дабл-клик меню.
- **«Защитные полосы» и ISBT.** В `.linear-inline-switch-row` строка теперь `display: grid` с колонками `calc((100% - 8px) / 2) minmax(0, 1fr)` и `column-gap: 8px` — точно повторяет 2-колоночную сетку `.linear-barcode-fields` выше, поэтому левый край второй колонки (`x=739` при левом крае полей 491) в точности совпадает с левым краем блока «Узкая линия» и кнопки «Соотношение». Поле — `label:not(.mud-switch)` (помнить: сам `MudSwitch` в DOM тоже `<label>`, селектор `row > label` в тестах/скриптах легко путает их с хостом свитча — для CSS не проблема из-за `:scope` порядка, для JS-замеров использовать `label:not(.mud-switch)`): `flex-direction: row; align-items: center; min-height: 24px`. НЕ ставить label `line-height: 24px` — input наследует `line-height` через `font: inherit`, и при padding 2px+border 1px его высота становится 30px вместо 24px (исправлено явными `height: 24px; min-height: 24px` у input и `line-height: normal` у label). Высота инпута защитных полос 120px. Для ISBT свитч «Автоматическая контрольная сумма» шириной ~264px занимает колонку дальше `x=739` (`right≈755`), поэтому `.linear-isbt-inline-row` переведён на flex `justify-content: flex-start; column-gap: 10px` — блок «Толщина рамки» начинается примерно на `x=765` (ближе к центру и под блоком «Узкая линия»), input шириной 84px, весь блок заканчивается около `977.6` при внутренней правой границе fieldset 979. Специфичность правил label повышена до `.sync-linear-barcode-dialog .linear-*-inline-row > label`, чтобы перекрыть диалоговое `fieldset > label { display: block; margin-top: 4px }`.
- **«Основные настройки».** `.settings-basic-fieldset` рендерится только общим `Settings/BasicSettingsPanel.razor` внутри дабл-клик диалогов 1D/2D/текста (боковая панель `TemplateEditor` его не использует). Внутри него `.twod-row` переведён на `flex-direction: column; align-items: stretch; gap: 3px` — подпись сверху, само поле (`input`/`select`, ширина 100%) начинается слева ровно на левом краю переключателей ниже (`x=491`, где левый край `MudSwitch`, трек внутри Size.Small начинается на 7px правее — `x=498`).
- **Вкладка `fmt` («Форматировать настройки вывода», `TextObjectDetailsDialog`).** Список `text-format-type` заменён 8 зависимыми `MudSwitch` (`data-format-type-switch`, активный `Value=true, Disabled=true`, `OnFormatTypeSwitchAsync` вызывает прежний `SetFormatTypeAsync` с дефолтами P1..P4). Три чекбокса заменены `MudSwitch` через явные `Value`/`ValueChanged`, сохраняющие строковый формат значений `P1`/`P2` — `"1"` или `""` (НЕ использовать готовый `SwitchField`, он пишет `"true"`/`"false"` в `OnBoolValChanged`!). Пара радио `text-insert-hex` «Никто»/«Hex в Int» — два зависимых свитча с блокировкой неактивного родительского `InsertStr` (`Disabled` у активного включает `!FmtIs("InsertStr")`, чтобы оба были Disabled при выключенном InsertStr). Общая структура fieldset-ов вкладки и английская подпись `String Format` пока оставлены как были по прямой просьбе пользователя («структуру ... но это на потом»). `LegacyPrinterLengthDialog` и «Настройки страницы» в `TemplateEditor.razor` не тронуты.
- Тесты: `Printing.Tests` 764/764, `.mjs` 26/26, `EfCorePrintTemplatesTests` 31/31 (добавлен тест `CaptionedBarcodeCanvasDtoIsSupersampledRasterInLogicalBounds` в `PrintTemplatesTests`). Живая проверка Playwright на защищённых шаблонах через «Отмена» (без сохранения) подтвердила размеры и отсутствие квадрата с галочкой.
- Обновлён кэш-бастер `?v=settings-1052` в `App.razor`.
- Не проверено на физическом принтере.

## 1.0.53 — Единая подсветка переключателей, геометрия «Защитных полос»/ISBT и все команды «Доп. команды» (2026-12-30)

- **Единый стиль подсветки переключателей.** Все три диалога двойного клика (`LinearBarcodeDialog`, `TwoDBarcodeDialog`, `TextObjectDetailsDialog`) имеют класс `sync-linear-barcode-dialog`, поэтому общий блок CSS привязан к нему и НЕ затрагивает «Настройки страницы» или боковую панель. Цвет подсветки задан одной переменной `--sync-switch-on: var(--mud-palette-primary)` на `.sync-linear-barcode-dialog`; все правила цвета ползунка (`color` → `background-color: currentColor` у thumb) и трека (`background-color`) ссылаются только на неё. Кастомных правил трека/ползунка в проекте раньше не было — «подсветка как раньше» это штатный MudBlazor синий (`thumb` primary на треке primary с пониженной непрозрачностью). Сохранено глобальное `input.mud-switch-input, input.mud-checkbox-input, input.mud-radio-input { opacity: 0 !important; }` — никогда не задавать им opacity > 0 (иначе поверх рисуется серый нативный квадрат с галочкой).
- **Заблокированный включённый (`Value=true, Disabled=true`).** Штатный MudBlazor 9.7 на `.mud-switch-base.mud-switch-disabled` ставит `color: var(--mud-palette-gray-default) !important` (thumb серый `rgb(158,158,158)`) и на соседнем треке `opacity: .12 !important`. Мы перекрываем оба значения общими правилами `.sync-linear-barcode-dialog .mud-switch .mud-switch-base.mud-checked` и `... + .mud-switch-track` (`opacity: .42 !important`) на тот же `--sync-switch-on`, а поверх области трека/ползунка рисуем серую полупрозрачную пелену `.mud-switch.mud-disabled:has(.mud-switch-base.mud-checked) .mud-switch-span::after` (`inset: 20% 8% 20% 12%; border-radius: 999px; background: rgba(115,115,115,.34); pointer-events: none`). Это одно правило автоматически покрывает ВСЕ зависимые активные свитчи (шрифт, набор Code 128, fmt типы формата, Hex, IsbtAutoChecksum и др.) без дублирующих стилей по блокам. Нажатие по-прежнему не меняет значение (`Disabled`).
- **Причина «кружок превращается в прямоугольник на пол секунды» и мутной анимации.** Покадровая съёмка с замерами computed-стилей показала: (1) у `.mud-switch-track` `transition: background-color 150ms`, и при включении фон интерполируется от `rgba(0,0,0,.537)` до `rgb(89,74,226)` с интерполяцией альфы `0.537 → 1` — на середине перехода трек становится почти непрозрачной плотной полосой цвета ползунка и кружок сливается с ней в один прямоугольник-«пилюлю»; (2) на зависимых свитчах `Disabled` включается в том же рендере, что и `checked`, и thumb/трек перекрёстно меняют серые/лиловые оттенки с почти одинаковой яркостью; (3) рябь `.mud-ripple-effect` разворачивается ровно `.5s` и добавляет пятно вокруг ползунка. Лечение в едином блоке: у thumb `border-radius: 50% !important; transition: none !important`, у track `transition: opacity 120ms linear !important` (без анимации `background-color` — цвет переключается мгновенно, слайд ползунка остаётся 120ms через `transform`), фон `.mud-switch-base` всегда `transparent !important` (включая `:hover`/`:active`), `.mud-ripple-effect` скрыт `display: none`, квадратный `:focus-visible` outline с прозрачного input снят (при желании у кнопки свитча рисуется круглый outline через `:has(.mud-switch-input:focus-visible)`).
- **«Защитные полосы» и ISBT — геометрия 1.0.53.** В 1.0.52 подпись «Высота» стояла слева от input (`flex-direction: row`), из-за чего input уезжал с `x=739` на `x≈786`. В 1.0.53 в `.linear-guard-inline-row` и `.linear-isbt-inline-row` у `label:not(.mud-switch)` заданы `flex-direction: column; align-items: flex-start; line-height: normal; min-height: 0; gap: 3px` со специфичностью `.sync-linear-barcode-dialog ... > label` (чтобы перебить `fieldset > label { display: block; margin-top: 4px }`). У строки `align-items: end` (`flex-end` у ISBT) — свитч высотой 24px опущен ровно на высоту заголовка подписи и его центр совпадает с центром input (`switch.cy == input.cy`), а нижний отступ fieldset `8px` оставляет всё внутри рамки. Guard-строка остаётся grid-колонками `calc((100% - 8px)/2) minmax(0,1fr)` (начало колонки 2 `x=739` — ровно под «Соотношение» и «Узкую линию»), input `120×24`. У ISBT input теперь тоже `120×24` (было 84px); из-за длинной подписи свитча «Автоматическая контрольная сумма» поле начинается чуть правее узкой линии, но целиком внутри правой рамки — пользователь явно допустил смещение. Ловушка `line-height` остаётся в силе: не наследовать `line-height: 24px` в input, задавать `height: 24px; min-height: 24px` и `line-height: normal` у label. В JS-замерах выбирать `row.querySelector('label:not(.mud-switch)')`, т. к. сам `MudSwitch` — тоже `<label>`.
- **Все команды «Доп. команды» и модель хранения.** Список в GoLabel `InsertText._SpecialCharDict` — ровно 31 знак ASCII `0x01`–`0x1F` (`SOH`…`US`, без FNC); FNC1–4 жили в модальном `InsertTextDialog`. Мы выводим 31 знак в порядке GoLabel, а `<FNC1>`–`<FNC4>` добавляем ПОСЛЕ них — тогда первый ряд слева `<SOH>` `(0x01)`, справа `<STX>` `(0x02)` (как в примере пользователя), и старые FNC не теряются. Для `EAN128` оставлен только `<FNC1>` (`&G`); `UsesControlTokens` по-прежнему только для `Code128Auto`, `Code128Subset`, `Code128CheckDigit`, `EAN128` (на Code39Extended/2D блок не включался, их энкодеры `&S(n)` не понимают).
- **Почему хранение `&S(n)` для всех кодов 1–31, а не сырые байты.** GoLabel хранит в `Data` сырые байты ``…`` кроме `<LF>`/`<CR>` (`&S(10)`/`&S(13)`). В нашем `EzplJob.BarCodeCommand` сырые символы `< ' '` явно запрещены (бросают `Invalid` — защита потока EZPL от управляющих байтов и переносов строк). Поэтому `FromDisplay` хранит печатные `&S(n)` (расширение уже принятого в проекте соглашения `&S(10)`/`&S(13)`), `EzplJob` пропускает их штатно, а `BarcodeEncoder.Code128` перед кодированием декодирует `&S(n)` (n=1..31) через Regex обратно в `(char)n` (Codeword subset A = `c + 64`, авто-режим сам делает latch/shift в A). `ToDisplay` дополнительно понимает сырые байты `0x01`–`0x1F` и `<<US>` из чужих/импортированных файлов GoLabel. `EAN128` в `Translate` по-прежнему переводит только `<FNC1>`↔`&G`.
- **Вёрстка сетки команд.** Старые два раздельных контейнера (колонка кнопок слева и колонка описаний справа) заменены единым `.linear-subcode-grid` (`grid-template-columns: repeat(2, minmax(0,1fr))`) с элементами `.linear-subcode-item` (`<button>@token</button><span class="linear-subcode-label">описание (0xNN)</span>`). У элементов нет `<code>` с токеном и суффиксов «(CR, код 13)» — только чистое русское описание + ` (0xNN)`. Чтобы 18 строк не растягивали диалог за viewport, textarea оставлена `215px`, а `.linear-subcode-area` (`flex: 1 1 auto; min-height: 0; overflow: hidden`) и `.linear-subcode-grid` (`min-height: 0; overflow-y: auto`) ограничены оставшейся высотой левой панели — список прокручивается внутри fieldset. Клик по кнопке добавляет токен в конец `Part.Value` через `Panel.UpdateSelectedAsync` → `PanelChanged` (превью обновляется). Позиция вставки — как была (в конец поля, не `SelectionStart`).
- Скоуп: изменены только окна настроек по двойному клику и их общие блоки/конвертер текста штрихкода. `TemplateEditor.razor` («Настройки страницы»), `LegacyPrinterLengthDialog`, `TwoDFieldsEditor` не менялись. Тесты: `Printing.Tests` 772/772 (добавлен `BarcodeControlTokenTests` — 6 тестов; поправлен существующий тест не потребовался, `BarcodeCompositionTests` на `&G&S(13)...` проходит без изменений), `.mjs` 26/26, `EfCorePrintTemplatesTests` 31/31.
- Обновлён кэш-бастер `?v=settings-1053` в `App.razor`.
- Не проверено на физическом принтере.

### Дополнение: реальная причина «прямоугольника» у блокируемых свитчей

Проверка по кадрам с замером rect'ов и анализом пикселей скриншотов показала, что одной лишь цветовой анимации трека для пропадания прямоугольника недостаточно. У свитчей, которые при включении становятся `Disabled` (подмножества A/B/C Code 128, «Встроенный шрифт» и т. п.), MudBlazor снимает у `.mud-switch-base` класс `mud-ripple`, но оставляет внутри него `<span class="mud-ripple-effect mud-ripple-effect-expanding">` примерно на 1 с. Правило `:not(.mud-ripple):has(> .mud-ripple-effect)` (входит в бандл темы) ставит этому элементу `position: relative; overflow: hidden`. Внутри flex-контейнера `.mud-switch-span` (padding 7px) кнопка становится обычным flex-элементом: её статическая позиция x = 7px плюс `transform: translateX(20px)` даёт ползунок на смещении 32..46 вместо 25..39, высота кнопки схлопывается до 10px и `overflow: hidden` обрезает круг 14×14 до синего прямоугольника ~12×10, а трек сжимается `flex-shrink` с 30px до 6px. После удаления ripple-узла геометрия сама возвращается к норме — отсюда и «ломается на полсекунды», хотя `border-radius` всё это время был `50%`.

Лечение — только CSS в `sync-editor-viewport.css`: `.mud-switch-base` (и его `:hover`/`:active`/`:focus-visible`) внутри `.sync-linear-barcode-dialog .mud-switch` получает `position: absolute !important; top: 0 !important; left: 0 !important; overflow: visible !important;`. Тогда наличие ripple-узла не влияет ни на раскладку, ни на обрезку. Проверка в Playwright: на 120, 300, 700 и 1500 мс после клика `basePos = absolute`, высота 24px, трек 30px, а по пикселям снимка видимый синий круг 14.0×14.0 CSS px с заполнением bbox 0.80 (круг, не прямоугольник). Обычные неблокируемые свитчи (класс `mud-ripple` сохраняется) правило `:not(.mud-ripple)` не затрагивало.

## 1.0.59 — Правая колонка неподвижна во всех режимах; верх кнопок вровень с «Содержимым данных» без пустого поля (2026-12-30)

- **Что сломал 1.0.58 и почему вернулись ошибки прежних патчей.** В 1.0.58 для выравнивания верха кнопок с «Содержимым данных» «Содержимое данных» подняли на `275.9` только во вкладках настроек, а в редакторе частей оно осталось на `313.9` — правая колонка стала прыгать между режимами. Пользователь указал на две вещи: (1) «правая часть должна быть неизменна и находиться на одном месте, сейчас она елозит когда переходишь в режим редактора … и когда заходишь в содержимое данных»; (2) попытка просто вернуть `dataFs` на `313.9`, оставив кнопки на `275.9` — это «сделать патч 55 вместо 56, но без пробела сверху», где остаётся ступенька 38px между верхом кнопок и верхом «Содержимого данных» и пустое место над блоком данных.
- **Итоговая геометрия 1.0.59 — одна общая линия верха на `y = 283.94` для всех режимов:**
  - `rightbody` закреплён для ВСЕХ режимов `.settings-shell-grid` в `.sync-linear-barcode-dialog` (без `:has(.settings-shell-tabcontent)`): `grid-row: 1 / 3; margin-top: 0; min-height: 0`. Его прямоугольник всегда `y = 275.94, h = 525` (низ `800.94`). `.settings-data-fieldset` сохраняет свой штатный `margin-top: 8px` (НЕ обнуляется) → `dataFs` всегда `rect.y = 283.94` (`h = 214`), превью всегда `505.94..800.94`. Поскольку закрепление не зависит от высоты строки 1, правая часть не двигается ни при смене режима (вкладки ↔ часть данных ↔ корень «Содержимое данных»), ни при скрытии кнопок, ни при переносе 5 вкладок текста на 2 строки. Проверено сравнением полных rect-ов `rightbody`, `dataFs`, `preview`, `.linear-barcode-tree` — совпадают до сотых пикселя во всех состояниях.
  - Кнопки `.settings-shell-tabs` (при наличии кнопок в DOM: `:has(.settings-shell-tabs button)`) имеют `margin-top: 8px` (штатный старт сетки `275.9` + `8` = `283.9`, разница с `dataFs.rect.top` `283.94` составляет `0.04px` — меньше десятой пикселя, одна линия). Это ровно условие 1.0.56 (`btn.top == dataFs.top`), но вместо `margin-top: 38px` (пустое поле 38px под заголовком) сверху только `8px` обычного зазора. Меньше 8px брать нельзя: у редактора части fieldset с `<legend>` легенда не помещается под заголовком без наложения.
  - `leftbody` остаётся в строке 2 (`auto`): при 1 строке кнопок (`24px` + `padding-bottom: 6px` + `margin-top: 8px` = строка `38px`) `leftbody.y = 313.94` = низ кнопок (`307.9`) + **6px**; при 2 строках кнопок (окно текста) `leftY = 341.94` = низ последнего ряда (`335.9`) + **6px** (наложений нет). Высота диалога `621.89` и `cd = 0` во всех режимах (правый предпросмотр получил достаточную высоту от закреплённой колонки — прежние 7px прокрутки нет).
  - Редактор части данных: кнопки разделов скрыты (`.settings-shell-grid:has(.settings-part-editor) > .settings-shell-tabs { display: none; }`), а `.settings-shell-tabspacer` схлопнут (`min-height: 0; height: 0; padding-bottom: 0` — важно сбросить `padding-bottom`, иначе остаётся 6px). Тогда `leftbody` и `partFs` начинаются на `275.94`, легенда `<legend>` имеет `rect.y = 275.9` (ниже заголовка `titleBottom = 275.9`, текст легенды ниже), а видимая линия border-top рамки с легендой проходит на `284.0` — попиксельный скан скриншота дал одинаковые строки `[284.0, 284.5]` и у левой рамки редактора части (`x=600`), и у правой рамки «Содержимого данных» (`x=1150`). Т. е. в редакторе частей тоже нет пустого поля сверху и линия рамки вровень с «Содержимым данных», при неподвижной правой колонке.
- **Проверено вживую на хабе :5443 (1.0.59.0, `?v=settings-1059`).** Все проверки координат на 1D (вкладки «Символика», «Текст», «Основные настройки», часть «Текст», корень «Содержимое данных», переходы в обе стороны), 2D («Основные настройки» и геометрия DotCode) и текстовом диалоге (2 строки кнопок, переход в часть и обратно) прошли с допуском 0.2px (фактические отклонения 0.04px — округление субпикселей браузера); `rightKey` (все четыре rect-а правой колонки) совпал с точностью до 0.01px во всех переходах. Высота окна везде `621.89px`, `cd = 0`. «Основные настройки» прошли геометрию DotCode (`label.x = 491`, поле `x = 674` 305×24, свитчи `x = 491`). Скриншоты всех трёх режимов просмотрены визуально. Обновлён кэш-бастер `?v=settings-1059` в `App.razor`. Скоуп прежний: только меню двойного клика.
- Не проверено на физическом принтере.

## 1.0.58 — Кнопки вкладок вровень с «Содержимым данных» и без пустого поля под заголовком (2026-12-30)

- **Почему не подошли 1.0.56 и 1.0.57.** В 1.0.56 верх кнопок выровняли по «Содержимому данных» через `margin-top: 38px` на `.settings-shell-tabs` — это опустило кнопки на `313.9` и оставило пустое поле высотой 38px между названием окна (`низ заголовка = 275.9`) и кнопками/блоками. В 1.0.57 блок 1.0.56 просто удалили целиком — вернулась раскладка 1.0.55, где кнопки стояли на `275.9`, а «Содержимое данных» ниже них на `313.9` (не вровень). Пользователь явно уточнил: нужен **патч 1.0.56** (верх кнопок вровень с верхом «Содержимого данных»), **переделанный убиранием пустого поля между названием и активными блоками**.
- **Решение — поднять правый блок на линию кнопок, а не опускать кнопки вниз** (только CSS, селектор с двойным `:has(.settings-shell-tabcontent):has(.settings-shell-tabs button)` — только вкладки настроек и только при наличии кнопок):
  - `> .settings-shell-rightbody { grid-row: 1 / 3; margin-top: 0; min-height: 0; }` — правая колонка начинается от верха сетки (`275.9`, сразу под заголовком) и тянется до низа сетки (`800.9`) независимо от высоты строки 1. Пустой `.settings-shell-tabspacer` (`min-height: 30px`) остаётся в строке 1 позади неё и ничего не рисует.
  - `> .settings-shell-rightbody > .settings-data-fieldset { margin-top: 0; }` — убирает штатные 8px сверху, чтобы верх рамки «Содержимого данных» совпал с верхом кнопок ровно на `y = 275.9` (разница 0.0px). «Содержимое данных» поднято с `313.9` на `275.9` (−38px), низ правой колонки (`800.9`) и превью сохранены — превью получило дополнительную высоту вместо пустоты, поэтому даже у текстового диалога `cd = 0` (прежние 7px прокрутки ушли).
  - `.settings-shell-tabs` вообще без `margin-top` (`y = 275.9`, низ кнопок `299.9`, `padding-bottom: 6px`): строка 1 имеет высоту `30px` от кнопок, поэтому `leftbody` стоит на `305.9` — зазор под кнопками ровно **6px**, как в исходной сетке. Если вкладки переносятся на 2 строки (текстовый диалог, 5 кнопок: низ последней строки `327.9`), высота `auto` строки 1 растёт, и `leftbody` автоматически встаёт на `333.9` (те же 6px под последним рядом кнопок, без наложений), а `dataFs` благодаря `grid-row: 1 / 3` у `rightbody` остаётся на `275.9`.
  - В `@media (max-width: 700px)` добавлен сброс (`grid-row: auto; margin-top: 0` у `rightbody` и `margin-top: 8px` у `dataFs`).
- **Кнопки разделов в редакторе части данных скрываются.** `.settings-shell-tabs` («Символика / Текст / Основные настройки») в `ObjectSettingsShell.razor` рендерится всегда (с 1.0.47), в том числе поверх `.settings-part-editor`, когда пользователь открывает часть данных («Текст / Счётчик / Переменная / Дата / Время / Значение объекта / Поле базы»). По требованию пользователя в этом режиме кнопок быть не должно — добавлено `.sync-linear-barcode-dialog .settings-shell-grid:has(.settings-part-editor) > .settings-shell-tabs { display: none; }`. Кнопки убираются из раскладки, но строка 1 сетки остаётся высотой `30px` за счёт `.settings-shell-tabspacer { min-height: 30px; }`, поэтому `leftbody` остаётся на `305.9`, `partFs.y = 305.9` (видимая линия border-top с legend на `314.0`), а `dataFs` — на `313.9` (линия `314.0`): подтверждённое ранее выравнивание не сдвигается ни на пиксель. `.razor` не менялся (обработчик `SelectTabAsync`/`LeavePart` и возврат к настройкам по клику на вкладку раздела остаются в коде для остальных путей навигации).
- **Что не тронуто.** Редакторы частей данных (их позиции и размеры) и случай без кнопок вкладок не попадают под правила сдвига 1.0.58: там прежние `leftbody`/`partFs` на `305.9` и `dataFs` на `313.9` (видимые линии рамок `314.0` совпадают). Внутренняя раскладка «Основных настроек» из 1.0.55 (DotCode: подпись слева `x=491`, поле `x=674` 305×24, зазор 9px) и фиксированная высота окна `621.89px` из 1.0.54 сохранены.
- **Проверено вживую на хабе :5443 (1.0.58.0, `?v=settings-1058`, Playwright — 33 проверки, `TOTAL PROBLEMS: 0`).** 1D (вкладки «Символика», «Текст», «Основные настройки») и 2D («Символика», «Основные настройки»): `minBtnY = dataFs.y = titleBottom = 275.9`, `leftY = firstChildY = 305.9` (6px под кнопками), `h = 621.89`, `cd = 0`; «Основные настройки» прошли геометрию DotCode. Текстовый диалог (5 вкладок в 2 строки): `minBtnY = dataFs.y = 275.9`, `leftY = 333.9` (6px под нижним рядом `327.9`), `cd = 0`. Симуляция отсутствия кнопок в клиентском DOM: `leftY = 305.9`, `dataY = 313.9`. Редактор части «Текст»: `partY = 305.9`, `dataY = 313.9`, `btnY = 275.9` — без изменений. Отдаваемый сервером CSS и лог хаба (`ERR`/`FTL` = 0) проверены. Обновлён кэш-бастер `?v=settings-1058` в `App.razor`. Скоуп прежний: только меню двойного клика.
- Дополнительно проверено вживую после скрытия кнопок: в редакторе части «Текст» `.settings-shell-tabs` имеет `display: none` и высоту `0`, при этом `partFs.y = 305.9`, `dataFs.y = 313.9`, высота диалога `621.89`, `cd = 0`; скриншот проверен визуально.
- Не проверено на физическом принтере.

## 1.0.57 — Возврат исходных зазоров сверху меню вкладок (отмена сдвига 1.0.56) (2026-12-30)

- **Причина отмены.** Сдвиг кнопок `.settings-shell-tabs` на `margin-top: 38px` (1.0.56) для выравнивания их верха с верхней гранью «Содержимого данных» (`313.9`) создал между заголовком диалога и кнопками вкладок пустую полосу высотой ~38px. Пользователь отклонил этот вид («огромная пустая шапка сверху, исправь, чтобы были зазоры как раньше»). Правило: кнопки вкладок меню настроек должны стоять сразу под заголовком окна, без пустой шапки — их верх НЕ выравнивается по верху «Содержимого данных».
- **Что удалено.** Полностью убран блок правил 1.0.56 из `sync-editor-viewport.css` (оба селектора `:has(.settings-shell-tabcontent):has(.settings-shell-tabs button)` — `margin-top: 38px` у `.settings-shell-tabs`, `grid-row: 1 / 3; margin-top: 30px; min-height: 0` у `.settings-shell-rightbody` — и их сброс в `@media (max-width: 700px)`). Возвращена базовая сетка `ObjectSettingsShell` без переопределений позиций строк.
- **Что сохранено.** Постоянная высота окна `height: 525px` у `.settings-shell-grid` (диалог `621.89px`, из 1.0.54), прокрутка левой колонки `.settings-shell-leftbody { overflow-y: auto; }`, отдельный блок «Доп. команды» и пелена только на `data-switch-locked-permanent` (1.0.54), раскладка «Основных настроек» по образцу DotCode — подписи слева от полей на `x=491` вровень с переключателями, поля `x=674` 305×24, шаг 33px / зазор 9px (1.0.55).
- **Проверено вживую на хабе :5443 (1.0.57.0, `?v=settings-1057`, Playwright).** На 1D («ТЕСТ 53») вкладки «Символика», «Текст», «Основные настройки»: кнопки `y = 275.9` (низ `299.9`, сразу под заголовком диалога, низ которого `275.9`), контент `leftbody` на `305.9` (зазор под кнопками 6px, как раньше), «Содержимое данных» на `313.9`, высота диалога `621.89`, `cd = 0`. На 2D («Основные настройки») — те же `275.9 / 305.9 / 313.9`. В текстовом диалоге с переносом 5 вкладок на 2 строки кнопки тоже на `275.9`, контент на `333.9` (сразу под второй строкой кнопок), высота `621.89` (прежний `cd = 7` правого предпросмотра на этой вкладке остаётся как до 1.0.56 — высоту окна не растягивали). Редактор части «Текст» (`Panel.SelectedPart != null`) не менялся: `partFs.y = 305.9`, `dataFs.y = 313.9`, `btnY = 275.9`. Отдаваемый сервером CSS проверен: `margin-top: 38px` и селектора 1.0.56 нет, правила 1.0.55 и `height: 525px` на месте; в логе хаба `ERR`/`FTL` = 0. Обновлён кэш-бастер `?v=settings-1057` в `App.razor`. Скоуп прежний: только меню двойного клика.
- Не проверено на физическом принтере.

## 1.0.56 — Верх кнопок вкладок вровень с «Содержимым данных», редакторы частей не тронуты (2026-12-30)

- **Разграничение двух режимов `ObjectSettingsShell`.** Вкладки «Текст / Счётчик / Переменная / Дата / Время / Значение объекта / Поле базы» — это НЕ вкладки `.settings-shell-tabs`, а редакторы выбранной части данных `DataPartEditor` (рендерятся в `.settings-shell-leftbody` напрямую, когда `Panel.SelectedPart != null`, и `.settings-shell-tabcontent` в DOM при этом НЕТ). В них рамка `.settings-part-editor` с `<legend>` имеет `rect.y = 305.9`, а её видимая верхняя линия border-top проходит по пиксельному скану на `y = 314.0` — точно как у `.settings-data-fieldset` без legend (`rect.y = 313.9`, видимая линия `314.0`). Пользователь подтвердил, что это выравнивание правильное и его менять нельзя. Режим же «вкладки + настройки» — это `Panel.SelectedPart == null` (есть `.settings-shell-tabcontent`), где кнопки `.settings-shell-tabs button` стояли на `y=275.9` (на 38px выше «Содержимого данных» `313.9`), а настройки начинались на `305.9` — сильно выше блока данных.
- **Почему нельзя было просто сдвинуть строку 1 сетки.** В `.settings-shell-grid` (`grid-template-rows: auto minmax(0,1fr)`) и `.settings-shell-tabs`, и `.settings-shell-leftbody` (через строку 2), и `.settings-shell-rightbody` связаны общими строками: увеличение высоты строки 1 (`margin-top` у tabs) тянет вниз и `rightbody` вместе с `.settings-data-fieldset` — кнопки и блок данных просто поехали бы вниз вместе и никогда не выровнялись. Если же вкладки переносятся на 2 строки (текстовый диалог с 5 вкладками), фиксированный сдвиг `leftbody` перекрыл бы вторую строку кнопок.
- **Решение — только CSS с двойным `:has()`** (`sync-editor-viewport.css`, без правки `.razor`): селектор `.sync-linear-barcode-dialog .settings-shell-grid:has(.settings-shell-tabcontent):has(.settings-shell-tabs button)` срабатывает ТОЛЬКО в режиме вкладок настроек И только при наличии кнопок вкладок. Для него: `> .settings-shell-rightbody { grid-row: 1 / 3; margin-top: 30px; min-height: 0; }` закрепляет правую колонку от верхушки сетки независимо от высоты строки 1 (`top = 275.9 + 30 = 305.9`, `dataFs.top = 313.9`, `bottom = 800.9` — во всех диалогах одинаково, включая текстовый с переносом вкладок), а `> .settings-shell-tabs { margin-top: 38px; }` опускает кнопки на `y = 275.9 + 38 = 313.9` (попадает в `auto` строку 1, поэтому `leftbody` автоматически начинается под реальной нижней гранью ВСЕХ строк кнопок + `padding-bottom: 6px` = зазор 6px без наложений даже при 2 строках вкладок). Проверка вживую: `minBtnY = 313.9 == dataFs.y` (разница 0.0), `leftY = 343.9` (1 строка кнопок) и `371.9` (2 строки кнопок), `cd = 0` (даже 7px прокрутка правого предпросмотра на текстовой вкладке ушла), высота диалога `621.89px`.
- **Без кнопок вкладок и в редакторах частей** селектор не срабатывает → остаётся базовая раскладка: `leftbody` на `305.9` (строка 1 = 30px от `tabspacer`), `dataFs` на `313.9`. Проверено в Playwright двумя способами: (1) открытый редактор части «Текст» — `partFs.y=305.9`, `btnY=275.9`, `dataFs.y=313.9` (без изменений от эталона); (2) удаление кнопок из `.settings-shell-tabs` в клиентском DOM без сохранения — `leftbody.y` становится `305.9`, ровно как в редакторе части.
- Внутреннее выравнивание «Основных настроек» из 1.0.55 (подписи `x=491` вровень со свитчами, поля `x=674` 305×24, зазоры 9px) сохранено — сместилась только вертикальная стартовая позиция контента под кнопками. Для `@media (max-width: 700px)` добавлен сброс `grid-row: auto; margin-top: 0` у обоих правил, чтобы одноколоночная вёрстка не ломалась.
- Обновлён кэш-бастер `?v=settings-1056` в `App.razor`. Скоуп прежний: только меню двойного клика (`.sync-linear-barcode-dialog`), «Настройки страницы», `LegacyPrinterLengthDialog`, боковая панель не тронуты.
- Не проверено на физическом принтере.
- **Отменено в 1.0.57**: сдвиг `margin-top: 38px` кнопок вкладок создал пустую шапку над кнопками; кнопки возвращены на `y = 275.9`, зазоры прежние.

## 1.0.55 — «Основные настройки» по образцу строк «Символики» (DotCode) (2026-12-30)

- **Отмена ошибочной раскладки 1.0.52 «подпись над полем».** В 1.0.52 правило `.settings-basic-fieldset .twod-row { display: flex; flex-direction: column; align-items: stretch; gap: 3px; }` поставило подписи «Имя объекта»/«Повернуть» над полями. Пользователь разъяснил: «вровень с переключателями» означает совпадение ЛЕВОГО края подписей с левым краем переключателей при расположении подписи СПЕРЕДИ (слева от) поля, а образцом служит блок «Настройки символов» DotCode на вкладке «Символика».
- **Замеренная геометрия эталона DotCode (Playwright на `ТЕСТ 2D`).** Строка `.twod-row` — grid `minmax(128px, 175px) minmax(0, 1fr)`, `column-gap: 8px`, `align-items: center`, `row` `h=24px`; подпись `.twod-row-label` `x=491`, `w=175px`, `lh=16.25px`, `cy == input.cy` (`342.8` и `375.8`); поле `input`/`select` `x=674`, `w=305px`, `h=24px` (обе колонки `175 + 8 + 305 = 488px` внутри fieldset шириной 506px с внутренним отступом 9px от `x=482` до `x=491`). Переключатель `.twod-switches-inline` начинается на `x=491` (ровно левый край подписей, НЕ полей) и стоит НИЖЕ полей: первый свитч `top = row2.bottom + 9px` (`396.8 = 387.8 + 9`), вертикальный шаг строк/свитчей `33px` (24px строка + 9px зазор, у DotCode слагается из `row-wrap` margin `2px 0` + flex `gap 5px` = 9px).
- **Реализация только в CSS `.settings-basic-fieldset`** (`sync-editor-viewport.css`), разметка `BasicSettingsPanel.razor` не менялась (там `<label class="twod-row-label">` — селектор `.twod-row > label.twod-row-label { display: block; margin: 0; line-height: 1.25; }`, чтобы не словить блочные margin-правила label; для `span.twod-row-label` в `ExtraRows` достаточно общего `.twod-row-label`). Правила 1.0.55: `.settings-basic-fieldset .twod-row { display: grid; grid-template-columns: minmax(128px, 175px) minmax(0, 1fr); align-items: center; column-gap: 8px; row-gap: 0; margin: 0; }`, поля `.twod-row > input, .twod-row > select` — `width: 100%; height: 24px; min-height: 24px; box-sizing: border-box; margin: 0`. Гэпы внутри fieldset унифицированы в 9px: у самого fieldset, `.twod-rows` (и основного, и `.settings-basic-extra-rows`), `.twod-basic-checks` (включая `margin-left: 0`), `.settings-basic-extra-checks > div` и `.twod-switches-inline`. Проверено в Playwright: на 1D, 2D DotCode и текстовом диалоге подписи `x=491`, поля `x=674` (`305×24`), все свитчи `wrapX` и `labelMudX` = `491`, все вертикальные зазоры `9px`, высота диалога `621.89px`. Высота левой колонки и высота окна при этом не растут. В текстовом диалоге с 5 вкладками, которые переносятся на 2 строки, `.mud-dialog-content` имеет `cd ≈ 7px` из-за нижнего края ПРАВОЙ колонки «Предпросмотр» при фиксированной высоте сетки 525px — к левому блоку «Основные настройки» отношения не имеет (он заканчивается значительно выше низа левой колонки).
- Обновлён кэш-бастер `?v=settings-1055` в `App.razor`. Скоуп прежний: только меню двойного клика; «Настройки страницы», `LegacyPrinterLengthDialog`, `TwoDFieldsEditor` и боковая панель `.sync-editor-side` не тронуты (правила `.twod-row` там не перекрывались — изменения строго внутри `.settings-basic-fieldset`).
- Не проверено на физическом принтере.

## 1.0.54 — Пелена только на невключаемых/невыключаемых переключателях, отдельный блок команд с прокруткой и постоянная высота окна (2026-12-30)

- **Почему пелена в 1.0.53 была ошибкой на рабочих группах.** Правило пелены `.mud-switch.mud-disabled:has(.mud-switch-base.mud-checked) .mud-switch-span::after` цеплялось ко ВСЕМ `Disabled` включённым свитчам. А в MudBlazor у зависимых групп активный вариант всегда `Disabled` (чтобы его нельзя было снять, выбрав другой): подмножества Code 128 A/B/C, активный шрифт «встроенный» в паре со «системным», активный `data-format-type-switch` («Никто» и т. п.). В результате пользователь видел серый фильтр поверх рабочего переключателя, который при выборе другого варианта свободно меняет положение. Пользователь прямо отверг этот фильтр на рабочих свитчах.
- **Новый критерий пелены — `data-switch-locked-permanent="true"`.** CSS-селектор сужен до `.sync-linear-barcode-dialog .mud-switch.mud-disabled:has(.mud-switch-input[data-switch-locked-permanent="true"]):has(.mud-switch-base.mud-checked) .mud-switch-span::after`. Атрибут прокидывается через параметр `MudSwitch` (важно: `Class` у `MudSwitch` НЕ попадает на `<label class="mud-switch">`, а произвольные `data-*` попадают на вложенный `<input class="mud-switch-input">` — селектор обязан искать `:has(.mud-switch-input[data-...])`, а не `.mud-switch[data-...]`). Атрибут ставится только в общем `Settings/FontSettingsPanel.razor` по свойствам `BuiltinPermanentLocked => EffectiveBuiltin && !CanUseSystem` и `SystemPermanentLocked => !EffectiveBuiltin && !CanUseBuiltin` — то есть когда альтернативного режима нет вообще и переключатель никогда не изменит положение (проверено на `PostNet`: `HasFontMode` false → `CanUseSystem=false` → встроенный шрифт с пеленой поверх синего, системный OFF без пелены). У всех остальных свитчей атрибут `null` и `::after { content: none }`, включённый ползунок чисто синий `rgb(89,74,226)` из единой переменной `--sync-switch-on`. Правила `position: absolute !important; overflow: visible !important` у `.mud-switch-base` (фикс прямоугольника от ripple) и `opacity: 0 !important` у `input.mud-switch-input` не тронуты.
- **Отдельный блок «Доп. команды» и сортировка по столбцам.** В `DataPartEditor.razor` сетка команд перенесена изнутри `<fieldset class="settings-part-editor">` в соседний `@if (Part.Kind == 1 && ShowControlTokens) { <fieldset class="linear-subcode-fieldset"><legend>Доп. команды</legend>... }`. CSS: `.linear-subcode-fieldset { height: 210px; flex: 0 0 auto; display: flex; flex-direction: column; }`, `.linear-subcode-area` и `.linear-subcode-grid` с `flex: 1 1 auto; min-height: 0`. Порядок по столбцам: `grid-auto-flow: column; grid-template-columns: repeat(2, minmax(0,1fr));` плюс inline `style="grid-template-rows: repeat(@CommandRows, 24px)"`, где `CommandRows = Math.Max(1, (ControlTokens.Count + 1) / 2)` (= 18 для 35 команд). Тогда DOM-порядок `ControlTokens` (0..17 в первом столбце сверху вниз, 18..34 во втором) визуально идёт по столбцам: `<SOH>` в (col 1, row 1), `<STX>` строго под ним, `<DC3>` в начале второго столбца. Текстовое поле внутри блока части данных теперь тянется `flex: 1 1 0; height: 0; min-height: 0` и занимает оставшееся место над блоком команд.
- **Внутренняя прокрутка со видимой полосой (ловушка overlay-скроллбаров Chrome 159).** В системе включены накладные скроллбары: в покое `offsetWidth - clientWidth = 0`, а задание `scrollbar-color` отключает правила `::-webkit-scrollbar`. Видимая полоса шириной 15px гарантируется связкой `.linear-subcode-grid { scrollbar-width: auto; scrollbar-color: #8a8b93 #e6e6ea; scrollbar-gutter: stable; }` — замер даёт `sbW = 15` (`offsetWidth 488`, `clientWidth 473`). С учётом вычета 15px gutter ширина колонок уменьшается на ~7.5px — проверено вживую, что ни одна из 35 подписей `.linear-subcode-label` не переполняет свой `span` (`scrollWidth <= clientWidth + 1`) при `column-gap: 8px` и ширине кнопки 58px.
- **Постоянная исходная высота окна.** Причина растяжения окна с ~621.8px до 883.7px (≈1.42×) в 1.0.53: у `.settings-shell-grid` был только `min-height: 500px` и `height: auto`, поэтому строка `minmax(0, 1fr)` разрасталась под контент (список команд 483px + textarea 215px). Лечение: `.settings-shell-grid { height: 525px; }` (исходная естественная высота сетки была 524.9px; высота диалога = 621.8–621.89px), `.settings-shell-leftbody { overflow-y: auto; }`, а в `@media (max-width: 700px)` для одноколоночного режима задан сброс `.settings-shell-grid { height: auto; }`. В Playwright высота `.mud-dialog.sync-linear-barcode-dialog` строго `621.89px` и `scrollHeight - clientHeight == 0` у `.mud-dialog-content` для: 1D на `Code128Auto`/`EAN13`/`ISBT`/`Code128Subset`, редактора части 1 с блоком команд, вкладок «Основные настройки»/«Текст»; 2D («Символика»/«Цифровая ссылка»/«Основные настройки»); текстового диалога на всех 5 вкладках включая «Форматировать настройки вывода».
- Обновлён кэш-бастер `?v=settings-1054` в `App.razor`. Скоуп прежний: только меню двойного клика (`sync-linear-barcode-dialog`), «Настройки страницы», `LegacyPrinterLengthDialog` и `TwoDFieldsEditor` не менялись.
- Не проверено на физическом принтере.
