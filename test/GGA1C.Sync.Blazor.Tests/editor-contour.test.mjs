import { test } from 'node:test';
import assert from 'node:assert/strict';
import { frameGeometry, resizeFrame } from '../../src/GGA1C.Sync.Blazor/wwwroot/js/sync-editor-geometry.js';
import { ellipseContour, polygonContour, rectangleContour, resizedContourBox } from '../../src/GGA1C.Sync.Blazor/wwwroot/js/sync-editor-contour.js';

const near = (a, b) => assert.ok(Math.abs(a - b) < 1e-8, `${a} != ${b}`);
const parseBands = d => [...d.matchAll(/M([^ ]+) ([^h]+)h([^v]+)v([^h]+)h([^z]+)z/g)]
    .map(m => m.slice(1).map(Number));
const checkBands = (box, horizontal, vertical) => {
    const [top, bottom, left, right] = parseBands(rectangleContour(box, horizontal, vertical));
    assert.equal(top[3], horizontal);
    assert.equal(bottom[3], horizontal);
    assert.equal(left[2], vertical);
    assert.equal(right[2], vertical);
    near(top[1], box.y);
    near(bottom[1] + horizontal, box.y + box.h);
    near(left[0], box.x);
    near(right[0] + vertical, box.x + box.w);
};

test('native rectangular sides keep independent physical widths under side and corner gestures', () => {
    const box = { x: 16, y: 7, w: 60, h: 40 };
    for (const handle of ['nw', 'e', 's', 'se']) for (const alt of [false, true]) for (const shift of [false, true]) {
        const result = resizeFrame(box, handle, { x: 17, y: -11 }, 'free', { alt, shift, minimum: .25 });
        const after = resizedContourBox(box, result);
        checkBands(after, .5, 2);
        const frozen = p => ({ x: 20 - p.y, y: 30 - p.x });  // quarter-turn and reflection
        const first = frameGeometry(box, frozen), next = frameGeometry(after, frozen);
        const other = { nw: 'se', e: 'w', s: 'n', se: 'nw' }[handle];
        const a = alt ? first.center : first.points[other], b = alt ? next.center : next.points[other];
        near(a.x, b.x);
        near(a.y, b.y);
    }
});

test('a stroke larger than the box is not reduced; the opposite bands can overlap', () => {
    checkBands({ x: 4, y: 6, w: .25, h: .5 }, 2, 1);
    checkBands({ x: -0.5, y: 0, w: 1200, h: 800 }, .5, 2);
});

test('ellipse centerline uses a physical inset, not a scaled stroke; tiny boxes do not make invalid SVG', () => {
    assert.deepEqual(ellipseContour({ x: 1, y: 2, w: 30, h: 6 }, 2), {
        d: 'M30 5A14 2 0 1 1 2 5A14 2 0 1 1 30 5Z', cap: 'butt',
    });
    assert.deepEqual(ellipseContour({ x: 1, y: 2, w: 30, h: 1 }, 2), {
        d: 'M2 2.5L30 2.5', cap: 'round',
    });
    assert.deepEqual(ellipseContour({ x: 1, y: 2, w: 1, h: 1 }, 2), {
        d: 'M1.5 2.5L1.5 2.5', cap: 'round',
    });
});

test('polygonContour matches integer-dot EzpxPolygon.Vertices for all five shapes', () => {
    // box 20x30 mm at (2, 3), inset 2.54 mm (=2 dots at 203 dpi → xi=1 dot, half inset in dots).
    const dpm = 203, inset = 2.54, box = { x: 2, y: 3, w: 20, h: 30 };
    const xi = Math.trunc(inset * dpm / 2);
    const ww = Math.trunc((box.w - inset) * dpm - 1), hh = Math.trunc((box.h - inset) * dpm - 1);
    const hw = Math.trunc(ww / 2), halfH = Math.trunc(hh / 2);
    const expected = {
        Diamond: [[xi, xi + halfH], [xi + hw, xi], [xi + ww, xi + halfH], [xi + hw, xi + hh]],
        TriangleUp: [[xi + hw, xi], [xi, xi + hh], [xi + ww, xi + hh]],
        TriangleDown: [[xi, xi], [xi + ww, xi], [xi + hw, xi + hh]],
        TriangleLeft: [[xi + ww, xi], [xi, xi + halfH], [xi + ww, xi + hh]],
        TriangleRight: [[xi, xi], [xi + ww, xi + halfH], [xi, xi + hh]],
    };
    for (const [shapeType, pts] of Object.entries(expected)) {
        const d = polygonContour(shapeType, box, inset, dpm);
        const want = 'M' + pts.map(([px, py]) => `${Number((box.x + px / dpm).toFixed(6))} ${Number((box.y + py / dpm).toFixed(6))}`).join('L') + 'Z';
        assert.equal(d, want);
    }
    // Resized box recomputes vertices instead of stretching them by a matrix.
    const grown = polygonContour('TriangleUp', { x: 2, y: 3, w: 40, h: 60 }, inset, dpm);
    assert.notEqual(grown, polygonContour('TriangleUp', box, inset, dpm));
});
