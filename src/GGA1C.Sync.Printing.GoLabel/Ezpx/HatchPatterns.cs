// Сгенерировано из GDI+ HatchBrush (8×8 пикселей, проба GenHatchPatterns): точные маски для векторной канвы.
// Не редактировать вручную: шаблон берёт те же имена HatchStyle, что EzpxFigureProperties.Hatches.
using System.Collections.Generic;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public static class HatchPatterns
{
    public static IReadOnlyDictionary<string, string> ForegroundPaths { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Horizontal"] = "M0 0h8v1h-8z", // ink 8/64
        ["Vertical"] = "M0 0h1v8h-1z", // ink 8/64
        ["ForwardDiagonal"] = "M0 0h1v1h-1zM1 1h1v1h-1zM2 2h1v1h-1zM3 3h1v1h-1zM4 4h1v1h-1zM5 5h1v1h-1zM6 6h1v1h-1zM7 7h1v1h-1z", // ink 8/64
        ["BackwardDiagonal"] = "M7 0h1v1h-1zM6 1h1v1h-1zM5 2h1v1h-1zM4 3h1v1h-1zM3 4h1v1h-1zM2 5h1v1h-1zM1 6h1v1h-1zM0 7h1v1h-1z", // ink 8/64
        ["LargeGrid"] = "M0 0h8v1h-8zM0 1h1v7h-1z", // ink 15/64
        ["DiagonalCross"] = "M0 0h1v1h-1zM7 0h1v1h-1zM1 1h1v1h-1zM6 1h1v1h-1zM2 2h1v1h-1zM5 2h1v1h-1zM3 3h2v2h-2zM2 5h1v1h-1zM5 5h1v1h-1zM1 6h1v1h-1zM6 6h1v1h-1zM0 7h1v1h-1zM7 7h1v1h-1z", // ink 16/64
        ["Percent05"] = "M0 0h1v1h-1zM4 4h1v1h-1z", // ink 2/64
        ["Percent10"] = "M0 0h1v1h-1zM4 2h1v1h-1zM0 4h1v1h-1zM4 6h1v1h-1z", // ink 4/64
        ["Percent20"] = "M0 0h1v1h-1zM4 0h1v1h-1zM2 2h1v1h-1zM6 2h1v1h-1zM0 4h1v1h-1zM4 4h1v1h-1zM2 6h1v1h-1zM6 6h1v1h-1z", // ink 8/64
        ["Percent25"] = "M0 0h1v1h-1zM4 0h1v1h-1zM2 1h1v1h-1zM6 1h1v1h-1zM0 2h1v1h-1zM4 2h1v1h-1zM2 3h1v1h-1zM6 3h1v1h-1zM0 4h1v1h-1zM4 4h1v1h-1zM2 5h1v1h-1zM6 5h1v1h-1zM0 6h1v1h-1zM4 6h1v1h-1zM2 7h1v1h-1zM6 7h1v1h-1z", // ink 16/64
        ["Percent30"] = "M0 0h1v1h-1zM2 0h1v1h-1zM4 0h1v1h-1zM6 0h1v1h-1zM1 1h1v1h-1zM5 1h1v1h-1zM0 2h1v1h-1zM2 2h1v1h-1zM4 2h1v1h-1zM6 2h1v1h-1zM3 3h1v1h-1zM7 3h1v1h-1zM0 4h1v1h-1zM2 4h1v1h-1zM4 4h1v1h-1zM6 4h1v1h-1zM1 5h1v1h-1zM5 5h1v1h-1zM0 6h1v1h-1zM2 6h1v1h-1zM4 6h1v1h-1zM6 6h1v1h-1zM3 7h1v1h-1zM7 7h1v1h-1z", // ink 24/64
        ["Percent40"] = "M0 0h1v1h-1zM2 0h1v1h-1zM4 0h1v1h-1zM6 0h1v1h-1zM1 1h1v1h-1zM3 1h1v1h-1zM5 1h1v1h-1zM7 1h1v1h-1zM0 2h1v1h-1zM2 2h1v1h-1zM4 2h1v1h-1zM6 2h1v1h-1zM1 3h1v1h-1zM3 3h1v1h-1zM7 3h1v1h-1zM0 4h1v1h-1zM2 4h1v1h-1zM4 4h1v1h-1zM6 4h1v1h-1zM1 5h1v1h-1zM3 5h1v1h-1zM5 5h1v1h-1zM7 5h1v1h-1zM0 6h1v1h-1zM2 6h1v1h-1zM4 6h1v1h-1zM6 6h1v1h-1zM3 7h1v1h-1zM5 7h1v1h-1zM7 7h1v1h-1z", // ink 30/64
        ["Percent50"] = "M0 0h1v1h-1zM2 0h1v1h-1zM4 0h1v1h-1zM6 0h1v1h-1zM1 1h1v1h-1zM3 1h1v1h-1zM5 1h1v1h-1zM7 1h1v1h-1zM0 2h1v1h-1zM2 2h1v1h-1zM4 2h1v1h-1zM6 2h1v1h-1zM1 3h1v1h-1zM3 3h1v1h-1zM5 3h1v1h-1zM7 3h1v1h-1zM0 4h1v1h-1zM2 4h1v1h-1zM4 4h1v1h-1zM6 4h1v1h-1zM1 5h1v1h-1zM3 5h1v1h-1zM5 5h1v1h-1zM7 5h1v1h-1zM0 6h1v1h-1zM2 6h1v1h-1zM4 6h1v1h-1zM6 6h1v1h-1zM1 7h1v1h-1zM3 7h1v1h-1zM5 7h1v1h-1zM7 7h1v1h-1z", // ink 32/64
        ["Percent60"] = "M0 0h3v1h-3zM4 0h3v1h-3zM1 1h1v1h-1zM3 1h1v1h-1zM5 1h1v1h-1zM7 1h1v1h-1zM0 2h1v1h-1zM2 2h3v1h-3zM6 2h2v1h-2zM1 3h1v1h-1zM3 3h1v1h-1zM5 3h1v1h-1zM7 3h1v1h-1zM0 4h3v1h-3zM4 4h3v1h-3zM1 5h1v1h-1zM3 5h1v1h-1zM5 5h1v1h-1zM7 5h1v1h-1zM0 6h1v1h-1zM2 6h3v1h-3zM6 6h2v1h-2zM1 7h1v1h-1zM3 7h1v1h-1zM5 7h1v1h-1zM7 7h1v1h-1z", // ink 40/64
        ["Percent70"] = "M1 0h3v1h-3zM5 0h3v1h-3zM0 1h2v1h-2zM3 1h3v1h-3zM7 1h1v1h-1zM1 2h3v1h-3zM5 2h3v1h-3zM0 3h2v1h-2zM3 3h3v1h-3zM7 3h1v1h-1zM1 4h3v1h-3zM5 4h3v1h-3zM0 5h2v1h-2zM3 5h3v1h-3zM7 5h1v1h-1zM1 6h3v1h-3zM5 6h3v1h-3zM0 7h2v1h-2zM3 7h3v1h-3zM7 7h1v1h-1z", // ink 48/64
        ["Percent75"] = "M1 0h3v1h-3zM5 0h3v1h-3zM0 1h8v1h-8zM0 2h2v1h-2zM3 2h3v1h-3zM7 2h1v1h-1zM0 3h8v1h-8zM1 4h3v1h-3zM5 4h3v1h-3zM0 5h8v1h-8zM0 6h2v1h-2zM3 6h3v1h-3zM7 6h1v1h-1zM0 7h8v1h-8z", // ink 56/64
        ["Percent80"] = "M0 0h3v1h-3zM4 0h4v1h-4zM0 1h8v1h-8zM0 2h7v1h-7zM0 3h8v1h-8zM0 4h3v1h-3zM4 4h4v1h-4zM0 5h8v1h-8zM0 6h7v1h-7zM0 7h8v1h-8z", // ink 60/64
        ["Percent90"] = "M0 0h8v3h-8zM0 3h4v1h-4zM5 3h3v1h-3zM0 4h8v3h-8zM1 7h7v1h-7z", // ink 62/64
        ["LightDownwardDiagonal"] = "M0 0h1v1h-1zM4 0h1v1h-1zM1 1h1v1h-1zM5 1h1v1h-1zM2 2h1v1h-1zM6 2h1v1h-1zM3 3h1v1h-1zM7 3h1v1h-1zM0 4h1v1h-1zM4 4h1v1h-1zM1 5h1v1h-1zM5 5h1v1h-1zM2 6h1v1h-1zM6 6h1v1h-1zM3 7h1v1h-1zM7 7h1v1h-1z", // ink 16/64
        ["LightUpwardDiagonal"] = "M3 0h1v1h-1zM7 0h1v1h-1zM2 1h1v1h-1zM6 1h1v1h-1zM1 2h1v1h-1zM5 2h1v1h-1zM0 3h1v1h-1zM4 3h1v1h-1zM3 4h1v1h-1zM7 4h1v1h-1zM2 5h1v1h-1zM6 5h1v1h-1zM1 6h1v1h-1zM5 6h1v1h-1zM0 7h1v1h-1zM4 7h1v1h-1z", // ink 16/64
        ["DarkDownwardDiagonal"] = "M0 0h2v1h-2zM4 0h2v1h-2zM1 1h2v1h-2zM5 1h2v1h-2zM2 2h2v1h-2zM6 2h2v1h-2zM0 3h1v1h-1zM3 3h2v1h-2zM7 3h1v1h-1zM0 4h2v1h-2zM4 4h2v1h-2zM1 5h2v1h-2zM5 5h2v1h-2zM2 6h2v1h-2zM6 6h2v1h-2zM0 7h1v1h-1zM3 7h2v1h-2zM7 7h1v1h-1z", // ink 32/64
        ["DarkUpwardDiagonal"] = "M2 0h2v1h-2zM6 0h2v1h-2zM1 1h2v1h-2zM5 1h2v1h-2zM0 2h2v1h-2zM4 2h2v1h-2zM0 3h1v1h-1zM3 3h2v1h-2zM7 3h1v1h-1zM2 4h2v1h-2zM6 4h2v1h-2zM1 5h2v1h-2zM5 5h2v1h-2zM0 6h2v1h-2zM4 6h2v1h-2zM0 7h1v1h-1zM3 7h2v1h-2zM7 7h1v1h-1z", // ink 32/64
        ["WideDownwardDiagonal"] = "M0 0h2v1h-2zM7 0h1v1h-1zM0 1h3v1h-3zM1 2h3v1h-3zM2 3h3v1h-3zM3 4h3v1h-3zM4 5h3v1h-3zM5 6h3v1h-3zM0 7h1v1h-1zM6 7h2v1h-2z", // ink 24/64
        ["WideUpwardDiagonal"] = "M0 0h1v1h-1zM6 0h2v1h-2zM5 1h3v1h-3zM4 2h3v1h-3zM3 3h3v1h-3zM2 4h3v1h-3zM1 5h3v1h-3zM0 6h3v1h-3zM0 7h2v1h-2zM7 7h1v1h-1z", // ink 24/64
        ["LightVertical"] = "M0 0h1v8h-1zM4 0h1v8h-1z", // ink 16/64
        ["LightHorizontal"] = "M0 0h8v1h-8zM0 4h8v1h-8z", // ink 16/64
        ["NarrowVertical"] = "M1 0h1v8h-1zM3 0h1v8h-1zM5 0h1v8h-1zM7 0h1v8h-1z", // ink 32/64
        ["NarrowHorizontal"] = "M0 0h8v1h-8zM0 2h8v1h-8zM0 4h8v1h-8zM0 6h8v1h-8z", // ink 32/64
        ["DarkVertical"] = "M0 0h2v8h-2zM4 0h2v8h-2z", // ink 32/64
        ["DarkHorizontal"] = "M0 0h8v2h-8zM0 4h8v2h-8z", // ink 32/64
        ["DashedDownwardDiagonal"] = "M0 2h1v1h-1zM4 2h1v1h-1zM1 3h1v1h-1zM5 3h1v1h-1zM2 4h1v1h-1zM6 4h1v1h-1zM3 5h1v1h-1zM7 5h1v1h-1z", // ink 8/64
        ["DashedUpwardDiagonal"] = "M3 2h1v1h-1zM7 2h1v1h-1zM2 3h1v1h-1zM6 3h1v1h-1zM1 4h1v1h-1zM5 4h1v1h-1zM0 5h1v1h-1zM4 5h1v1h-1z", // ink 8/64
        ["DashedHorizontal"] = "M0 0h4v1h-4zM4 4h4v1h-4z", // ink 8/64
        ["DashedVertical"] = "M0 0h1v4h-1zM4 4h1v4h-1z", // ink 8/64
        ["SmallConfetti"] = "M0 0h1v1h-1zM4 1h1v1h-1zM1 2h1v1h-1zM6 3h1v1h-1zM3 4h1v1h-1zM7 5h1v1h-1zM2 6h1v1h-1zM5 7h1v1h-1z", // ink 8/64
        ["LargeConfetti"] = "M0 0h1v1h-1zM7 0h1v1h-1zM2 0h2v2h-2zM6 2h2v2h-2zM3 3h2v2h-2zM0 4h2v2h-2zM0 7h1v1h-1zM4 6h2v2h-2zM7 7h1v1h-1z", // ink 24/64
        ["ZigZag"] = "M0 0h1v1h-1zM7 0h1v1h-1zM1 1h1v1h-1zM6 1h1v1h-1zM2 2h1v1h-1zM5 2h1v1h-1zM3 3h2v1h-2zM0 4h1v1h-1zM7 4h1v1h-1zM1 5h1v1h-1zM6 5h1v1h-1zM2 6h1v1h-1zM5 6h1v1h-1zM3 7h2v1h-2z", // ink 16/64
        ["Wave"] = "M3 1h2v1h-2zM2 2h1v1h-1zM5 2h1v1h-1zM7 2h1v1h-1zM0 3h2v1h-2zM3 5h2v1h-2zM2 6h1v1h-1zM5 6h1v1h-1zM7 6h1v1h-1zM0 7h2v1h-2z", // ink 14/64
        ["DiagonalBrick"] = "M7 0h1v1h-1zM6 1h1v1h-1zM5 2h1v1h-1zM4 3h1v1h-1zM3 4h2v1h-2zM2 5h1v1h-1zM5 5h1v1h-1zM1 6h1v1h-1zM6 6h1v1h-1zM0 7h1v1h-1zM7 7h1v1h-1z", // ink 12/64
        ["HorizontalBrick"] = "M0 0h8v1h-8zM0 1h1v3h-1zM0 4h8v1h-8zM4 5h1v3h-1z", // ink 22/64
        ["Weave"] = "M0 0h1v1h-1zM4 0h1v1h-1zM1 1h1v1h-1zM3 1h1v1h-1zM5 1h1v1h-1zM2 2h1v1h-1zM6 2h1v1h-1zM1 3h1v1h-1zM5 3h1v1h-1zM7 3h1v1h-1zM0 4h1v1h-1zM4 4h1v1h-1zM3 5h1v1h-1zM5 5h1v1h-1zM2 6h1v1h-1zM6 6h1v1h-1zM1 7h1v1h-1zM3 7h1v1h-1zM7 7h1v1h-1z", // ink 19/64
        ["Plaid"] = "M0 0h1v1h-1zM2 0h1v1h-1zM4 0h1v1h-1zM6 0h1v1h-1zM1 1h1v1h-1zM3 1h1v1h-1zM5 1h1v1h-1zM7 1h1v1h-1zM0 2h1v1h-1zM2 2h1v1h-1zM4 2h1v1h-1zM6 2h1v1h-1zM1 3h1v1h-1zM3 3h1v1h-1zM5 3h1v1h-1zM7 3h1v1h-1zM0 4h4v4h-4z", // ink 32/64
        ["Divot"] = "M3 1h1v1h-1zM4 2h1v1h-1zM3 3h1v1h-1zM0 5h1v1h-1zM7 6h1v1h-1zM0 7h1v1h-1z", // ink 6/64
        ["DottedGrid"] = "M0 0h1v1h-1zM2 0h1v1h-1zM4 0h1v1h-1zM6 0h1v1h-1zM0 2h1v1h-1zM0 4h1v1h-1zM0 6h1v1h-1z", // ink 7/64
        ["DottedDiamond"] = "M0 0h1v1h-1zM2 2h1v1h-1zM6 2h1v1h-1zM4 4h1v1h-1zM2 6h1v1h-1zM6 6h1v1h-1z", // ink 6/64
        ["Shingle"] = "M6 0h2v1h-2zM0 1h1v1h-1zM5 1h1v1h-1zM1 2h1v1h-1zM4 2h1v1h-1zM2 3h2v1h-2zM4 4h2v1h-2zM6 5h1v1h-1zM7 6h1v2h-1z", // ink 13/64
        ["Trellis"] = "M0 0h8v1h-8zM1 1h2v1h-2zM5 1h2v1h-2zM0 2h8v1h-8zM0 3h1v1h-1zM3 3h2v1h-2zM7 3h1v1h-1zM0 4h8v1h-8zM1 5h2v1h-2zM5 5h2v1h-2zM0 6h8v1h-8zM0 7h1v1h-1zM3 7h2v1h-2zM7 7h1v1h-1z", // ink 48/64
        ["Sphere"] = "M1 0h3v1h-3zM5 0h3v1h-3zM4 1h1v1h-1zM7 1h1v1h-1zM0 1h1v3h-1zM4 2h4v2h-4zM1 4h3v1h-3zM5 4h3v1h-3zM0 5h1v1h-1zM3 5h2v1h-2zM0 6h5v2h-5z", // ink 38/64
        ["SmallGrid"] = "M0 0h8v1h-8zM0 1h1v3h-1zM4 1h1v3h-1zM0 4h8v1h-8zM0 5h1v3h-1zM4 5h1v3h-1z", // ink 28/64
        ["SmallCheckerBoard"] = "M0 0h1v1h-1zM3 0h2v1h-2zM7 0h1v1h-1zM1 1h2v2h-2zM5 1h2v2h-2zM0 3h1v2h-1zM3 3h2v2h-2zM7 3h1v2h-1zM1 5h2v2h-2zM5 5h2v2h-2zM0 7h1v1h-1zM3 7h2v1h-2zM7 7h1v1h-1z", // ink 32/64
        ["LargeCheckerBoard"] = "M0 0h4v4h-4zM4 4h4v4h-4z", // ink 32/64
        ["OutlinedDiamond"] = "M0 0h1v1h-1zM6 0h1v1h-1zM1 1h1v1h-1zM5 1h1v1h-1zM2 2h1v1h-1zM4 2h1v1h-1zM3 3h1v1h-1zM2 4h1v1h-1zM4 4h1v1h-1zM1 5h1v1h-1zM5 5h1v1h-1zM0 6h1v1h-1zM6 6h1v1h-1zM7 7h1v1h-1z", // ink 14/64
        ["SolidDiamond"] = "M3 0h1v1h-1zM2 1h3v1h-3zM1 2h5v1h-5zM0 3h7v1h-7zM1 4h5v1h-5zM2 5h3v1h-3zM3 6h1v1h-1z", // ink 25/64
    };
}
