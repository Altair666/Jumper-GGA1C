import { test } from 'node:test';
import assert from 'node:assert/strict';
import { resizeFrame, roundEven, textResizeSpec } from '../../src/GGA1C.Sync.Blazor/wwwroot/js/sync-editor-geometry.js';

const near = (a, b, eps = 1e-9) => assert.ok(Math.abs(a - b) < eps, `${a} != ${b}`);
const isInt = v => Number.isInteger(v);

test('roundEven совпадает с C# Math.Round по чётному (banker rounding)', () => {
    assert.equal(roundEven(101.5), 102);
    assert.equal(roundEven(102.5), 102);
    assert.equal(roundEven(103.5), 104);
    assert.equal(roundEven(78.94444), 79);
    assert.equal(roundEven(56.38888), 56);
});

test('TTF с нормальным соотношением: целый кегль пунктами, шаг привязки 1, FontWidth = FontHeight, симметрия', () => {
    const spec = textResizeSpec({ fh0: 20, fw0: 20, ttf: true, normalRatio: true, em0Dots: 56, dpi: 203 });
    assert.equal(spec.resizeKind, 'text');
    const rect = { x: 0, y: 0, w: 40, h: 8 };
    // Мелкое движение мыши на доли миллиметра даёт ровно +1 / -1 пункт, без дробных кеглей.
    const kFine1 = (40 + 0.15 * 20) / 40; // raw k чуть выше порога +1 пт
    const res = resizeFrame(rect, 'se', { x: rect.w * (kFine1 - 1), y: 0 }, spec.resizeKind, {
        minimum: 0.01, step: spec.step, limits: spec.limits,
    });
    const target = spec.fromFactors(res.kx, res.ky);
    assert.ok(isInt(target.fh) && isInt(target.fw));
    assert.equal(target.fh, target.fw);
    assert.notEqual(target.fh, 20);

    // Несимметричная по дельте мышь угловой ручки тоже даёт единый пункт, FH == FW.
    const res2 = resizeFrame(rect, 'se', { x: 14, y: 1.3 }, spec.resizeKind, {
        minimum: 0.01, step: spec.step, limits: spec.limits,
    });
    const t2 = spec.fromFactors(res2.kx, res2.ky);
    assert.ok(isInt(t2.fh) && t2.fh >= 1 && t2.fh <= 500);
    assert.equal(t2.fh, t2.fw);
    assert.ok(t2.fh > 20);

    // Шаг 1 пункт: между 28 и 29 нет промежуточных значений FontHeight.
    const seen = new Set();
    for (let k = 1; k <= 2; k += 0.0005) seen.add(spec.fromFactors(k, k).fh);
    for (let f = Math.min(...seen); f <= Math.max(...seen); f++) {
        if (f >= 20) assert.ok(seen.has(f), `пропущен целый пункт ${f}`);
    }

    // previewScales совпадает с метриками сервера: em1/em0 по вертикали и em1*sx1/(em0*sx0) по горизонтали.
    const s = spec.previewScales(t2.fh, t2.fw);
    const em1 = Math.max(1, roundEven(203 / 72 * t2.fh));
    near(s.ky, em1 / 56);
    near(s.kx, em1 / 56); // sx1 = FW/FH = 1, sx0 = 1

    // Пределы GoLabel 1..500 пт.
    assert.equal(spec.fromFactors(100, 100).fh, 500);
    assert.equal(spec.fromFactors(0.001, 0.001).fh, 1);
});

test('TTF с настраиваемым соотношением: независимые целые FontWidth и FontHeight по осям без симметрии', () => {
    const spec = textResizeSpec({ fh0: 20, fw0: 20, ttf: true, normalRatio: false, em0Dots: 56, dpi: 203 });
    assert.equal(spec.resizeKind, 'free');
    const rect = { x: 0, y: 0, w: 40, h: 8 };

    // Тянем в основном по горизонтали: ширина растёт целыми, высота остаётся целой и может не меняться.
    const resH = resizeFrame(rect, 'se', { x: 12, y: 0.4 }, 'free', {
        minimum: 0.01, step: spec.step, stepX: spec.stepX, stepY: spec.stepY, limits: spec.limits,
    });
    assert.notEqual(resH.kx, resH.ky); // kx и ky не склеены симметрией
    const tH = spec.fromFactors(resH.kx, resH.ky);
    assert.ok(isInt(tH.fh) && isInt(tH.fw));
    assert.ok(tH.fw > tH.fh, `горизонтальный зум должен вырасти сильнее: ${JSON.stringify(tH)}`);

    // Тянем в основном по вертикали: высота растёт сильнее ширины.
    const resV = resizeFrame(rect, 'se', { x: 1, y: 5 }, 'free', {
        minimum: 0.01, step: spec.step, stepX: spec.stepX, stepY: spec.stepY, limits: spec.limits,
    });
    const tV = spec.fromFactors(resV.kx, resV.ky);
    assert.ok(isInt(tV.fh) && isInt(tV.fw));
    assert.ok(tV.fh > tV.fw);

    // previewScales повторяет модель TTF сервера: ширина строки ~ em*sx = em*(FW/FH), высота ~ em.
    const p = spec.previewScales(30, 15);
    const em1 = Math.max(1, roundEven(203 / 72 * 30));
    near(p.ky, em1 / 56);
    near(p.kx, (em1 * (15 / 30)) / (56 * (20 / 20)));

    // Границы 1..500 для обеих осей.
    const clamped = spec.fromFactors(100, 0.0001);
    assert.deepEqual(clamped, { fh: 1, fw: 500 });
});

test('Встроенный шрифт: целые множители 1..10 по осям независимо (без симметрии)', () => {
    const spec = textResizeSpec({ fh0: 2, fw0: 2, ttf: false, normalRatio: true, dpi: 203 });
    assert.equal(spec.resizeKind, 'free');
    const rect = { x: 0, y: 0, w: 30, h: 10 };
    const r = resizeFrame(rect, 'se', { x: 25, y: 0.5 }, 'free', {
        minimum: 0.01, step: spec.step, stepX: spec.stepX, stepY: spec.stepY, limits: spec.limits,
    });
    const t = spec.fromFactors(r.kx, r.ky);
    assert.ok(isInt(t.fh) && isInt(t.fw));
    assert.ok(t.fw >= 1 && t.fw <= 10 && t.fh >= 1 && t.fh <= 10);
    assert.ok(t.fw > t.fh);
    assert.deepEqual(spec.fromFactors(50, 50), { fh: 10, fw: 10 });
    assert.deepEqual(spec.fromFactors(0.01, 0.01), { fh: 1, fw: 1 });
    assert.deepEqual(spec.previewScales(4, 3), { kx: 3 / 2, ky: 4 / 2 });
});
