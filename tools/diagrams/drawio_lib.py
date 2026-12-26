"""
Clean draw.io-style diagram drawing primitives rendered at 2x supersampling with Pillow.
Style: pure white canvas, white shapes with crisp black borders, pure black Arial text,
orthogonal straight-line arrows (90-degree routing), clean white-backed edge labels.
"""
import math
from PIL import Image, ImageDraw, ImageFont

FONT_REG = "/System/Library/Fonts/Supplemental/Arial.ttf"
FONT_BOLD = "/System/Library/Fonts/Supplemental/Arial Bold.ttf"
FONT_ITALIC = "/System/Library/Fonts/Supplemental/Arial Italic.ttf"
FONT_BOLD_ITALIC = "/System/Library/Fonts/Supplemental/Arial Bold Italic.ttf"

BLACK = (0, 0, 0)
WHITE = (255, 255, 255)
DARK_GRAY = (45, 45, 45)
LIGHT_BORDER = (110, 110, 110)


class DrawIOCanvas:
    def __init__(self, width, height, scale=2):
        self.w = width
        self.h = height
        self.s = scale
        self.img = Image.new("RGB", (width * scale, height * scale), WHITE)
        self.d = ImageDraw.Draw(self.img)
        self._font_cache = {}

    def font(self, size, bold=False, italic=False):
        key = (size, bold, italic)
        if key not in self._font_cache:
            if bold and italic:
                path = FONT_BOLD_ITALIC
            elif bold:
                path = FONT_BOLD
            elif italic:
                path = FONT_ITALIC
            else:
                path = FONT_REG
            self._font_cache[key] = ImageFont.truetype(path, int(round(size * self.s)))
        return self._font_cache[key]

    def _p(self, x, y):
        return (x * self.s, y * self.s)

    def _measure_line(self, text, font):
        bb = self.d.textbbox((0, 0), text, font=font)
        return bb[2] - bb[0], bb[3] - bb[1]

    def _draw_lines(self, cx, cy, lines, align="center", line_gap=5):
        """
        lines: list of (text, size, bold, italic) or plain strings (uses size=15).
        """
        parsed = []
        for item in lines:
            if isinstance(item, str):
                parsed.append((item, 15, False, False))
            else:
                text = item[0]
                size = item[1] if len(item) > 1 else 15
                bold = item[2] if len(item) > 2 else False
                italic = item[3] if len(item) > 3 else False
                parsed.append((text, size, bold, italic))

        heights = []
        widths = []
        fonts = []
        for text, size, bold, italic in parsed:
            f = self.font(size, bold, italic)
            fonts.append(f)
            w, h = self._measure_line(text if text else "Ag", f)
            # Use consistent line height from font metrics
            ascent, descent = f.getmetrics()
            lh = ascent + descent
            widths.append(w)
            heights.append(lh)

        gap_px = line_gap * self.s
        total_h = sum(heights) + gap_px * max(0, len(heights) - 1)
        y = cy * self.s - total_h / 2.0

        for (text, size, bold, italic), f, w, lh in zip(parsed, fonts, widths, heights):
            if align == "left":
                x = cx * self.s
            elif align == "right":
                x = cx * self.s - w
            else:
                x = cx * self.s - w / 2.0
            self.d.text((x, y), text, font=f, fill=BLACK)
            y += lh + gap_px

    def box(self, x, y, w, h, lines, radius=0, border_width=2, dashed=False, align="center", pad_x=14, line_gap=4, fill=WHITE):
        """Draw a draw.io rectangle (sharp or slightly rounded) with centered or left-aligned text."""
        x0, y0 = x * self.s, y * self.s
        x1, y1 = (x + w) * self.s, (y + h) * self.s
        bw = max(1, int(round(border_width * self.s)))
        if radius > 0 and not dashed:
            self.d.rounded_rectangle((x0, y0, x1, y1), radius=radius * self.s, fill=fill, outline=BLACK, width=bw)
        else:
            self.d.rectangle((x0, y0, x1, y1), fill=fill, outline=None if dashed else BLACK, width=bw)
            if dashed:
                self._dashed_rect(x, y, w, h, border_width=border_width)
        if lines:
            tx = (x + pad_x) if align == "left" else (x + w / 2.0)
            self._draw_lines(tx, y + h / 2.0, lines, align=align, line_gap=line_gap)
        return (x, y, w, h)

    def _dashed_rect(self, x, y, w, h, border_width=1.5, dash=8, gap=5):
        self.dashed_line(x, y, x + w, y, width=border_width, dash=dash, gap=gap)
        self.dashed_line(x + w, y, x + w, y + h, width=border_width, dash=dash, gap=gap)
        self.dashed_line(x + w, y + h, x, y + h, width=border_width, dash=dash, gap=gap)
        self.dashed_line(x, y + h, x, y, width=border_width, dash=dash, gap=gap)

    def group_box(self, x, y, w, h, title, title_size=16, dashed=False, border_width=1.6):
        """Draw a clean draw.io container/group box with title at top."""
        self.box(x, y, w, h, [], radius=0, border_width=border_width, dashed=dashed, fill=WHITE)
        f = self.font(title_size, bold=True)
        tw, th = self._measure_line(title, f)
        self.d.text(((x + w / 2.0) * self.s - tw / 2.0, (y + 10) * self.s), title, font=f, fill=BLACK)
        # subtle divider under title or clean whitespace
        return (x, y, w, h)

    def diamond(self, cx, cy, w, h, lines, border_width=2, line_gap=4):
        """Draw a flowchart decision diamond centered at (cx, cy) with total width w and height h."""
        pts = [
            self._p(cx, cy - h / 2.0),
            self._p(cx + w / 2.0, cy),
            self._p(cx, cy + h / 2.0),
            self._p(cx - w / 2.0, cy),
        ]
        self.d.polygon(pts, fill=WHITE, outline=BLACK)
        bw = max(1, int(round(border_width * self.s)))
        for i in range(4):
            self.d.line([pts[i], pts[(i + 1) % 4]], fill=BLACK, width=bw)
        if lines:
            self._draw_lines(cx, cy, lines, align="center", line_gap=line_gap)
        return (cx - w / 2.0, cy - h / 2.0, w, h)

    def circle(self, cx, cy, r, lines, border_width=2, line_gap=3):
        """Draw a state circle / ellipse centered at (cx, cy) with radius r (or (rx, ry))."""
        rx, ry = (r, r) if isinstance(r, (int, float)) else r
        bw = max(1, int(round(border_width * self.s)))
        self.d.ellipse(
            ((cx - rx) * self.s, (cy - ry) * self.s, (cx + rx) * self.s, (cy + ry) * self.s),
            fill=WHITE,
            outline=BLACK,
            width=bw,
        )
        if lines:
            self._draw_lines(cx, cy, lines, align="center", line_gap=line_gap)
        return (cx - rx, cy - ry, rx * 2, ry * 2)

    def cylinder(self, x, y, w, h, lines, border_width=2, line_gap=4):
        """Draw a draw.io database/environment cylinder."""
        eh = min(28, h * 0.22)
        bw = max(1, int(round(border_width * self.s)))
        # Body fill
        self.d.rectangle(((x) * self.s, (y + eh / 2) * self.s, (x + w) * self.s, (y + h - eh / 2) * self.s), fill=WHITE)
        # Bottom ellipse
        self.d.ellipse((x * self.s, (y + h - eh) * self.s, (x + w) * self.s, (y + h) * self.s), fill=WHITE, outline=BLACK, width=bw)
        # Mask top half of bottom ellipse
        self.d.rectangle(((x + 1) * self.s, (y + eh / 2) * self.s, (x + w - 1) * self.s, (y + h - eh / 2) * self.s), fill=WHITE)
        # Vertical side lines
        self.d.line([(x * self.s, (y + eh / 2) * self.s), (x * self.s, (y + h - eh / 2) * self.s)], fill=BLACK, width=bw)
        self.d.line([((x + w) * self.s, (y + eh / 2) * self.s), ((x + w) * self.s, (y + h - eh / 2) * self.s)], fill=BLACK, width=bw)
        # Top ellipse
        self.d.ellipse((x * self.s, y * self.s, (x + w) * self.s, (y + eh) * self.s), fill=WHITE, outline=BLACK, width=bw)
        if lines:
            self._draw_lines(x + w / 2.0, y + eh / 2.0 + (h - eh / 2.0) / 2.0, lines, align="center", line_gap=line_gap)
        return (x, y, w, h)

    def uml_class(self, x, y, w, header_lines, field_lines, method_lines, border_width=2, font_size=13):
        """Draw a standard draw.io 3-compartment UML class box. Returns (x, y, w, total_h)."""
        pad_y = 8
        line_h = font_size + 5
        h_hdr = max(36, len(header_lines) * (font_size + 6) + 14)
        h_fld = max(24, len(field_lines) * line_h + 14) if field_lines else 16
        h_mth = max(24, len(method_lines) * line_h + 14) if method_lines else 16
        total_h = h_hdr + h_fld + h_mth

        bw = max(1, int(round(border_width * self.s)))
        self.d.rectangle((x * self.s, y * self.s, (x + w) * self.s, (y + total_h) * self.s), fill=WHITE, outline=BLACK, width=bw)
        # Dividers
        y_div1 = y + h_hdr
        y_div2 = y + h_hdr + h_fld
        self.d.line([(x * self.s, y_div1 * self.s), ((x + w) * self.s, y_div1 * self.s)], fill=BLACK, width=bw)
        self.d.line([(x * self.s, y_div2 * self.s), ((x + w) * self.s, y_div2 * self.s)], fill=BLACK, width=bw)

        self._draw_lines(x + w / 2.0, y + h_hdr / 2.0, header_lines, align="center", line_gap=3)
        if field_lines:
            self._draw_lines(x + 12, y_div1 + h_fld / 2.0, field_lines, align="left", line_gap=4)
        if method_lines:
            self._draw_lines(x + 12, y_div2 + h_mth / 2.0, method_lines, align="left", line_gap=4)
        return (x, y, w, total_h)

    def dashed_line(self, x0, y0, x1, y1, width=1.8, dash=8, gap=6, color=BLACK):
        dx, dy = x1 - x0, y1 - y0
        dist = math.hypot(dx, dy)
        if dist < 1e-3:
            return
        ux, uy = dx / dist, dy / dist
        bw = max(1, int(round(width * self.s)))
        pos = 0.0
        while pos < dist:
            seg_end = min(dist, pos + dash)
            p0 = self._p(x0 + ux * pos, y0 + uy * pos)
            p1 = self._p(x0 + ux * seg_end, y0 + uy * seg_end)
            self.d.line([p0, p1], fill=color, width=bw)
            pos += dash + gap

    def _draw_arrowhead(self, x0, y0, x1, y1, head_len=11, head_w=6.5, style="solid", width=1.8):
        """
        style: 'solid' (filled black triangle), 'hollow' (UML inheritance white triangle), 'open' (V arrow)
        """
        dx, dy = x1 - x0, y1 - y0
        dist = math.hypot(dx, dy)
        if dist < 1e-3:
            return
        ux, uy = dx / dist, dy / dist
        px, py = -uy, ux
        tip = self._p(x1, y1)
        left = self._p(x1 - ux * head_len + px * head_w, y1 - uy * head_len + py * head_w)
        right = self._p(x1 - ux * head_len - px * head_w, y1 - uy * head_len - py * head_w)
        bw = max(1, int(round(width * self.s)))
        if style == "solid":
            self.d.polygon([tip, left, right], fill=BLACK)
        elif style == "hollow":
            self.d.polygon([tip, left, right], fill=WHITE, outline=BLACK)
            self.d.line([tip, left], fill=BLACK, width=bw)
            self.d.line([left, right], fill=BLACK, width=bw)
            self.d.line([right, tip], fill=BLACK, width=bw)
        else:
            self.d.line([left, tip], fill=BLACK, width=bw)
            self.d.line([right, tip], fill=BLACK, width=bw)

    def polyline_arrow(self, points, width=1.8, dashed=False, head="solid", head_len=11, head_w=6.5, label=None, label_pos=None, label_size=13):
        """Draw a straight-segment polyline (typically orthogonal 90-deg waypoints) with arrowhead and optional white-backed label."""
        if len(points) < 2:
            return
        bw = max(1, int(round(width * self.s)))
        # Shorten final segment slightly so thick line doesn't poke past arrowhead tip
        pts = list(points)
        x0, y0 = pts[-2]
        x1, y1 = pts[-1]
        dx, dy = x1 - x0, y1 - y0
        dist = math.hypot(dx, dy)
        if head in ("solid", "hollow") and dist > head_len:
            trim = head_len * 0.75 if head == "solid" else head_len
            pts[-1] = (x1 - dx / dist * trim, y1 - dy / dist * trim)

        for i in range(len(pts) - 1):
            ax, ay = pts[i]
            bx, by = pts[i + 1]
            if dashed:
                self.dashed_line(ax, ay, bx, by, width=width)
            else:
                self.d.line([self._p(ax, ay), self._p(bx, by)], fill=BLACK, width=bw)

        if head:
            self._draw_arrowhead(x0, y0, x1, y1, head_len=head_len, head_w=head_w, style=head, width=width)

        if label:
            if label_pos is None:
                # Midpoint of middle segment
                mid_i = (len(points) - 1) // 2
                lx = (points[mid_i][0] + points[mid_i + 1][0]) / 2.0
                ly = (points[mid_i][1] + points[mid_i + 1][1]) / 2.0
            else:
                lx, ly = label_pos
            self.edge_label(lx, ly, label, size=label_size)

    def edge_label(self, cx, cy, lines, size=13, bold=False, pad_x=5, pad_y=3):
        """Draw clean black text on a pure white pill/box so it sits crisply over straight lines."""
        if isinstance(lines, str):
            lines = [(l, size, bold, False) for l in lines.split("\n")]
        else:
            lines = [(l, size, bold, False) if isinstance(l, str) else l for l in lines]

        max_w = 0
        total_h = 0
        gap_px = 3 * self.s
        for idx, item in enumerate(lines):
            txt = item[0]
            sz = item[1] if len(item) > 1 else size
            b = item[2] if len(item) > 2 else bold
            it = item[3] if len(item) > 3 else False
            f = self.font(sz, b, it)
            w, _ = self._measure_line(txt, f)
            asc, desc = f.getmetrics()
            max_w = max(max_w, w)
            total_h += (asc + desc) + (gap_px if idx > 0 else 0)

        rw = max_w / self.s + pad_x * 2
        rh = total_h / self.s + pad_y * 2
        self.d.rectangle(
            ((cx - rw / 2.0) * self.s, (cy - rh / 2.0) * self.s, (cx + rw / 2.0) * self.s, (cy + rh / 2.0) * self.s),
            fill=WHITE,
        )
        self._draw_lines(cx, cy, lines, align="center", line_gap=3)

    def text(self, x, y, text, size=14, bold=False, italic=False, align="center"):
        self._draw_lines(x, y, [(text, size, bold, italic)], align=align)

    def self_loop_arrow(self, x, y, loop_w=46, loop_h=28, width=1.8, label=None, label_dx=0, label_dy=-14, label_size=13):
        """Clean sequence-diagram right-side self-call loop arrow."""
        pts = [(x, y), (x + loop_w, y), (x + loop_w, y + loop_h), (x, y + loop_h)]
        self.polyline_arrow(pts, width=width, head="solid", head_len=10, head_w=6)
        if label:
            self.text(x + label_dx, y + label_dy, label, size=label_size, align="center")

    def loop_frame(self, x, y, w, h, tag="loop", guard="", border_width=1.6):
        """Draw a standard UML sequence diagram combined fragment (loop) box."""
        self.box(x, y, w, h, [], border_width=border_width, dashed=False, fill=WHITE)
        # Top-left pentagon tag
        tw = max(56, len(tag) * 11 + 22)
        th = 26
        pts = [
            self._p(x, y),
            self._p(x + tw, y),
            self._p(x + tw, y + th - 8),
            self._p(x + tw - 8, y + th),
            self._p(x, y + th),
        ]
        bw = max(1, int(round(border_width * self.s)))
        self.d.polygon(pts, fill=WHITE, outline=BLACK)
        for i in range(len(pts)):
            self.d.line([pts[i], pts[(i + 1) % len(pts)]], fill=BLACK, width=bw)
        self.text(x + tw / 2.0 - 2, y + th / 2.0, tag, size=13, bold=True)
        if guard:
            self.text(x + tw + 12, y + th / 2.0, guard, size=13, bold=False, align="left")

    def save(self, path):
        out = self.img.resize((self.w, self.h), Image.LANCZOS)
        out.save(path, "PNG", optimize=True)
        print(f"Saved {path} ({self.w}x{self.h})")
