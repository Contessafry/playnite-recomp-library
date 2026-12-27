#!/usr/bin/env python3
"""Render a crisp RecompLauncher library icon as a PNG (16-256 px friendly)."""

from __future__ import annotations

import math
import struct
import zlib
from pathlib import Path


SIZE = 256


def clamp(value: float) -> int:
    return max(0, min(255, int(round(value))))


def mix(a, b, t):
    return tuple(a[i] + (b[i] - a[i]) * t for i in range(4))


def rounded_rect_alpha(x, y, left, top, right, bottom, radius):
    cx = min(max(x, left + radius), right - radius)
    cy = min(max(y, top + radius), bottom - radius)
    dx = x - cx
    dy = y - cy
    dist = math.hypot(dx, dy) - radius
    if dist <= -1.0:
        return 1.0
    if dist >= 1.0:
        return 0.0
    return 0.5 - dist / 2.0


def circle_alpha(x, y, cx, cy, radius):
    dist = math.hypot(x - cx, y - cy) - radius
    if dist <= -1.0:
        return 1.0
    if dist >= 1.0:
        return 0.0
    return 0.5 - dist / 2.0


def triangle_alpha(x, y, p1, p2, p3):
    def sign(a, b, c):
        return (a[0] - c[0]) * (b[1] - c[1]) - (b[0] - c[0]) * (a[1] - c[1])

    b1 = sign((x, y), p1, p2) < 0.0
    b2 = sign((x, y), p2, p3) < 0.0
    b3 = sign((x, y), p3, p1) < 0.0
    inside = (b1 == b2) and (b2 == b3)
    if inside:
        return 1.0

    # Soft edge: distance to nearest edge.
    def edge_dist(a, b):
        vx, vy = b[0] - a[0], b[1] - a[1]
        length = math.hypot(vx, vy) or 1.0
        t = max(0.0, min(1.0, ((x - a[0]) * vx + (y - a[1]) * vy) / (length * length)))
        px, py = a[0] + t * vx, a[1] + t * vy
        return math.hypot(x - px, y - py)

    dist = min(edge_dist(p1, p2), edge_dist(p2, p3), edge_dist(p3, p1))
    if dist >= 1.0:
        return 0.0
    return 1.0 - dist


def render():
    pixels = bytearray(SIZE * SIZE * 4)
    bg = (18, 28, 42, 255)
    ring = (46, 196, 182, 255)
    disc = (14, 92, 110, 255)
    play = (244, 247, 250, 255)
    accent = (242, 184, 75, 255)

    for y in range(SIZE):
        for x in range(SIZE):
            px = x + 0.5
            py = y + 0.5
            color = (0, 0, 0, 0)

            body = rounded_rect_alpha(px, py, 16, 16, 240, 240, 48)
            if body > 0:
                shade = 0.12 * ((py - 16) / 224.0)
                shaded = (
                    bg[0] * (1 - shade) + 10 * shade,
                    bg[1] * (1 - shade) + 18 * shade,
                    bg[2] * (1 - shade) + 28 * shade,
                    255,
                )
                color = mix(color, shaded, body)

            outer = circle_alpha(px, py, 128, 128, 78)
            inner = circle_alpha(px, py, 128, 128, 62)
            if outer > 0:
                color = mix(color, ring, outer)
            if inner > 0:
                color = mix(color, disc, inner)

            play_a = triangle_alpha(px, py, (112, 98), (112, 158), (162, 128))
            if play_a > 0:
                color = mix(color, play, play_a)

            chip = rounded_rect_alpha(px, py, 188, 188, 228, 228, 10)
            if chip > 0:
                color = mix(color, accent, chip)

            i = (y * SIZE + x) * 4
            pixels[i] = clamp(color[0])
            pixels[i + 1] = clamp(color[1])
            pixels[i + 2] = clamp(color[2])
            pixels[i + 3] = clamp(color[3])

    return bytes(pixels)


def write_png(path: Path, rgba: bytes, size: int) -> None:
    def chunk(tag: bytes, data: bytes) -> bytes:
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF)

    raw = b"".join(b"\x00" + rgba[y * size * 4 : (y + 1) * size * 4] for y in range(size))
    png = b"\x89PNG\r\n\x1a\n"
    png += chunk(b"IHDR", struct.pack(">IIBBBBB", size, size, 8, 6, 0, 0, 0))
    png += chunk(b"IDAT", zlib.compress(raw, 9))
    png += chunk(b"IEND", b"")
    path.write_bytes(png)


def main() -> None:
    root = Path(__file__).resolve().parents[1]
    target = root / "src" / "RecompLauncherLibrary.Plugin" / "icon.png"
    write_png(target, render(), SIZE)
    print(f"Wrote {target} ({target.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
