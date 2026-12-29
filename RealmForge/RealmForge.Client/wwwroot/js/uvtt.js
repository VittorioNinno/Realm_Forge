// Universal VTT map files (.dd2vtt, .uvtt, .df2vtt): read in the browser, because they hold the whole picture and can weigh
// tens of megabytes. The picture is redrawn so that every cell is a whole number of pixels; the rest of the file goes to the app
window.rfUvtt = (() => {
    const load = src => new Promise((resolve, reject) => {
        const img = new Image();
        img.onload = () => resolve(img);
        img.onerror = () => reject(new Error('picture'));
        img.src = src;
    });

    return {
        // { name, image, width, height, grid, json } or { error }: "size", "format" or "picture"
        async read(input, maxSide, minGrid, maxGrid) {
            const file = input && input.files && input.files[0];
            if (!file) return { error: 'format' };
            if (file.size > 80 * 1024 * 1024) return { error: 'size' };
            let data;
            try { data = JSON.parse(await file.text()); } catch { return { error: 'format' }; }
            const size = data && data.resolution && data.resolution.map_size;
            const cols = Math.round(Number(size && size.x));
            const rows = Math.round(Number(size && size.y));
            if (!data.image || !(cols > 0) || !(rows > 0)) return { error: 'format' };
            const grid = Math.min(maxGrid, Math.floor(maxSide / Math.max(cols, rows)), Math.max(minGrid, Math.round(Number(data.resolution.pixels_per_grid) || 70)));
            if (grid < minGrid) return { error: 'size' };
            try {
                const raw = String(data.image);
                const kind = raw.startsWith('UklG') ? 'webp' : raw.startsWith('/9j/') ? 'jpeg' : 'png';
                const img = await load(raw.startsWith('data:image/') ? raw : `data:image/${kind};base64,${raw}`);
                const canvas = document.createElement('canvas');
                canvas.width = cols * grid;
                canvas.height = rows * grid;
                const ctx = canvas.getContext('2d');
                ctx.imageSmoothingQuality = 'high';
                ctx.drawImage(img, 0, 0, canvas.width, canvas.height);
                const image = canvas.toDataURL('image/jpeg', 0.82);
                delete data.image;
                return { name: file.name.replace(/\.[^.]+$/, ''), image, width: canvas.width, height: canvas.height, grid, json: JSON.stringify(data) };
            } catch { return { error: 'picture' }; }
        }
    };
})();
