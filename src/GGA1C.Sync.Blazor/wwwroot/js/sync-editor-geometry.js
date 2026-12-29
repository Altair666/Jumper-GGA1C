// Rectangle units are model mm, except when the supplied projection targets CSS pixels.
const positions = {
    nw: [0, 0], n: [.5, 0], ne: [1, 0], e: [1, .5],
    se: [1, 1], s: [.5, 1], sw: [0, 1], w: [0, .5],
};

export const HANDLE_PX = 6;
const MIN_CORNER_PX = 12;
const MIN_SIDE_PX = 20;
const EDGE_PX = 4;
const corners = ['nw', 'ne', 'se', 'sw'];
const edges = { n: ['nw', 'ne'], e: ['ne', 'se'], s: ['se', 'sw'], w: ['sw', 'nw'] };
const distance = (a, b) => Math.hypot(a.x - b.x, a.y - b.y);

export function frameGeometry(rect, project) {
    const points = Object.fromEntries(Object.entries(positions).map(([name, [u, v]]) =>
        [name, project({ x: rect.x + rect.w * u, y: rect.y + rect.h * v })]));
    const xs = corners.map(name => points[name].x), ys = corners.map(name => points[name].y);
    const left = Math.min(...xs), right = Math.max(...xs), top = Math.min(...ys), bottom = Math.max(...ys);
    return { points, bounds: { left, right, top, bottom }, center: { x: (left + right) / 2, y: (top + bottom) / 2 } };
}

// A rotated or aligned frame can begin before its native anchor. Honor both the native
// coordinate bounds and the left/top bounds of the visual frame (negative for embedded images).
export function constrainFrameOrigin(point, offset, minimum, maximum) {
    const bound = (value, inset, min, max) => Math.min(max, Math.max(min, min - inset, value));
    return {
        x: bound(point.x, offset.x, minimum.x, maximum.x),
        y: bound(point.y, offset.y, minimum.y, maximum.y),
    };
}

export function resizeHandles(geometry, kind) {
    if (!geometry || kind === 'none') return [];
    const { points } = geometry;
    const width = distance(points.nw, points.ne), height = distance(points.nw, points.sw);
    if (kind === 'line-x') return width >= MIN_CORNER_PX ? ['w', 'e'] : [];
    if (kind === 'line-y') return height >= MIN_CORNER_PX ? ['n', 's'] : [];
    const result = Math.min(width, height) >= MIN_CORNER_PX ? [...corners] : [];
    if (kind === 'free' && Math.min(width, height) >= HANDLE_PX * 2) {
        if (width > MIN_SIDE_PX) result.push('n', 's');
        if (height > MIN_SIDE_PX) result.push('e', 'w');
    }
    return result;
}

function edgeDistance(p, a, b) {
    const dx = b.x - a.x, dy = b.y - a.y;
    const t = ((p.x - a.x) * dx + (p.y - a.y) * dy) / (dx * dx + dy * dy);
    if (t <= 0 || t >= 1 || !Number.isFinite(t)) return Infinity;
    return Math.hypot(p.x - a.x - t * dx, p.y - a.y - t * dy);
}

export function pickResizeHandle(geometry, kind, p) {
    if (!geometry || kind === 'none') return null;
    const { points } = geometry;
    const handles = resizeHandles(geometry, kind)
        .map(handle => [handle, distance(p, points[handle])]).sort((a, b) => a[1] - b[1]);
    if (handles[0]?.[1] <= EDGE_PX + 1) return handles[0][0];
    if (kind !== 'free') return null;
    const width = distance(points.nw, points.ne), height = distance(points.nw, points.sw);
    // Leave the interior of a small object available for moving/selection.
    if (Math.min(width, height) < 40) {
        const inside = corners.map((name, i) => {
            const a = points[name], b = points[corners[(i + 1) % 4]];
            return (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
        });
        if (inside.every(v => v > 0) || inside.every(v => v < 0)) return null;
    }
    // Opposite edges must not both claim the same strip at very small zooms.
    const nearest = Object.entries(edges).filter(([side]) =>
        (side === 'n' || side === 's' ? height : width) >= EDGE_PX * 2)
        .map(([side, [a, b]]) => [side, edgeDistance(p, points[a], points[b])]).sort((a, b) => a[1] - b[1]);
    return nearest[0]?.[1] <= EDGE_PX ? nearest[0][0] : null;
}

export function resizeCursor(geometry, handle) {
    const { points } = geometry;
    const [u, v] = positions[handle];
    const w = distance(points.nw, points.ne), h = distance(points.nw, points.sw);
    const direction = axis => (w ? (points.ne[axis] - points.nw[axis]) * (u - .5) / w : 0)
        + (h ? (points.sw[axis] - points.nw[axis]) * (v - .5) / h : 0);
    const octant = Math.round(Math.atan2(direction('y'), direction('x')) / (Math.PI / 4));
    return ['ew-resize', 'nwse-resize', 'ns-resize', 'nesw-resize'][(octant + 4) % 4];
}

export function resizeFrame(rect, handle, delta, kind, { shift, alt, minimum, step, stepX, stepY, maxScale = 50, limits = {} }) {
    const [u, v] = positions[handle];
    const signX = 2 * u - 1, signY = 2 * v - 1;
    const center = alt ? .5 : null;
    const anchor = { x: rect.x + rect.w * (center ?? 1 - u), y: rect.y + rect.h * (center ?? 1 - v) };
    const factor = alt ? 2 : 1;
    const minX = limits.minX ?? Math.min(1, minimum / rect.w);
    const minY = limits.minY ?? Math.min(1, minimum / rect.h);
    const maxX = limits.maxX ?? maxScale, maxY = limits.maxY ?? maxScale;
    const clamp = (k, min, max) => min <= max ? Math.min(max, Math.max(min, k)) : 1;
    const area = limits.maxArea ?? Infinity;
    const rawX = 1 + delta.x * signX * factor / rect.w;
    const rawY = 1 + delta.y * signY * factor / rect.h;
    if (kind === 'uniform' || kind === 'text' || (shift && signX && signY)) {
        const raw = signX && signY ? Math.max(rawX, rawY) : signX ? rawX : rawY;
        const min = Math.max(minX, minY), max = Math.min(maxX, maxY, Math.sqrt(area));
        const k = clamp(raw, min, max);
        const scale = step ? clamp(step(k), min, max) : k;
        return { anchor, kx: scale, ky: scale };
    }
    let kx = signX ? clamp(rawX, minX, maxX) : 1;
    let ky = signY ? clamp(rawY, minY, maxY) : 1;
    // Независимые осевые шаги (зум ширины/высоты шрифта целыми ступенями без симметрии).
    if (stepX && signX) kx = clamp(stepX(kx), minX, maxX);
    if (stepY && signY) ky = clamp(stepY(ky), minY, maxY);
    if (kx * ky > area) {
        if (signX && signY) {
            const factor = Math.sqrt(area / (kx * ky));
            // Сохраняем обе минимальные стороны, если одна достигла границы раньше другой.
            kx = Math.max(minX, Math.min(kx * factor, area / minY));
            ky = Math.max(minY, Math.min(ky, area / kx));
        } else if (signX) kx = clamp(kx, minX, Math.min(maxX, area));
        else if (signY) ky = clamp(ky, minY, Math.min(maxY, area));
    }
    return { anchor, kx, ky };
}

export function scaleAt(point, { anchor, kx, ky }) {
    return { x: anchor.x + (point.x - anchor.x) * kx, y: anchor.y + (point.y - anchor.y) * ky };
}

export function placementFrame(kind, origin, current, { shift, alt, lineThickness }) {
    let dx = current.x - origin.x, dy = current.y - origin.y;
    if (kind === 'line') {
        const horizontal = Math.abs(dx) >= Math.abs(dy);
        if (horizontal) return {
            x: alt ? origin.x - Math.abs(dx) : Math.min(origin.x, current.x),
            y: origin.y - (alt ? lineThickness / 2 : 0),
            w: Math.abs(dx) * (alt ? 2 : 1), h: lineThickness, vertical: false,
        };
        return {
            x: origin.x - (alt ? lineThickness / 2 : 0),
            y: alt ? origin.y - Math.abs(dy) : Math.min(origin.y, current.y),
            w: lineThickness, h: Math.abs(dy) * (alt ? 2 : 1), vertical: true,
        };
    }
    if (shift) {
        const side = Math.max(Math.abs(dx), Math.abs(dy));
        dx = dx < 0 ? -side : side;
        dy = dy < 0 ? -side : side;
    }
    return {
        x: origin.x + (alt ? -Math.abs(dx) : Math.min(0, dx)),
        y: origin.y + (alt ? -Math.abs(dy) : Math.min(0, dy)),
        w: Math.abs(dx) * (alt ? 2 : 1), h: Math.abs(dy) * (alt ? 2 : 1), vertical: false,
    };
}

// Banker's rounding как у C# Math.Round(value) в TextCanvasLayout (em = round(dpi/72*FontHeight)).
export function roundEven(value) {
    const floor = Math.floor(value);
    const frac = value - floor;
    if (frac > 0.5) return floor + 1;
    if (frac < 0.5) return floor;
    return floor % 2 === 0 ? floor : floor + 1;
}

const fontIntUnit = (value, min, max) => Math.min(max, Math.max(min, Math.floor(value + 0.5)));

/**
 * Параметры жеста растягивания «Текста» принтера (1.0.41):
 * характеристики шрифта (FontHeight — пункты у TTF / множитель у встроенного, FontWidth — горизонтальный
 * зум) меняются только целыми значениями, шаг привязки = 1 (одна единица, не 0,25 мм и не дробный k).
 * - TTF с нормальным соотношением сторон (normalRatio, FontWidth == FontHeight): добавляется целое число
 *   пунктов кегля, FontWidth = FontHeight (как в GoLabel угловой ручкой и «Размер точки» в диалоге).
 * - TTF с настраиваемым соотношением (normalRatio=false): FontWidth и FontHeight растягиваются независимо
 *   целыми значениями по горизонтали и по вертикали, без симметрии kx == ky.
 * - Встроенный шрифт: целые множители 1..10 по осям независимо (в GoLabel у него нет NormalRatio).
 *
 * Возвращает чистые функции без DOM: fromFactors переводит масштаб жеста в итоговые целые fh/fw,
 * previewScales переводит (fh, fw) в точные экранные множители к исходному SVG, которые совпадают
 * с последующей серверной отрисовкой TextMetrics (em, sx = FW/FH, sy = 1 у TTF; sx = FW, sy = FH у встроенного).
 */
export function textResizeSpec({ fh0, fw0, ttf, normalRatio, em0Dots = 0, dpi = 203 }) {
    fh0 = Number.isFinite(fh0) && fh0 > 0 ? fh0 : 1;
    fw0 = Number.isFinite(fw0) && fw0 > 0 ? fw0 : 1;
    const maxUnit = ttf ? 500 : 10;
    const sym = !!(ttf && normalRatio);
    const baseX = sym ? fh0 : fw0, baseY = fh0;
    const minX = 1 / baseX, maxX = maxUnit / baseX;
    const minY = 1 / fh0, maxY = maxUnit / fh0;
    const limits = sym ? { minX, maxX, minY: minX, maxY: maxX } : { minX, maxX, minY, maxY };
    const stepX = k => fontIntUnit(baseX * k, 1, maxUnit) / baseX;
    const stepY = k => fontIntUnit(fh0 * k, 1, maxUnit) / fh0;
    const em0 = em0Dots > 0 ? em0Dots : Math.max(1, roundEven(dpi / 72 * fh0));
    return {
        resizeKind: sym ? 'text' : 'free',
        limits,
        step: stepX,
        stepX: sym ? null : stepX,
        stepY: sym ? null : stepY,
        fromFactors(kx, ky) {
            if (sym) {
                const unit = fontIntUnit(fh0 * kx, 1, maxUnit);
                return { fh: unit, fw: unit };
            }
            return { fh: fontIntUnit(fh0 * ky, 1, maxUnit), fw: fontIntUnit(fw0 * kx, 1, maxUnit) };
        },
        previewScales(fh, fw) {
            if (ttf) {
                const em1 = Math.max(1, roundEven(dpi / 72 * fh));
                const sx0 = fw0 / fh0, sx1 = fw / fh;
                return { kx: (em1 * sx1) / (em0 * sx0), ky: em1 / em0 };
            }
            return { kx: fw / fw0, ky: fh / fh0 };
        },
    };
}
