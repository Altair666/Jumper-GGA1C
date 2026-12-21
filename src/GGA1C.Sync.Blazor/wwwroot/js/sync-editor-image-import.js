// SVG загружается как картинка, не как DOM: браузер не запускает сценарии и не
// загружает внешние ресурсы SVG в этом режиме. На сервер уходит только PNG.
export async function svgToPng(upload, maxBytes) {
    const file = upload.querySelector('input[type="file"]')?.files?.[0];
    if (!file || file.size === 0 || file.size > maxBytes) {
        throw new Error('Файл SVG пуст или превышает допустимый размер.');
    }

    const url = URL.createObjectURL(new Blob([file], { type: 'image/svg+xml' }));
    try {
        const image = new Image();
        image.src = url;
        try {
            await image.decode();
        } catch {
            throw new Error('Файл не читается как SVG.');
        }
        const { naturalWidth: width, naturalHeight: height } = image;
        if (width < 1 || height < 1 || width > 32767 || height > 32767 || width * height > 16_000_000) {
            throw new Error('Недопустимый размер растра SVG.');
        }
        const canvas = document.createElement('canvas');
        canvas.width = width;
        canvas.height = height;
        canvas.getContext('2d').drawImage(image, 0, 0);
        const png = await new Promise(resolve => canvas.toBlob(resolve, 'image/png'));
        if (!png || png.size > maxBytes) {
            throw new Error('Не удалось преобразовать SVG в PNG размером не более 3 МБ.');
        }
        return png;
    } finally {
        URL.revokeObjectURL(url);
    }
}
