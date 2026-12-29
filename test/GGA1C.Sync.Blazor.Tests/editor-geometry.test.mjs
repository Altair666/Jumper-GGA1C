import { test } from 'node:test';
import assert from 'node:assert/strict';
import { constrainFrameOrigin, frameGeometry, pickResizeHandle, placementFrame, resizeCursor, resizeFrame, resizeHandles, scaleAt } from '../../src/GGA1C.Sync.Blazor/wwwroot/js/sync-editor-geometry.js';

const rect = { x: 7, y: 11, w: 42, h: 26 };
const identities = { nw: 'se', n: 's', ne: 'sw', e: 'w', se: 'nw', s: 'n', sw: 'ne', w: 'e' };
const original = frameGeometry(rect, point => point);
const near = (a, b) => assert.ok(Math.abs(a - b) < 1e-8, `${a} != ${b}`);
const pointNear = (a, b) => { near(a.x, b.x); near(a.y, b.y); };

test('all visible handles follow their axes and preserve the original opposite anchor', () => {
    for (const [flipX, flipY] of [[1, 1], [-1, 1], [1, -1], [-1, -1]]) {
        for (const angle of [0, Math.PI / 2, Math.PI * .83]) {
            for (const zoom of [1.25, 4, 6]) {
                const project = ({ x, y }) => ({
                    x: 300 + zoom * (x * flipX * Math.cos(angle) - y * flipY * Math.sin(angle)),
                    y: 200 + zoom * (x * flipX * Math.sin(angle) + y * flipY * Math.cos(angle)),
                });
                const visible = frameGeometry(rect, project);
                pointNear(visible.center, project(original.center));
                const { left, right, top, bottom } = visible.bounds;
                const points = Object.values(visible.points);
                assert.equal(left, Math.min(...points.map(p => p.x)));
                assert.equal(right, Math.max(...points.map(p => p.x)));
                assert.equal(top, Math.min(...points.map(p => p.y)));
                assert.equal(bottom, Math.max(...points.map(p => p.y)));
                for (const [handle, opposite] of Object.entries(identities)) {
                    const picked = pickResizeHandle(visible, 'free', visible.points[handle]);
                    assert.equal(picked, handle);
                    const start = original.points[picked];
                    const result = resizeFrame(rect, picked, { x: 4, y: 5 }, 'free', { minimum: .25 });
                    const actual = project(scaleAt(start, result));
                    pointNear(actual, project({ x: start.x + ('ns'.includes(handle) ? 0 : 4), y: start.y + ('we'.includes(handle) ? 0 : 5) }));
                    pointNear(project(scaleAt(original.points[opposite], result)), visible.points[opposite]);
                }
            }
        }
    }
});

test('Alt keeps the center, Shift only affects corners, and crossing never inverts a figure', () => {
    const result = resizeFrame(rect, 'nw', { x: -9, y: -3 }, 'free', { minimum: .25, shift: true, alt: true });
    pointNear(result.anchor, original.center);
    near(result.kx, result.ky);
    const side = resizeFrame(rect, 'e', { x: 9, y: 90 }, 'free', { minimum: .25, shift: true, alt: true });
    near(side.kx, (42 + 18) / 42);
    assert.equal(side.ky, 1);
    const crossed = resizeFrame(rect, 'se', { x: -90, y: -100 }, 'free', { minimum: .25 });
    near(rect.w * crossed.kx, .25);
    near(rect.h * crossed.ky, .25);
    const stepped = resizeFrame(rect, 'se', { x: 10, y: 7 }, 'text', { minimum: .25, step: k => Math.round(k * 4) / 4 });
    assert.equal(stepped.kx, 1.25);
    assert.equal(stepped.ky, 1.25);
});

test('narrow frames omit overlapping handles and constrained shapes do not expose sides', () => {
    const tiny = frameGeometry(rect, ({ x, y }) => ({ x: x / 5, y: y / 5 }));
    assert.deepEqual(resizeHandles(tiny, 'free'), []);
    assert.equal(pickResizeHandle(tiny, 'free', tiny.center), null);
    assert.deepEqual(resizeHandles(original, 'uniform'), ['nw', 'ne', 'se', 'sw']);
    assert.deepEqual(resizeHandles(original, 'line-x'), ['w', 'e']);
    assert.deepEqual(resizeHandles(original, 'line-y'), ['n', 's']);
    assert.equal(pickResizeHandle(original, 'uniform', original.points.e), null);
    assert.equal(pickResizeHandle(original, 'free', { x: rect.x + 11, y: rect.y - 2 }), 'n');
    assert.equal(resizeCursor(original, 'e'), 'ew-resize');
    assert.equal(resizeCursor(frameGeometry(rect, ({ x, y }) => ({ x: -y, y: x })), 'e'), 'ns-resize');
    assert.equal(resizeCursor(frameGeometry(rect, ({ x, y }) => ({ x: -x, y })), 'nw'), 'nesw-resize');
});

test('placement produces native axis-aligned extents in every quadrant and about the center', () => {
    const origin = { x: 10, y: 20 };
    for (const sx of [-1, 1]) for (const sy of [-1, 1]) {
        const p = { x: origin.x + sx * 9, y: origin.y + sy * 5 };
        assert.deepEqual(placementFrame('rect', origin, p, {}), {
            x: Math.min(origin.x, p.x), y: Math.min(origin.y, p.y), w: 9, h: 5, vertical: false,
        });
        assert.deepEqual(placementFrame('ellipse', origin, p, { shift: true, alt: true }), {
            x: 1, y: 11, w: 18, h: 18, vertical: false,
        });
    }
    assert.deepEqual(placementFrame('line', origin, { x: 9, y: 24 }, { alt: true, lineThickness: 1 }), {
        x: 9.5, y: 16, w: 1, h: 8, vertical: true,
    });
    assert.deepEqual(placementFrame('line', origin, { x: 17, y: 21 }, { lineThickness: 1 }), {
        x: 10, y: 20, w: 7, h: 1, vertical: false,
    });
});

test('canvas resizing stops at the panel limits and keeps the frozen anchor', () => {
    const limits = { minX: .09 / rect.w, maxX: 104 / rect.w, minY: .09 / rect.h, maxY: 60 / rect.h };
    const config = { minimum: .25, limits };
    const grow = resizeFrame(rect, 'se', { x: 900, y: 900 }, 'free', config);
    near(rect.w * grow.kx, 104);
    near(rect.h * grow.ky, 60);
    pointNear(grow.anchor, original.points.nw);
    const shrink = resizeFrame(rect, 'nw', { x: 900, y: 900 }, 'free', config);
    near(rect.w * shrink.kx, .09);
    near(rect.h * shrink.ky, .09);
    pointNear(shrink.anchor, original.points.se);
    const side = resizeFrame(rect, 'e', { x: 900, y: 900 }, 'line-x', config);
    near(rect.w * side.kx, 104);
    assert.equal(side.ky, 1);
    const proportional = resizeFrame(rect, 'nw', { x: -900, y: -900 }, 'free', { ...config, shift: true, alt: true });
    near(proportional.kx, proportional.ky);
    near(rect.h * proportional.ky, 60);
    pointNear(proportional.anchor, original.center);
});

test('raster area is bounded during free and proportional resizing', () => {
    const config = { minimum: .25, limits: { minX: .1, maxX: 5, minY: .1, maxY: 5, maxArea: 4 } };
    const free = resizeFrame(rect, 'se', { x: 50, y: 500 }, 'free', config);
    near(free.kx * free.ky, 4);
    assert.ok(free.kx < free.ky);
    const uniform = resizeFrame(rect, 'se', { x: 50, y: 500 }, 'uniform', config);
    assert.equal(uniform.kx, 2);
    assert.equal(uniform.ky, 2);
    const side = resizeFrame(rect, 'e', { x: 900, y: 900 }, 'free', config);
    assert.equal(side.kx, 4);
    assert.equal(side.ky, 1);
});


test('canvas left and top are measured from rotated or centered frames, not their anchors', () => {
    const min = { x: 0, y: 0 }, max = { x: 104, y: 60 };
    const rect = { x: -10, y: 0, w: 20, h: 5 };
    for (const [rotate, expected] of [
        [p => p, { x: 10, y: 0 }],
        [p => ({ x: -p.y, y: p.x }), { x: 5, y: 10 }],
        [p => ({ x: -p.x, y: -p.y }), { x: 10, y: 5 }],
        [p => ({ x: p.y, y: -p.x }), { x: 0, y: 10 }],
    ]) {
        const { bounds } = frameGeometry(rect, rotate);
        const offset = { x: bounds.left, y: bounds.top };
        pointNear(constrainFrameOrigin({ x: -30, y: -40 }, offset, min, max), expected);
        pointNear(constrainFrameOrigin({ x: -30, y: 34 }, offset, min, max), { x: expected.x, y: 34 });
    }
    pointNear(constrainFrameOrigin({ x: -100, y: -100 }, min, min, max), min);
    pointNear(constrainFrameOrigin({ x: 150, y: 80 }, min, min, max), max);
});

test('rotated frame bounds follow the new scale during a resize', () => {
    const rotate = p => ({ x: 12 - p.x, y: 8 - p.y });
    const rect = { x: 0, y: 0, w: 10, h: 5 };
    const result = resizeFrame(rect, 'se', { x: 20, y: 10 }, 'free', { alt: false, minimum: .1 });
    const project = p => rotate(scaleAt(p, result));
    const origin = project({ x: 0, y: 0 });
    const { bounds } = frameGeometry(rect, project);
    pointNear(constrainFrameOrigin(origin, { x: bounds.left - origin.x, y: bounds.top - origin.y },
        { x: 0, y: 0 }, { x: 104, y: 60 }), { x: 30, y: 15 });
});

test("fixed resize mode keeps active corner handles and never behaves like none", () => {
    const geometry = frameGeometry({ x: 0, y: 0, w: 40, h: 30 }, p => ({ x: p.x * 10, y: p.y * 10 }));
    assert.deepEqual(resizeHandles(geometry, 'fixed'), ['nw', 'ne', 'se', 'sw']);
    assert.deepEqual(resizeHandles(geometry, 'none'), []);
    assert.equal(pickResizeHandle(geometry, 'fixed', geometry.points.se), 'se');
    assert.ok(resizeCursor(geometry, 'se').endsWith('-resize'));
});
