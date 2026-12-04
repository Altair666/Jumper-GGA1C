import { test } from 'node:test';
import assert from 'node:assert/strict';
import { frameGeometry, resizeFrame } from '../../src/GGA1C.Sync.Blazor/wwwroot/js/sync-editor-geometry.js';
import { ellipseContour, rectangleContour, resizedContourBox } from '../../src/GGA1C.Sync.Blazor/wwwroot/js/sync-editor-contour.js';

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
