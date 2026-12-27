import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
import { readFile, readdir, writeFile } from 'node:fs/promises';

const root = new URL('../', import.meta.url);
const files = (await readdir(new URL('shaders/', root))).filter((file) => file.endsWith('.fs')).sort();
assert(files.length > 0 && files.length <= 256, 'The library supports 1 to 256 shaders');

const categories = ['Calibration', 'Patterns', 'Organic', 'Texture Effects', 'Feedback Effects'];
const license = await readFile(new URL('LICENSE', root), 'utf8');
const shaders = await Promise.all(files.map(async (file) => {
    const id = file.slice(0, -3);
    assert(/^[a-z0-9-]{1,80}$/.test(id), `Invalid shader filename ${file}`);
    const code = (await readFile(new URL(`shaders/${file}`, root), 'utf8')).replaceAll('\r\n', '\n');
    const header = /^\/\*([\s\S]*?)\*\//.exec(code);
    assert(header && !code.includes('\0'), `Expected a leading ISF header in ${file}`);
    const { LABEL: label, DESCRIPTION: description, ISFVSN, CATEGORIES, INPUTS, PASSES } = JSON.parse(header[1]);
    const category = categories.indexOf(CATEGORIES?.[0]);
    assert.equal(ISFVSN, '2', `Expected ISF v2 in ${file}`);
    assert(category >= 0, `Unknown category in ${file}`);
    for (const [value, limit] of [[label, 120], [description, 360]]) {
        assert(typeof value === 'string' && value.trim() && Buffer.byteLength(value) <= limit &&
            !/\p{Cc}/u.test(value), `Invalid listing metadata in ${file}`);
    }
    assert(Array.isArray(INPUTS) && INPUTS.length <= 64 && INPUTS.filter(({ TYPE }) => TYPE === 'image').length <= 4,
        `Invalid input count in ${file}`);
    assert(!PASSES || (Array.isArray(PASSES) && PASSES.length <= 8), `Invalid pass count in ${file}`);
    // Reserve room for the license and provenance MapGyver adds to embedded copies.
    assert(Buffer.byteLength(code) + Buffer.byteLength(license) + 1024 <= 128 * 1024,
        `Shader exceeds MapGyver's source limit in ${file}`);
    const preview = await readFile(new URL(`thumbnails/${id}.webp`, root));
    assert(preview.length > 12 && preview.length <= 64 * 1024 &&
        preview.toString('ascii', 0, 4) === 'RIFF' && preview.toString('ascii', 8, 12) === 'WEBP',
        `Expected a WebP thumbnail no larger than 64 KiB for ${file}`);
    const thumbnail = createHash('sha256').update(preview).digest('hex');
    return { category, id, label, description, code, thumbnail };
}));
shaders.sort((a, b) => a.category - b.category || a.label.localeCompare(b.label, 'en'));

const catalog = JSON.stringify({
    version: 1,
    license: license.replaceAll('\r\n', '\n'),
    shaders: shaders.map(({ id, label, description, code, thumbnail }) => ({ id, label, description, code, thumbnail }))
}, null, 2) + '\n';
assert(Buffer.byteLength(catalog) <= 1024 * 1024, 'Catalog exceeds 1 MiB');

const output = new URL('catalog.json', root);
if (process.argv.includes('--check')) {
    assert.equal(await readFile(output, 'utf8'), catalog, 'Run node tools/build-catalog.mjs to update catalog.json');
} else {
    await writeFile(output, catalog);
}
console.log(`${shaders.length} shaders, ${Buffer.byteLength(catalog)} bytes`);
