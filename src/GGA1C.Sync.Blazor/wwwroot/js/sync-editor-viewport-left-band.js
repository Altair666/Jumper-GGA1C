import './page-setup.js';
import { rulerTicks } from './sync-editor-ruler.js';
import { constrainFrameOrigin, frameGeometry, HANDLE_PX, pickResizeHandle, placementFrame, resizeCursor, resizeFrame, resizeHandles, scaleAt } from './sync-editor-geometry.js?v=frame-bounds';

import { ellipseContour, polygonContour, rectangleContour, resizedContourBox } from './sync-editor-contour.js?v=polygon-hatch-1';

const editors = new WeakMap();
const ns = 'http://www.w3.org/2000/svg';
const labels = new Intl.NumberFormat('ru-RU', { useGrouping: false, maximumFractionDigits: 8 });
const positions = new Intl.NumberFormat('ru-RU', { useGrouping: false, maximumFractionDigits: 3 });
const inchLimits = new Intl.NumberFormat('ru-RU', { useGrouping: false, maximumFractionDigits: 4 });
const percentages = new Intl.NumberFormat('ru-RU', { style: 'percent', maximumFractionDigits: 1 });

function line(element, x1, y1, x2, y2) {
    for (const [name, value] of Object.entries({ x1, y1, x2, y2 })) element.setAttribute(name, value);
    element.setAttribute('visibility', 'visible');
}

function drawRuler(svg, horizontal, origin, scale, length, unit, minimum = 0) {
    const thickness = horizontal ? svg.clientHeight : svg.clientWidth;
    const edge = thickness - 1;
    const fragment = document.createDocumentFragment();
    const ticks = rulerTicks(origin, scale, length, unit, minimum);
    let marks = '', zero = '';
    for (const { position, value, size, start } of ticks) {
        const mark = horizontal ? `M${position} ${edge} v-${size}` : `M${edge} ${position} h-${size}`;
        if (value === 0) zero = mark;
        else marks += mark;
        if (value === null) continue;
        const text = document.createElementNS(ns, 'text');
        text.setAttribute('class', 'sync-ruler-label');
        const format = start && unit === 'dot' ? positions : start && unit === 'inch' ? inchLimits : labels;
        text.textContent = format.format(value);
        if (horizontal) {
            // The endpoint may be closer than the regular label spacing. Move its
            // caption, not its tick or the zero, if the captions would touch.
            let labelBefore = false, lowerRow = false;
            if (start) {
                const next = ticks.find(tick => !tick.start && tick.value !== null);
                const labelExtent = text.textContent.length * 6 + 3;
                const crowded = position + labelExtent > (next?.position ?? length);
                labelBefore = crowded && position >= labelExtent;
                lowerRow = crowded && !labelBefore;
            }
            text.setAttribute('x', position + (labelBefore ? -3 : 3));
            text.setAttribute('y', lowerRow ? 25 : 11);
            if (labelBefore) text.setAttribute('text-anchor', 'end');
        } else {
            text.setAttribute('transform', `translate(11 ${position + 3}) rotate(-90)`);
            text.setAttribute('text-anchor', 'end');
        }
        fragment.append(text);
    }
    for (const [marksPath, className] of [[marks, 'sync-ruler-ticks'], [zero, 'sync-ruler-ticks is-zero']]) {
        if (!marksPath) continue;
        const path = document.createElementNS(ns, 'path');
        path.setAttribute('d', marksPath);
        path.setAttribute('class', className);
        path.setAttribute('fill', 'none');
        fragment.prepend(path);
    }
    svg.firstElementChild.replaceChildren(fragment);
}

function svgElement(tag, attributes) {
    const element = document.createElementNS(ns, tag);
    for (const [name, value] of Object.entries(attributes)) element.setAttribute(name, value);
    return element;
}

const transformPoint = (matrix, point) => new DOMPoint(point.x, point.y).matrixTransform(matrix);
const matrixString = m => `matrix(${m.a} ${m.b} ${m.c} ${m.d} ${m.e} ${m.f})`;
const invertible = m => m && Number.isFinite(m.a * m.d - m.b * m.c) && m.a * m.d !== m.b * m.c;

function visualFrame(group) {
    const hit = group.querySelector('.sync-shape-hit');
    const matrix = hit?.parentElement.getScreenCTM();
    if (!invertible(matrix)) return null;
    const read = attr => Number(hit.getAttribute(attr));
    let rect = { x: read('x'), y: read('y'), w: read('width'), h: read('height') };
    const text = group.dataset.resize === 'text' ? group.querySelector('text') : null;
    if (text) {
        const box = text.getBBox();
        if (box.width > 0 && box.height > 0) {
            rect = { x: box.x, y: box.y, w: box.width, h: box.height };
        }
    }
    if (rect.w <= 0 || rect.h <= 0 || !Object.values(rect).every(Number.isFinite)) return null;
    return { rect, matrix, kind: group.dataset.resize ?? 'none' };
}

// Alignment reads the same local box as the visible handles and center. Return artwork mm.
export function visualFramesMm(root, indexes) {
    const artwork = root?.querySelector('.sync-canvas-objects');
    const matrix = artwork?.getScreenCTM();
    if (!invertible(matrix)) return [];
    const inverse = matrix.inverse();
    const wanted = new Set(indexes);
    return Array.from(artwork.querySelectorAll('g.sync-shape')).flatMap(group => {
        const index = Number(group.dataset.shapeIndex);
        if (!wanted.has(index)) return [];
        const frame = visualFrame(group);
        if (!frame) return [];
        const toArtwork = inverse.multiply(frame.matrix);
        return [{ index, ...frameGeometry(frame.rect, p => transformPoint(toArtwork, p)).bounds }];
    });
}

const cursorKey = 'sync-label-editor-cursor';
export function getCursorMode() {
    try { return sessionStorage.getItem(cursorKey) === 'crosshair'; } catch { return false; }
}
export function saveCursorMode(crosshair) {
    try { sessionStorage.setItem(cursorKey, crosshair ? 'crosshair' : 'arrow'); } catch { /* optional browser storage */ }
}

export function initEditor(root, dotnetRef) {
    if (!root?.isConnected) return false;
    editors.get(root)?.();
    const find = id => root.querySelector(`#${id}`);
    const workspace = find('sync-workspace');
    const viewport = find('sync-viewport');
    const svg = find('sync-canvas-svg');
    const stage = svg.parentElement;
    const artwork = svg.querySelector('.sync-canvas-objects');
    const stageGutter = parseFloat(getComputedStyle(stage).getPropertyValue('--sync-stage-gutter')) || 32;
    const nonPrintable = () => Number(svg.dataset.nonPrintableMm) || 0;
    const top = find('sync-ruler-top');
    const left = find('sync-ruler-left');
    const slider = find('sync-zoom');
    const reset = find('sync-zoom-reset');
    const readout = find('sync-pos-readout');
    const [crossX, crossY] = find('sync-crosshair').children;
    const markerX = top.lastElementChild, markerY = left.lastElementChild;
    const events = new AbortController();
    const listen = (target, type, handler, options) => target.addEventListener(type, handler, { signal: events.signal, ...options });
    let zoom = 1, frame = 0, dirty = true, pointer = null, gesture = null, committing = false;
    let lastDetailsClick = null;
    const selectionOverlay = svgElement('g', { class: 'sync-selection-overlay', 'aria-hidden': 'true' });
    const placementOverlay = svgElement('g', { class: 'sync-placement-overlay', 'aria-hidden': 'true' });
    svg.append(placementOverlay, selectionOverlay);

    const selection = () => [...artwork.querySelectorAll('g.sync-shape.is-selected')];
    const screenFrame = group => {
        const frame = visualFrame(group);
        return frame && { ...frame, geometry: frameGeometry(frame.rect, p => transformPoint(frame.matrix, p)) };
    };

    function updateCursor(name) {
        if (name) viewport.style.setProperty('--sync-resize-cursor', name);
        else viewport.style.removeProperty('--sync-resize-cursor');
    }

    function refreshSelection(matrix) {
        if (!invertible(matrix)) return;
        const selected = selection();
        const nodes = [];
        let hovered = null;
        for (const group of selected) {
            const frame = screenFrame(group);
            if (!frame) continue;
            const { geometry, kind } = frame;
            const { points, center } = geometry;
            nodes.push(svgElement('polygon', {
                class: 'sync-selection-frame', points: ['nw', 'ne', 'se', 'sw'].map(k => `${points[k].x},${points[k].y}`).join(' '),
            }));
            // Sizes stay in CSS pixels while points follow the transformed frame.
            const pivot = svgElement('g', { class: 'sync-selection-pivot', transform: `translate(${center.x} ${center.y})` });
            pivot.append(svgElement('circle', { r: 2.5 }), svgElement('path', { d: 'M-4 0H4 M0 -4V4' }));
            nodes.push(pivot);
            if (selected.length !== 1 || group.dataset.locked === "true") continue;
            for (const handle of resizeHandles(geometry, kind)) {
                const p = points[handle];
                nodes.push(svgElement('rect', { class: 'sync-resize-handle', 'data-handle': handle,
                    x: p.x - HANDLE_PX / 2, y: p.y - HANDLE_PX / 2, width: HANDLE_PX, height: HANDLE_PX }));
            }
            const overViewport = contains(viewport.getBoundingClientRect(), pointer, viewport.clientWidth, viewport.clientHeight);
            if (gesture?.resize) hovered = gesture.cursor;
            else if (!gesture && !paused() && !root.dataset.addMode && overViewport) {
                const handle = pickResizeHandle(geometry, kind, pointer);
                if (handle) hovered = resizeCursor(geometry, handle);
            }
        }
        selectionOverlay.setAttribute('transform', matrixString(matrix.inverse()));
        selectionOverlay.replaceChildren(...nodes);
        updateCursor(hovered);
    }

    function beginContourGeometry(group) {
        const path = group.querySelector('[data-contour]');
        if (!path) return null;
        const hit = group.querySelector('.sync-shape-hit');
        const boxAttrs = ['x', 'y', 'width', 'height'];
        const nodes = [[path, path.dataset.contour === 'roundrect' ? [...boxAttrs, 'rx', 'ry'] : ['d', 'stroke-linecap']], [hit, boxAttrs]];
        const original = nodes.map(([node, attrs]) => [node, attrs.map(name => [name, node.getAttribute(name)])]);
        return {
            update(box) {
                for (const [name, value] of Object.entries({ x: box.x, y: box.y, width: box.w, height: box.h })) {
                    hit.setAttribute(name, value);
                }
                if (path.dataset.contour === 'roundrect') {
                    const inset = Number(path.dataset.inset);
                    const width = Math.max(0, box.w - inset), height = Math.max(0, box.h - inset);
                    const r = Math.min(Number(path.dataset.radius), width / 2, height / 2);
                    for (const [name, value] of Object.entries({ x: box.x + (box.w - width) / 2,
                        y: box.y + (box.h - height) / 2, width, height, rx: r, ry: r })) path.setAttribute(name, value);
                } else if (path.dataset.contour === 'ellipse') {
                    const { d, cap } = ellipseContour(box, Number(path.dataset.inset));
                    path.setAttribute('d', d);
                    path.setAttribute('stroke-linecap', cap);
                } else if (path.dataset.contour === 'polygon') {
                    path.setAttribute('d', polygonContour(path.dataset.shapeType, box,
                        Number(path.dataset.inset), Number(path.dataset.dpm)));
                } else {
                    path.setAttribute('d', rectangleContour(box, Number(path.dataset.horizontal), Number(path.dataset.vertical)));
                }
            },
            restore() {
                for (const [node, attrs] of original) for (const [name, value] of attrs) {
                    if (value === null) node.removeAttribute(name);
                    else node.setAttribute(name, value);
                }
            },
        };
    }

    function beginTextGeometry(font, size) {
        if (!font || !(size > 0)) return null;
        const lines = [...font.querySelectorAll('tspan')].map(line => [line, line.getAttribute('dy')]);
        const baseY = font.getAttribute('y');
        let scale = 1, rect;
        return {
            update(k) {
                // An SVG transform scales the old font metrics. Razor instead emits the new
                // font size, which the browser measures again (hinting and glyph advances).
                // Measure at the new size so the rotated frame has the same edge after release.
                if (k !== scale || !rect) {
                    font.setAttribute('font-size', (size * k).toFixed(6));
                    for (const [line, dy] of lines) line.setAttribute('dy', (Number(dy) * k).toFixed(6));
                    if (baseY !== null) font.setAttribute('y', (Number(baseY) * k).toFixed(6));
                    const box = font.getBBox();
                    rect = { x: box.x, y: box.y, w: box.width, h: box.height };
                    scale = k;
                }
                return rect;
            },
            restore() {
                font.setAttribute('font-size', size);
                for (const [line, dy] of lines) line.setAttribute('dy', dy);
                if (baseY !== null) font.setAttribute('y', baseY);
            },
        };
    }

    const objectOrigin = group => ({ x: Number(group.dataset.x), y: Number(group.dataset.y) });
    function constrainOrigin(group, point, offset) {
        const min = { x: Number(group.dataset.minX), y: Number(group.dataset.minY) };
        const max = { x: Number(root.dataset.maxXMm), y: Number(root.dataset.maxYMm) };
        return constrainFrameOrigin(point, offset, min, max);
    }

    function frameOffset(rect, project, origin) {
        const { bounds } = frameGeometry(rect, project);
        return { x: bounds.left - origin.x, y: bounds.top - origin.y };
    }

    function dragFrameOffset(group, origin) {
        const frame = visualFrame(group);
        const matrix = artwork.getScreenCTM();
        if (!frame || !invertible(matrix)) return { x: 0, y: 0 };
        const toArtwork = matrix.inverse().multiply(frame.matrix);
        return frameOffset(frame.rect, p => transformPoint(toArtwork, p), origin);
    }

    function beginResize(group, frame, handle, point, id) {
        const artworkMatrix = artwork.getScreenCTM();
        if (!invertible(artworkMatrix)) return null;
        const screenToLocal = frame.matrix.inverse();
        const toArtwork = artworkMatrix.inverse().multiply(frame.matrix);
        const font = frame.kind === 'text' ? group.querySelector('text') : null;
        const size = Number(font?.getAttribute('font-size'));
        const multiplier = Number(font?.dataset.fontMult);
        const step = size > 0 ? k => multiplier > 0
            ? Math.max(1, Math.round(multiplier * k)) / multiplier
            : Math.max(.25, Math.round(size * k / .25) * .25) / size : null;
        const minimum = 2 / Number(root.dataset.dotsPerMm);
        const frame0 = frame.rect;
        // Freeze both anchors at pointerdown: every preview uses the same original matrix.
        const anchors = [false, true].map(alt => {
            const { anchor } = resizeFrame(frame0, handle, { x: 0, y: 0 }, frame.kind, { alt, minimum });
            return transformPoint(frame.matrix, anchor);
        });
        const origin = transformPoint(toArtwork.inverse(), objectOrigin(group));
        const read = key => group.dataset[key] === undefined ? undefined : Number(group.dataset[key]);
        const limits = { minX: read('scaleXMin'), maxX: read('scaleXMax'), minY: read('scaleYMin'), maxY: read('scaleYMax'),
            maxArea: read('maxAreaScale') };
        return { id, point, group, resize: handle, frame0, toArtwork, screenToLocal, anchors, minimum, step, limits,
            contour: beginContourGeometry(group), text: beginTextGeometry(font, size),
            start: transformPoint(screenToLocal, point), origin,
            cursor: resizeCursor(frame.geometry, handle), kind: frame.kind, moved: false };
    }

    function resizeTo(point, { shiftKey: shift, altKey: alt }) {
        // «fixed»: текст с фиксированной высотой строки / нерастягиваемый модуль не тянется вовсе —
        // объект, его рамка и квадратики остаются на месте и при перетаскивании, и после отпускания.
        if (gesture.kind === 'fixed') { gesture.result = null; return; }
        const { group, frame0, start, screenToLocal, toArtwork, anchors, kind, step, minimum, limits } = gesture;
        const local = transformPoint(screenToLocal, point);
        const delta = { x: local.x - start.x, y: local.y - start.y };
        const result = resizeFrame(frame0, gesture.resize, delta, kind, { shift, alt, minimum, step, limits });
        result.anchor = transformPoint(screenToLocal, anchors[alt ? 1 : 0]);
        const { anchor, kx, ky } = result;
        const project = p => transformPoint(toArtwork, scaleAt(p, result));
        const rawOrigin = project(gesture.origin);
        if (gesture.text) {
            const base = transformPoint(toArtwork, gesture.origin);
            const rect = gesture.text.update(kx);
            const { x, y } = constrainOrigin(group, rawOrigin, frameOffset(rect, p => transformPoint(toArtwork, p), base));
            group.setAttribute('transform', `translate(${x - base.x} ${y - base.y})`);
            gesture.result = { x, y, kx, ky };
            return;
        }
        const { x, y } = constrainOrigin(group, rawOrigin, frameOffset(frame0, project, rawOrigin));
        const dx = x - rawOrigin.x, dy = y - rawOrigin.y;
        if (gesture.contour) {
            gesture.contour.update(resizedContourBox(frame0, result));
            if (dx || dy) group.setAttribute('transform', `translate(${dx} ${dy})`);
            else group.removeAttribute('transform');
        } else {
            // SVGMatrix.scale() is uniform in Chromium. Build the two-axis affine explicitly.
            const localScale = new DOMMatrix([kx, 0, 0, ky, anchor.x * (1 - kx), anchor.y * (1 - ky)]);
            const matrix = new DOMMatrix([toArtwork.a, toArtwork.b, toArtwork.c, toArtwork.d, toArtwork.e, toArtwork.f]);
            const worldScale = matrix.multiply(localScale).multiply(matrix.inverse());
            worldScale.e += dx;
            worldScale.f += dy;
            group.setAttribute('transform', matrixString(worldScale));
        }
        gesture.result = { x, y, kx, ky };
    }

    const drawKinds = new Set(['rect', 'rectfill', 'ellipse', 'roundrect', 'line', 'triangle', 'diamond', 'table']);

    function updatePlacement(point, { shiftKey: shift, altKey: alt }) {
        const local = toArtwork(point);
        if (!local) return;
        const dotsPerMm = Number(root.dataset.dotsPerMm);
        const outline = placementFrame(gesture.place, gesture.start, local, { shift, alt, lineThickness: Number(root.dataset.defaultStrokeMm) });
        const minimum = 2 / dotsPerMm;
        if (outline.w < minimum) {
            if (alt && gesture.place !== 'line') outline.x -= (minimum - outline.w) / 2;
            outline.w = minimum;
        }
        if (outline.h < minimum) {
            if (alt && gesture.place !== 'line') outline.y -= (minimum - outline.h) / 2;
            outline.h = minimum;
        }
        const attrs = gesture.place === 'ellipse'
            ? { cx: outline.x + outline.w / 2, cy: outline.y + outline.h / 2, rx: outline.w / 2, ry: outline.h / 2 }
            : { x: outline.x, y: outline.y, width: outline.w, height: outline.h };
        placementOverlay.setAttribute('transform', artwork.getAttribute('transform') ?? '');
        let tag = gesture.place === 'ellipse' ? 'ellipse' : 'rect';
        if (gesture.place === 'diamond' || gesture.place === 'triangle') {
            const { x, y, w, h } = outline;
            const points = gesture.place === 'diamond'
                ? [[x + w / 2, y], [x + w, y + h / 2], [x + w / 2, y + h], [x, y + h / 2]]
                : [[x + w / 2, y], [x + w, y + h], [x, y + h]];
            tag = 'polygon';
            attrs.points = points.map(p => p.join(',')).join(' ');
            for (const key of ['x', 'y', 'width', 'height']) delete attrs[key];
        }
        placementOverlay.replaceChildren(svgElement(tag, {
            ...attrs, class: gesture.place === 'rectfill' || gesture.place === 'line' ? 'is-filled' : '',
        }));
        gesture.result = outline;
    }

    // SVG user units are millimetres. The browser matrix accounts for fractional layout,
    // scrolling and viewBox, so there is no second calculation of the origin.
    const toDocument = (point, matrix = svg.getScreenCTM()) => point && invertible(matrix) ? transformPoint(matrix.inverse(), point) : null;
    const toArtwork = point => toDocument(point, artwork.getScreenCTM());
    const position = e => new DOMPoint(e.clientX, e.clientY);
    const paused = () => root.dataset.settingsOpen === 'true';
    const hide = (...elements) => elements.forEach(element => element.setAttribute('visibility', 'hidden'));
    const showPosition = text => { if (readout.textContent !== text) readout.textContent = text; };
    const contains = (rect, p, width = rect.width, height = rect.height) => p &&
        p.x >= rect.left && p.x < rect.left + width && p.y >= rect.top && p.y < rect.top + height;

    function drawPointer(matrix, view, width, height) {
        const topBox = top.getBoundingClientRect(), leftBox = left.getBoundingClientRect();
        const overViewport = contains(view, pointer, width, height);
        const showX = overViewport || contains(topBox, pointer, width);
        const showY = overViewport || contains(leftBox, pointer, leftBox.width, height);
        const mm = !paused() && (showX || showY) ? toDocument(pointer, matrix) : null;
        if (!mm || !Number.isFinite(mm.x) || !Number.isFinite(mm.y)) {
            hide(crossX, crossY, markerX, markerY);
            showPosition('—');
            return;
        }
        const crosshair = overViewport && root.dataset.cursorMode === 'crosshair';
        if (showX) {
            const x = pointer.x - view.left;
            if (crosshair) line(crossX, x, 0, x, height);
            else hide(crossX);
            if (mm.x >= -nonPrintable()) line(markerX, x, 0, x, topBox.height);
            else hide(markerX);
        } else hide(crossX, markerX);
        if (showY) {
            const y = pointer.y - view.top;
            if (crosshair) line(crossY, 0, y, width, y);
            else hide(crossY);
            if (mm.y >= 0) line(markerY, 0, y, leftBox.width, y);
            else hide(markerY);
        } else hide(crossY, markerY);
        const factor = Number(root.dataset.unitsPerMm);
        const display = value => positions.format(Math.abs(value * factor) < 0.0005 ? 0 : value * factor);
        showPosition(`${showX ? display(mm.x) : '—'} / ${showY ? display(mm.y) : '—'} ${root.dataset.unit}`);
    }

    function paint() {
        frame = 0;
        const matrix = svg.getScreenCTM();
        const view = viewport.getBoundingClientRect();
        const width = viewport.clientWidth, height = viewport.clientHeight;
        if (dirty && matrix) {
            const factor = Number(root.dataset.unitsPerMm);
            const unit = root.dataset.unit;
            drawRuler(top, true, matrix.e - view.left, matrix.a / factor, width, unit, -nonPrintable() * factor);
            drawRuler(left, false, matrix.f - view.top, matrix.d / factor, height, unit);
            dirty = false;
        }
        drawPointer(matrix, view, width, height);
        fitHatchPatterns();
        fitTextRotation();
        fitFrames();
        refreshSelection(matrix);
    }

    // П17 (замечание пользователя: «рамки длиннее текста, пустое место»): рамка текста
    // подгоняется по фактическому bbox текста в локальных координатах группы — точно обнимает
    // и повёрнутые блоки, при любом шрифте из хранилища. Растры не трогаем: их рамка точна.
    // Поворот векторного «Текста» — вокруг фактического центра строки (getBBox): оценка ширины
    // в C# (BboxMm) расходится с реальным шрифтом, а рамка выделения (visualFrame) и fitFrames
    // считаются от getBBox() — иначе центр блока уплывает при смене угла.
    // Заливка HatchStyle как GDI+ HatchBrush на канве GoLabel2: плитка всегда 8×8 экранных
    // пикселей независимо от зума (GDI+ игнорирует ScaleTransform для штриха). Фаза — от (0,0) листа.
    function fitHatchPatterns() {
        const m = svg.getScreenCTM();
        if (!invertible(m) || !(m.a > 0)) return;
        const unitMm = 1 / m.a;
        const unitKey = unitMm.toFixed(7);
        const tileMm = (8 * unitMm).toFixed(6);
        for (const pattern of artwork.querySelectorAll('pattern[data-contour-hatch]')) {
            if (pattern.dataset.unitMm === unitKey && pattern.getAttribute('width') === tileMm) continue;
            pattern.setAttribute('x', '0');
            pattern.setAttribute('y', '0');
            pattern.setAttribute('width', tileMm);
            pattern.setAttribute('height', tileMm);
            pattern.querySelector('[data-hatch-content]')?.setAttribute('transform', `scale(${unitMm})`);
            pattern.dataset.unitMm = unitKey;
        }
    }

    function fitTextRotation() {
        for (const g of artwork.querySelectorAll('g.sync-shape[data-resize="text"]')) {
            const frame = g.querySelector(':scope > g[data-text-rotate]');
            const text = frame?.querySelector('text');
            if (!frame || !text) continue;
            let b;
            try { b = text.getBBox(); } catch { continue; }
            if (!b || !Number.isFinite(b.width) || b.width <= 0 || !Number.isFinite(b.height) || b.height <= 0) continue;
            const angle = Number(frame.dataset.textRotate) || 0;
            frame.setAttribute('transform', `rotate(${angle} ${(b.x + b.width / 2).toFixed(5)} ${(b.y + b.height / 2).toFixed(5)})`);
        }
    }

    function fitFrames() {
        for (const g of artwork.querySelectorAll('g.sync-shape[data-resize="text"]')) {
            const hit = g.querySelector('rect.sync-shape-hit');
            const text = g.querySelector('text');
            if (!hit || !text || g.querySelector('image')) continue;
            let b;
            try { b = text.getBBox(); } catch { continue; }
            if (!b || !Number.isFinite(b.width) || b.width <= 0) continue;
            const pad = 1;
            hit.setAttribute('x', (b.x - pad).toFixed(3));
            hit.setAttribute('y', (b.y - pad).toFixed(3));
            hit.setAttribute('width', (b.width + pad * 2).toFixed(3));
            hit.setAttribute('height', (b.height + pad * 2).toFixed(3));
            const plate = hit.parentElement?.querySelector('rect.sync-inverse-plate');
            if (plate) {
                plate.setAttribute('x', (b.x - pad).toFixed(3));
                plate.setAttribute('y', (b.y - pad).toFixed(3));
                plate.setAttribute('width', (b.width + pad * 2).toFixed(3));
                plate.setAttribute('height', (b.height + pad * 2).toFixed(3));
            }
        }
    }

    function schedule(layout = false) {
        dirty ||= layout;
        if (!frame) frame = requestAnimationFrame(paint);
    }

    function scaleCanvas() {
        svg.style.width = `${svg.width.baseVal.value * zoom}px`;
        svg.style.height = `${svg.height.baseVal.value * zoom}px`;
    }

    function layoutStage() {
        if (!artwork) return;
        const { x, y, width, height } = svg.viewBox.baseVal;
        if (width <= 0 || height <= 0) return;
        const bounds = artwork.getBBox();
        const sheetWidth = svg.width.baseVal.value * zoom;
        const sheetHeight = svg.height.baseVal.value * zoom;
        const scaleX = sheetWidth / width, scaleY = sheetHeight / height;
        const pad = (mm, scale) => stageGutter + Math.ceil(Math.max(0, mm) * scale);
        const right = pad(bounds.x + bounds.width - (x + width), scaleX);
        const bottom = pad(bounds.y + bounds.height - (y + height), scaleY);
        // Scrollable content starts at the SVG's top-left corner. Extend only the
        // far edges for off-sheet artwork; negative coordinates do not shift either origin.
        stage.style.padding = `0 ${right}px ${bottom}px 0`;
    }

    function updateLayout() {
        scaleCanvas();
        layoutStage();
    }

    function changeZoom(value, anchor, resetView = false) {
        if (gesture || !Number.isFinite(value)) return;
        value = Math.max(Number(slider.min), Math.min(Number(slider.max), value));
        if (zoom === value) {
            if (resetView) {
                viewport.scrollTo(0, 0);
                schedule(true);
            }
            return;
        }
        // Zoom from the docked edges by default. After a deliberate pan on an axis,
        // keep the old cursor-centred zoom on that axis until the view is reset.
        const pinX = resetView || viewport.scrollLeft === 0;
        const pinY = resetView || viewport.scrollTop === 0;
        const view = viewport.getBoundingClientRect();
        const cursor = anchor ?? new DOMPoint(view.left + viewport.clientWidth / 2, view.top + viewport.clientHeight / 2);
        const mm = pinX && pinY ? null : toDocument(cursor);
        zoom = value;
        scaleCanvas();
        layoutStage();
        if (resetView) {
            viewport.scrollTo(0, 0);
        } else if (mm) {
            const matrix = svg.getScreenCTM();
            if (matrix) {
                const screen = mm.matrixTransform(matrix);
                viewport.scrollTo(pinX ? 0 : viewport.scrollLeft + screen.x - cursor.x,
                    pinY ? 0 : viewport.scrollTop + screen.y - cursor.y);
            }
        }
        slider.value = zoom;
        reset.textContent = percentages.format(zoom);
        slider.setAttribute('aria-valuetext', reset.textContent);
        schedule(true);
    }

    function fit() {
        if (gesture) return;
        const { width, height } = svg.viewBox.baseVal;
        if (width <= 0 || height <= 0) return;
        // The SVG includes the band. Leave the normal gutter only on the far edges.
        changeZoom(Math.min((viewport.clientWidth - stageGutter) / svg.width.baseVal.value,
            (viewport.clientHeight - stageGutter) / svg.height.baseVal.value, 1), undefined, true);
    }

    function invoke(method, ...args) {
        return dotnetRef.invokeMethodAsync(method, ...args).catch(error => {
            if (!events.signal.aborted) console.error('Label editor:', error);
        });
    }

    function restoreGroup(group) {
        group.removeAttribute('transform');
        group.classList.remove('is-dragging');
    }

    // П17: клик выбирает видимый контент (текст/картинку/прямоугольник), а не чужую
    // прозрачную рамку поверх него — иначе в местах наложения рамки соседей перехватывали
    // клики (замечено на тестовых шаблонах с перекрывающимися блоками). Если контента под
    // курсором нет — берём верхнюю рамку, как раньше.
    function pickGroup(point) {
        let frameGroup = null;
        for (const element of document.elementsFromPoint(point.x, point.y)) {
            const group = element.closest?.('g[data-shape-index]');
            if (!group || !svg.contains(group)) continue;
            if (element.classList?.contains('sync-shape-hit')) {
                frameGroup ||= group;
                continue;
            }
            return group;
        }
        return frameGroup;
    }

    function clearGesture(keepPreview = false) {
        const current = gesture;
        if (!current) return;
        gesture = null;
        if (current.group && !keepPreview) {
            current.contour?.restore();
            current.text?.restore();
            (current.members ?? [current.group]).forEach(restoreGroup);
        }
        if (current.place && !keepPreview) placementOverlay.replaceChildren();
        schedule();
        viewport.classList.remove('is-panning');
        if (viewport.hasPointerCapture(current.id)) viewport.releasePointerCapture(current.id);
    }

    // Pointer capture and a Blazor render between clicks can replace the DOM target.
    // Recognize two completed non-drag clicks on the same editable object instead.
    function clickShape(group, e) {
        const index = Number(group.dataset.shapeIndex);
        const previous = lastDetailsClick;
        lastDetailsClick = null;
        const details = group.dataset.twodDetails === 'true' ? 'TwoDShapeDoubleClicked'
            : group.dataset.barcodeDetails === 'true' ? 'BarcodeShapeDoubleClicked'
            : group.dataset.textDetails === 'true' ? 'TextShapeDoubleClicked' : null;
        if (details && e.pointerType === 'mouse') {
            const fileHash = root.dataset.fileHash;
            if (previous?.index === index && previous.details === details && previous.fileHash === fileHash
                && e.timeStamp - previous.time <= 500
                && Math.hypot(e.clientX - previous.x, e.clientY - previous.y) <= 4) {
                void invoke(details, index);
                return;
            }
            lastDetailsClick = { index, details, fileHash, time: e.timeStamp, x: e.clientX, y: e.clientY };
        }
        void invoke('ShapeClicked', index, false);
    }

    function onDown(e) {
        if (!e.isPrimary || gesture || paused()) return;
        const point = position(e);
        if (e.button === 1) {
            lastDetailsClick = null;
            gesture = { id: e.pointerId, point, scrollX: viewport.scrollLeft, scrollY: viewport.scrollTop };
            viewport.classList.add('is-panning');
        } else if (e.button === 0 && !committing) {
            const addKind = root.dataset.addMode;
            if (addKind) {
                lastDetailsClick = null;
                const mm = toArtwork(point);
                if (!mm) return;
                if (drawKinds.has(addKind)) {
                    gesture = { id: e.pointerId, point, place: addKind, start: mm, moved: false };
                    viewport.focus({ preventScroll: true });
                    viewport.setPointerCapture(e.pointerId);
                    e.preventDefault();
                } else {
                    commitPlacement(addKind, mm);
                }
                return;
            }
            const selected = selection();
            if (selected.length === 1 && !selected[0].dataset.rootGroup) {
                const group = selected[0];
                const frame = screenFrame(group);
                const handle = frame && group.dataset.locked !== "true" && pickResizeHandle(frame.geometry, frame.kind, point);
                if (handle) {
                    gesture = beginResize(group, frame, handle, point, e.pointerId);
                    if (gesture) {
                        lastDetailsClick = null;
                        viewport.focus({ preventScroll: true });
                        viewport.setPointerCapture(e.pointerId);
                        schedule();
                        e.preventDefault();
                        return;
                    }
                }
            }
            let group = pickGroup(point);
            if (!group) {
                lastDetailsClick = null;
                if (e.target !== viewport) void invoke('ShapeClicked', null, false);
                return;
            }
            // П17.4 (1.12): Ctrl/Shift+клик добавляет объект в выделение или снимает его —
            // для выравнивания «между выделенными». Состояние выделения ведёт Blazor.
            if (e.ctrlKey || e.shiftKey || e.metaKey) {
                lastDetailsClick = null;
                void invoke('ShapeClicked', Number(group.dataset.shapeIndex), true);
                return;
            }
            // П17 (коллизия углов, замечание пользователя): клик внутрь уже выделенного
            // объекта не уводит выделение на чужую рамку под ним — тащим выделенный.
            const current = svg.querySelector('g.sync-shape.is-selected');
            const currentHit = current?.querySelector('rect.sync-shape-hit');
            if (group !== current && currentHit) {
                const cr = currentHit.getBoundingClientRect();
                if (point.x >= cr.left && point.x <= cr.right && point.y >= cr.top && point.y <= cr.bottom) {
                    group = current;
                }
            }
            if (e.altKey) lastDetailsClick = null;
            const id = group.dataset.rootGroup;
            const members = id ? [...svg.querySelectorAll(`g[data-root-group="${id}"]`)] : [group];
            if (members.some(member => member.dataset.locked === 'true')) {
                gesture = { id: e.pointerId, point, group, fileHash: root.dataset.fileHash, locked: true, moved: false };
            } else {
                const start = toArtwork(point);
                if (!start) return;
                const origin = objectOrigin(group);
                gesture = { id: e.pointerId, point, group, start, origin, members, fileHash: root.dataset.fileHash, moved: false,
                    anchors: members.map(node => {
                        const anchor = objectOrigin(node);
                        return { node, anchor, offset: dragFrameOffset(node, anchor) };
                    }) };
            }
        } else return;
        viewport.focus({ preventScroll: true });
        viewport.setPointerCapture(e.pointerId);
        e.preventDefault();
    }

    function move(e) {
        if (!e.isPrimary) return;
        pointer = position(e);
        schedule();
        if (gesture?.id !== e.pointerId) return;
        if (gesture.resize || gesture.place) {
            if ((gesture.group && !gesture.group.isConnected)
                || (gesture.place && root.dataset.addMode !== gesture.place)) { clearGesture(); return; }
            gesture.moved ||= Math.hypot(pointer.x - gesture.point.x, pointer.y - gesture.point.y) >= 3;
            if (gesture.moved) {
                if (gesture.resize) resizeTo(pointer, e);
                else updatePlacement(pointer, e);
            }
            return;
        }
        if (!gesture.group) {
            viewport.scrollLeft = gesture.scrollX + gesture.point.x - pointer.x;
            viewport.scrollTop = gesture.scrollY + gesture.point.y - pointer.y;
            return;
        }
        gesture.moved ||= Math.hypot(pointer.x - gesture.point.x, pointer.y - gesture.point.y) >= 3;
        if (!gesture.group.isConnected) {
            // Стороннее поле могло перерисовать SVG между нажатием и отпусканием мыши.
            // Перенос отменяем, но неподвижный щелчок проверим по актуальному SVG в onUp.
            if (gesture.moved || gesture.fileHash !== root.dataset.fileHash) clearGesture();
            return;
        }
        if (!gesture.moved || gesture.locked) return;
        const mm = toArtwork(pointer);
        if (mm) {
            const { origin, start, anchors } = gesture;
            const requested = { x: mm.x - start.x, y: mm.y - start.y };
            const deltas = anchors.map(({ node, anchor, offset }) => {
                const next = constrainOrigin(node, { x: anchor.x + requested.x, y: anchor.y + requested.y }, offset);
                return { x: next.x - anchor.x, y: next.y - anchor.y };
            });
            const clamp = axis => requested[axis] >= 0
                ? Math.max(0, Math.min(...deltas.map(p => p[axis]))) : Math.min(0, Math.max(...deltas.map(p => p[axis])));
            const dx = anchors.length === 1 ? deltas[0].x : clamp('x');
            const dy = anchors.length === 1 ? deltas[0].y : clamp('y');
            gesture.result = { x: origin.x + dx, y: origin.y + dy };
            for (const { node } of anchors) {
                node.classList.add('is-dragging');
                node.setAttribute('transform', `translate(${dx} ${dy})`);
            }
        }
    }

    function onUp(e) {
        if (gesture?.id !== e.pointerId) return;
        move(e);
        if (!gesture) return;
        if (gesture.place) {
            const { place, start, result } = gesture;
            clearGesture(!!result);
            commitPlacement(place, start, result);
            return;
        }
        if (gesture.resize) {
            const { group, result, contour, text } = gesture;
            const index = Number(group.dataset.shapeIndex);
            if (gesture.kind === 'fixed') {
                clearGesture(false);
                void invoke('ShapeClicked', index, false);
                return;
            }
            clearGesture(!!result);
            if (!result) { void invoke('ShapeClicked', index, false); return; }
            committing = true;
            void invoke('ShapeResized', index, result.x, result.y, result.kx, result.ky)
                .finally(() => { contour?.restore(); text?.restore(); restoreGroup(group); committing = false; schedule(); });
            return;
        }
        const { group, result, moved, members } = gesture;
        if (!group) { clearGesture(); return; }
        if (!group.isConnected) {
            const replacement = pickGroup(position(e));
            clearGesture();
            if (replacement?.dataset.shapeIndex === group.dataset.shapeIndex
                && !e.altKey && !e.ctrlKey && !e.shiftKey && !e.metaKey) clickShape(replacement, e);
            else lastDetailsClick = null;
            return;
        }
        const index = Number(group.dataset.shapeIndex);
        clearGesture(!!result);
        if (!result && !moved && !e.altKey && !e.ctrlKey && !e.shiftKey && !e.metaKey) {
            clickShape(group, e);
            return;
        }
        lastDetailsClick = null;
        if (!result) { void invoke('ShapeClicked', index, false); return; }
        committing = true;
        void invoke('ShapeDragged', index, result.x, result.y)
            .finally(() => { (members ?? [group]).forEach(restoreGroup); committing = false; });
    }

    function commitPlacement(kind, start, rect) {
        delete root.dataset.addMode;
        committing = true;
        void invoke('ShapeAddPlaced', kind, rect?.x ?? start.x, rect?.y ?? start.y,
            rect?.w ?? null, rect?.h ?? null, rect?.vertical ?? false).finally(() => {
            placementOverlay.replaceChildren();
            committing = false;
            schedule();
        });
    }

    function onLeave() { pointer = null; schedule(); }
    function cancel(e) {
        if (gesture?.id !== e.pointerId) return;
        lastDetailsClick = null;
        clearGesture();
        onLeave();
    }

    listen(viewport, 'pointerdown', onDown);
    listen(workspace, 'pointermove', move);
    listen(workspace, 'pointerleave', onLeave);
    listen(viewport, 'pointerup', onUp);
    listen(viewport, 'pointercancel', cancel);
    listen(viewport, 'lostpointercapture', cancel);
    listen(viewport, 'auxclick', e => { if (e.button === 1) e.preventDefault(); });
    // A key press/release recomputes from the current pointer even if it did not move.
    function updateModifiers(e) {
        if (!gesture || (!gesture.resize && !gesture.place) || (e.key !== 'Shift' && e.key !== 'Alt')) return;
        if (e.key === 'Alt') e.preventDefault();
        if (!pointer || !gesture.moved) return;
        if (gesture.resize) resizeTo(pointer, e);
        else if (gesture.place) updatePlacement(pointer, e);
        schedule();
    }
    listen(viewport, 'keydown', e => {
        if (e.target !== viewport || paused() || root.dataset.addMode || gesture || e.altKey || e.ctrlKey || e.metaKey) return;
        const offset = { ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, -1], ArrowDown: [0, 1] }[e.key];
        if (!offset || !selection().length) return;
        e.preventDefault();
        if (selection().some(group => group.dataset.locked !== "true")) void invoke('NudgeSelected', ...offset);
    });
    listen(window, 'keydown', e => {
        if (e.key === 'Escape') {
            lastDetailsClick = null;
            clearGesture();
            if (root.dataset.addMode) {
                delete root.dataset.addMode;
                void invoke('AddPlacementCancelled');
            }
        } else updateModifiers(e);
    });
    listen(window, 'keyup', updateModifiers);
    if (document.fonts) listen(document.fonts, 'loadingdone', () => schedule());
    listen(window, 'blur', () => { clearGesture(); onLeave(); });
    listen(viewport, 'scroll', () => schedule(true));
    listen(window, 'scroll', () => schedule());
    listen(viewport, 'wheel', e => {
        if (!e.ctrlKey || paused()) return;
        e.preventDefault();
        const delta = e.deltaY * (e.deltaMode === 1 ? 16 : e.deltaMode === 2 ? viewport.clientHeight : 1);
        changeZoom(zoom * Math.exp(-delta * 0.002), position(e));
    }, { passive: false });
    listen(slider, 'input', () => changeZoom(slider.valueAsNumber));
    listen(reset, 'click', () => changeZoom(1, undefined, true));
    listen(find('sync-zoom-fit'), 'click', fit);

    const dimensions = new ResizeObserver(() => {
        updateLayout();
        schedule(true);
    });
    dimensions.observe(viewport);
    const settings = new MutationObserver(records => {
        if (paused()) { clearGesture(); pointer = null; }
        if (gesture?.place && root.dataset.addMode !== gesture.place) clearGesture();
        if (records.some(record => record.target === svg || record.target === artwork)) updateLayout();
        schedule(true);
    });
    settings.observe(root, { attributeFilter: ['data-unit', 'data-units-per-mm', 'data-settings-open', 'data-cursor-mode', 'data-add-mode'] });
    settings.observe(svg, { attributeFilter: ['width', 'height', 'viewBox', 'data-non-printable-mm'] });
    if (artwork) settings.observe(artwork, { childList: true });
    const lifecycle = new MutationObserver(() => { if (!root.isConnected) cleanup(); });
    lifecycle.observe(document.body, { childList: true, subtree: true });
    function cleanup() {
        events.abort();
        clearGesture();
        selectionOverlay.remove();
        placementOverlay.remove();
        updateCursor(null);
        dimensions.disconnect();
        settings.disconnect();
        lifecycle.disconnect();
        cancelAnimationFrame(frame);
        editors.delete(root);
    }
    editors.set(root, cleanup);
    updateLayout();
    schedule(true);
    return true;
}

// П17.4: включить/выключить режим размещения нового объекта на канве. kind — имя вида из
// EzpxShapeKinds (text/windowtext/barcode/line/rect/image); пустое значение — выключить.
export function setPlaceMode(root, kind) {
    if (!root?.isConnected) return;
    if (kind) root.dataset.addMode = kind;
    else delete root.dataset.addMode;
}

export function downloadFile(fileName, base64) {
    const bytes = Uint8Array.from(atob(base64), character => character.charCodeAt(0));
    const url = URL.createObjectURL(new Blob([bytes], { type: 'application/octet-stream' }));
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
}
