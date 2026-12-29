import { scaleAt } from './sync-editor-geometry.js';

// Move the contour's geometry in the frozen local frame. Never apply the resize
// matrix to the pen (or to the GDI hatch tile, whose pixels are printer dots).
export function resizedContourBox(box, result) {
    const { x, y } = scaleAt(box, result);
    return { x, y, w: box.w * result.kx, h: box.h * result.ky };
}

function band(x, y, w, h) {
    return w > 0 && h > 0 ? `M${x} ${y}h${w}v${h}h${-w}z ` : '';
}

export function rectangleContour({ x, y, w, h }, horizontal, vertical) {
    // Like GoLabel, the four strips have their full physical size. For tiny
    // boxes they can overlap; one path prevents their opacity from adding up.
    return band(x, y, w, horizontal) + band(x, y + h - horizontal, w, horizontal)
        + band(x, y, vertical, h) + band(x + w - vertical, y, vertical, h);
}

// Integer-dot geometry identical to EzpxPolygon.Vertices in C#.
export function polygonContour(shapeType, { x, y, w, h }, inset, dpm) {
    const xi = Math.trunc(inset * dpm / 2);
    const ww = Math.max(0, Math.trunc((w - inset) * dpm - 1));
    const hh = Math.max(0, Math.trunc((h - inset) * dpm - 1));
    const hw = Math.trunc(ww / 2), halfH = Math.trunc(hh / 2);
    let pts;
    switch (shapeType) {
        case 'TriangleUp': pts = [[xi + hw, xi], [xi, xi + hh], [xi + ww, xi + hh]]; break;
        case 'TriangleDown': pts = [[xi, xi], [xi + ww, xi], [xi + hw, xi + hh]]; break;
        case 'TriangleLeft': pts = [[xi + ww, xi], [xi, xi + halfH], [xi + ww, xi + hh]]; break;
        case 'TriangleRight': pts = [[xi, xi], [xi + ww, xi + halfH], [xi, xi + hh]]; break;
        default: pts = [[xi, xi + halfH], [xi + hw, xi], [xi + ww, xi + halfH], [xi + hw, xi + hh]]; break;
    }
    const num = v => Number(v.toFixed(6));
    return 'M' + pts.map(p => `${num(x + p[0] / dpm)} ${num(y + p[1] / dpm)}`).join('L') + 'Z';
}

export function ellipseContour({ x, y, w, h }, inset) {
    const cx = x + w / 2, cy = y + h / 2;
    const rx = Math.max(0, (w - inset) / 2), ry = Math.max(0, (h - inset) / 2);
    if (!rx || !ry) {
        return { d: `M${cx - rx} ${cy - ry}L${cx + rx} ${cy + ry}`, cap: 'round' };
    }
    const arc = `A${rx} ${ry} 0 1 1`;
    return { d: `M${cx + rx} ${cy}${arc} ${cx - rx} ${cy}${arc} ${cx + rx} ${cy}Z`, cap: 'butt' };
}
