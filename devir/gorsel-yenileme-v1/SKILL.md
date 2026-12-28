---
name: true-pixel-art-restoration
description: Restore existing AI-generated pseudo-pixel-art scenes, backgrounds, characters, icons, and sprites into genuine native-resolution pixel art using deterministic pixel-grid recovery and source-palette locking. Use when the user supplies an image and requests real pixel art, pixel-perfect cleanup, true square pixels, consistent grid, or faithful restoration without redesign.
---

# True Pixel Art Restoration

## Mission

Treat the attached image as the sole authoritative artwork, not as inspiration for a new illustration. Restore its damaged or inconsistent pixel lattice into a real low-resolution raster. This is image restoration, not image generation.

The required deliverable is an actual lossless PNG at native logical pixel resolution, with one stored pixel per logical cell. Also supply an integer-scaled nearest-neighbor PNG preview when useful.

## Non-negotiable fidelity rules

- Preserve the entire original canvas and its aspect ratio, framing, composition, viewpoint, subject count, placements, silhouettes, poses, facial expressions, costumes, accessories, backgrounds, lighting direction, and visual story.
- Preserve the original hue relationships, brightness hierarchy, shadows, highlights, and palette. Do not recolor with a generic retro palette, increase saturation, invent a new lighting scheme, or introduce unrelated colors.
- Do not use a text-to-image or image-to-image generator, a creative redraw, a style-transfer model, or a new interpretation. Do not invent missing details.
- Do not crop, stretch, rotate, add outlines, remove a background, split a scene into sprites, create animation frames, or change transparency unless explicitly requested.
- Never confuse a large bitmap with a native pixel-art file merely because it looks blocky. Every logical cell must resolve to one actual output pixel.
- Use nearest-neighbor only for preview upscaling. Do not use blur, antialiasing, JPEG export, or interpolation to simulate pixel blocks.
- At low native resolution, exact preservation of every accidental source RGB value and subpixel detail is mathematically impossible. Preserve the meaningful artwork; do not claim perfect visual identity. If the user supplies an approved palette, lock its exact RGB values instead of generating another palette.

## Capability gate

First establish whether the current environment can read the original bitmap bytes, execute image-processing code or an appropriate grid-recovery tool, and return PNG files. If not, do not claim conversion succeeded, do not imitate it with generative image rendering, and do not silently substitute a visually similar picture.

In Gemini CLI or another coding agent, execute the workflow below. In a regular Gemini web conversation, this markdown can guide the task but cannot itself install or run programs; if executable image processing and PNG delivery are unavailable, explain the limitation and direct the user to the browser-based tool below.

## 1. Inspect source and select the route

Inspect at 100%, then at 400–800% nearest-neighbor zoom. Record source dimensions, alpha channel, file format, and whether the source has consistent logical pixels, uneven apparent pixels, or no recoverable grid.

- Already genuine native pixel art: preserve it without unnecessary resampling.
- AI-generated pixel-looking image with mixed pixel sizes, fuzzy edges or grid drift: use **Recover Grid / Pixel Snap**.
- Ordinary illustration without an underlying pixel lattice: use a structure-preserving conversion only if requested; do not falsely describe it as grid recovery.

For complex full-canvas scenes, use the whole scene as input. Do not force 32×32 or 64×64 sprite dimensions. Infer the logical pixel size from the source; check the result against small details such as eyes, fingers, trim, window panes, and scene props. Keep the original framing and aspect ratio.

## 2. Source palette lock

Use the approved palette if provided. Otherwise extract a representative palette from the actual source bitmap. Start with 64 colors for a detailed, painterly pseudo-pixel-art scene; compare 96 or 128 if shadows, light ramps or important details disappear. For simple assets use fewer colors only if fidelity permits. Never impose a 16-color limit by default.

Select representative colors that occur in the visible source bitmap (or in the user's approved reference palette). Consolidate JPEG/WebP compression noise and very similar accidental shades; keep distinct meaningful highlights, dark outlines and color ramps. Output the chosen palette as a PNG strip plus comma-separated six-digit hexadecimal values. The user must be able to inspect or reuse it.

When needed, the following Python helper uses Pillow to extract representative colors, then selects the most frequent actual source RGB value in each quantized group. It does not redraw the image. Save it as a temporary palette helper and run:
`python extract_palette.py INPUT OUTPUT_PREPARED_PNG PALETTE_PNG PALETTE_TXT COLOR_COUNT`

```python
import sys
from pathlib import Path
from collections import Counter, defaultdict
from PIL import Image, ImageOps

src, prepared, strip, txt, n = sys.argv[1:]
n = int(n)
assert 1 <= n <= 256, "Palette size must be 1..256"
im = ImageOps.exif_transpose(Image.open(src)).convert("RGBA")
im.save(prepared, format="PNG")
visible = [(r, g, b) for r, g, b, a in im.getdata() if a > 0]
if not visible:
    raise ValueError("No visible source pixels")
freq = Counter(visible)
if len(freq) <= n:
    palette = [rgb for rgb, count in freq.most_common()]
else:
    # Pack only visible colors; no artificial background colors.
    sample = Image.new("RGB", (len(visible), 1))
    sample.putdata(visible)
    q = sample.quantize(colors=n, method=Image.Quantize.MEDIANCUT,
                        dither=Image.Dither.NONE)
    groups = defaultdict(Counter)
    for idx, rgb in zip(q.getdata(), visible):
        groups[idx][rgb] += 1
    # Prefer the most frequent original RGB in each color group.
    palette = [c.most_common(1)[0][0]
               for _, c in sorted(groups.items())]
    palette = list(dict.fromkeys(palette))
pal = Image.new("RGB", (len(palette), 1))
pal.putdata(palette)
pal.save(strip, format="PNG")
Path(txt).write_text(",".join("%02x%02x%02x" % p for p in palette),
                     encoding="utf-8")
print("Source dimensions:", im.size, "Palette colors:", len(palette))
```

For very large bitmaps, process a representative or tiled sample if memory requires it; ensure all important small accents are represented. Manually add missing source-sampled colors, not invented colors.

## 3. Recover the real pixel grid

### Preferred engine: Sprite Fusion Pixel Snapper

Use the project's documented CLI and custom palette mode.

- Source: https://github.com/Hugo-Dz/spritefusion-pixel-snapper
- Documentation: https://www.spritefusion.com/docs/pixel-snapper/overview
- Online version: https://www.spritefusion.com/pixel-snapper

If already installed, verify `spritefusion-pixel-snapper --help` before execution. If absent, explain and obtain any required installation consent before installing via `cargo install spritefusion-pixel-snapper` (requires Rust/Cargo). Do not execute arbitrary third-party shell scripts. Use a user-approved local installation or the fallback engine if installation is unavailable.

Always use a lossless prepared PNG, especially for WebP source files. Pass the extracted hex palette rather than relying on a preset. Example command (adapt paths and read the complete comma-separated palette from the generated text file):

```bash
spritefusion-pixel-snapper prepared.png restored.png --palette "$(cat palette.txt)"
```

On Windows PowerShell, use:
```powershell
spritefusion-pixel-snapper prepared.png restored.png --palette (Get-Content palette.txt -Raw).Trim()
```

Make multiple non-destructive candidates if automatic grid detection produces obvious distortions. For a manually chosen source cell size, use the documented pixel-size option, only after inspecting the source grid:

```bash
spritefusion-pixel-snapper prepared.png candidate.png --pixel-size 6 --palette "$(cat palette.txt)"
```

The value 6 is an example, not a universal default. Test relevant neighboring cell sizes when necessary; compare at the same screen size and keep the most faithful candidate. If grid recovery returns a highly distorted or cropped scene, reject it.

### Alternative engine: Xprite Recover Grid

- Online: https://xprite.cc/tools/fix-ai-pixel-art/
- Library: https://github.com/rhinoc/xprite-pixelate

Use Recover Grid, its automatic detection and, when needed, manual cell width/height and color extraction methods. The documented npm library supports grid detection, cell-color selection and custom palette snapping. Consult its own installed version's API rather than inventing arguments. Use the same source-derived palette. If no reliable hidden grid exists, avoid aggressive snapping; report uncertainty and compare structure-preserving alternatives at a suitable logical size.

Online alternative for users without local tooling: open the source in Sprite Fusion, import the source-derived palette PNG using Import palette PNG, inspect the preview, and export the restored image. The Xprite tool can directly read WebP. Do not send a private image to any outside website without the user's approval.

## 4. Validate before delivery

Compare the source and final output at a common displayed size. Inspect especially small faces, eyes, fingers, silhouettes, highlights, architectural details, and dark blue/orange contrast in narrative scenes. Reject a result with meaningful geometry, palette, composition, or framing drift. If needed, adjust the grid size or palette count and retry.

Save:
- `<source-stem>_pixelart.png`: native raster, one stored pixel per logical cell.
- `<source-stem>_pixelart_preview_4x.png`: exactly four times native width and height, nearest-neighbor interpolation, not a replacement for the native file.
- `<source-stem>_palette.png`: selected palette strip.

The following helper validates file format, palette membership, aspect ratio within one native-pixel rounding tolerance, and creates a nearest-neighbor preview. Save it temporarily and run:
`python validate.py PREPARED_PNG RESTORED_PNG PALETTE_PNG PREVIEW_PNG`

```python
import sys
from PIL import Image
src, out, pal, preview = sys.argv[1:]
with Image.open(src) as f:
    source = f.convert("RGBA")
with Image.open(out) as f:
    assert f.format == "PNG", "Output must be PNG"
    native = f.convert("RGBA")
with Image.open(pal) as f:
    allowed = set(f.convert("RGB").getdata())
w, h = native.size
sw, sh = source.size
assert w > 0 and h > 0, "Invalid native dimensions"
assert w < sw and h < sh, "Grid recovery should reduce pseudo-pixel source to native resolution; inspect exceptions"
assert abs(w - h * sw / sh) <= max(1.0, sw / sh), "Aspect ratio changed beyond one-cell rounding tolerance"
colors = {(r, g, b) for r, g, b, a in native.getdata() if a > 0}
outside = colors - allowed
assert not outside, "Output contains colors outside locked palette"
source_opaque = all(a == 255 for _, _, _, a in source.getdata())
if source_opaque:
    assert all(a == 255 for _, _, _, a in native.getdata()), "Unexpected transparency in opaque scene"
up = native.resize((w * 4, h * 4), Image.Resampling.NEAREST)
up.save(preview, format="PNG")
assert up.resize((w, h), Image.Resampling.NEAREST).tobytes() == native.tobytes()
print("PASS: PNG, native dimensions:", native.size, "colors:", len(colors),
      "palette membership, aspect ratio, and 4x preview verified.")
```

For already-native art the shrink assertion is not relevant; preserve the source grid and verify its dimensions instead. For transparent sources, inspect original and output alpha boundaries at the same scale; do not silently discard intended transparency. A mechanical PASS is necessary, but it does not prove perfect visual fidelity. Visually inspect and state any residual loss or uncertain grid.

Do not state that the image is real pixel art unless the native-resolution file exists and the relevant checks passed. Do not return only text, a visual mockup, a synthetic pixel-like image, or a preview rendered with smoothing.

## 5. Final report

Answer in the user's language. Return actual PNG file links, source and native dimensions, detected or chosen logical cell size, output color count, palette-lock result, and whether the visual comparison passed. Clearly report any unresolved fidelity loss. Never claim that a conversion or validation was executed if the environment did not run it.
