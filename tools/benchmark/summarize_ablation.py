"""Summarize an Ablation Study (Static BT vs Context-Adaptive BT) benchmark CSV
into a Markdown report (Table 4.3 + statistical tests) and publication-ready charts.

Usage:
  python3 tools/benchmark/summarize_ablation.py <ablation.csv> --out <dir>

Produces in <dir>:
  ablation_summary.md        Table 4.3 formatted for the thesis + Mann-Whitney U & Fisher tests
  ablation_stability.png     2-panel chart: Chaser target_switches/min & Runner flee_flickers/min
  ablation_capture_time.png  2-panel chart: last_capture_s boxplot & Runner decide_ms vs 0.035 ms
"""

import argparse
import csv
import math
import os
import statistics
import sys

ABLATION_ORDER = [
    "static_static",
    "adaptive_adaptive",
    "adaptive_static",
    "static_adaptive",
]

MATCHUP_LABELS = {
    "static_static": "Static Chaser\nStatic Runner\n(static_static)",
    "adaptive_adaptive": "Adaptive Chaser\nAdaptive Runner\n(adaptive_adaptive)",
    "adaptive_static": "Adaptive Chaser\nStatic Runner\n(adaptive_static)",
    "static_adaptive": "Static Chaser\nAdaptive Runner\n(static_adaptive)",
}


def load_rows(path):
    with open(path, newline="", encoding="utf-8") as handle:
        return list(csv.DictReader(handle))


def num(row, key):
    text = (row.get(key) or "").strip()
    if not text:
        return None
    try:
        return float(text)
    except ValueError:
        return None


def ordered_matchups(rows):
    present = {r["matchup"] for r in rows}
    known = [m for m in ABLATION_ORDER if m in present]
    return known + sorted(present - set(known))


def group(rows):
    out = {}
    for row in rows:
        out.setdefault(row["matchup"], []).append(row)
    return out


def mean_ci(values, z=1.96):
    values = [v for v in values if v is not None]
    if not values:
        return (None, None, None)
    m = statistics.fmean(values)
    if len(values) < 2:
        return (m, 0.0, 0.0)
    sd = statistics.stdev(values)
    return (m, z * sd / math.sqrt(len(values)), sd)


def wilson(k, n, z=1.96):
    if n == 0:
        return (None, None)
    p = k / n
    denom = 1.0 + z * z / n
    centre = (p + z * z / (2 * n)) / denom
    half = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / denom
    return (100.0 * max(0.0, centre - half), 100.0 * min(1.0, centre + half))


def fisher_exact_two_sided(a, b, c, d):
    n = a + b + c + d
    if n == 0:
        return None
    row1, col1 = a + b, a + c

    def prob(x):
        return (math.comb(row1, x) * math.comb(n - row1, col1 - x)) / math.comb(n, col1)

    lo = max(0, col1 - (n - row1))
    hi = min(row1, col1)
    p_obs = prob(a)
    total = sum(prob(x) for x in range(lo, hi + 1) if prob(x) <= p_obs + 1e-12)
    return min(1.0, total)


def mann_whitney_u_two_sided(xs, ys):
    """Two-sided Mann-Whitney U test with tie correction (normal approximation)."""
    xs = [v for v in xs if v is not None]
    ys = [v for v in ys if v is not None]
    n1, n2 = len(xs), len(ys)
    if n1 == 0 or n2 == 0:
        return (None, None)

    combined = sorted([(v, 0) for v in xs] + [(v, 1) for v in ys], key=lambda item: item[0])
    ranks_x = 0.0
    tie_term = 0.0
    i = 0
    n = n1 + n2
    while i < n:
        j = i
        while j + 1 < n and combined[j + 1][0] == combined[i][0]:
            j += 1
        avg_rank = 0.5 * (i + j) + 1.0
        count = j - i + 1
        if count > 1:
            tie_term += count * (count * count - 1)
        for k in range(i, j + 1):
            if combined[k][1] == 0:
                ranks_x += avg_rank
        i = j + 1

    u1 = ranks_x - n1 * (n1 + 1) / 2.0
    u2 = n1 * n2 - u1
    u = min(u1, u2)

    mu = n1 * n2 / 2.0
    denom_var = n * (n - 1)
    if denom_var == 0:
        return (u, 1.0)
    sigma_sq = (n1 * n2 / 12.0) * ((n + 1) - tie_term / denom_var)
    if sigma_sq <= 0:
        return (u, 1.0)
    z = (abs(u1 - mu) - 0.5) / math.sqrt(sigma_sq)
    z = max(0.0, z)
    p = math.erfc(z / math.sqrt(2.0))
    return (u, min(1.0, p))


def fmt(val, digits=2):
    return "—" if val is None else f"{val:.{digits}f}"


def fmt_p(p):
    if p is None:
        return "—"
    if p < 0.001:
        return "< 0.001"
    return f"{p:.4f}"


def write_summary(rows, out_path):
    grouped = group(rows)
    matchups = ordered_matchups(rows)

    lines = [
        "# Kết quả Thực nghiệm 1 — Ablation Study (Static BT vs. Context-Adaptive BT)",
        "",
        f"Tổng số trận: **{len(rows)}**",
        "",
        "## Bảng 4.3 — Tổng hợp theo cặp đấu",
        "",
        "| Cặp đấu (Chaser vs. Runner) | Tỉ lệ Chaser thắng (Wilson 95% CI) | Thời gian bắt cuối (s) | Chaser target_switches (/phút) | Runner flee_flickers (/phút) | Runner decide_ms (ms/tick) |",
        "| --- | --- | --- | --- | --- | --- |",
    ]

    for m in matchups:
        m_rows = grouped[m]
        n = len(m_rows)
        wins = sum(1 for r in m_rows if r.get("winner") == "ChasersWin")
        lo, hi = wilson(wins, n)
        win_pct = 100.0 * wins / n if n else 0.0

        lc_m, lc_ci, _ = mean_ci([num(r, "last_capture_s") for r in m_rows])
        ts_m, ts_ci, _ = mean_ci([num(r, "chaser_target_switches_per_min") for r in m_rows])
        ff_m, ff_ci, _ = mean_ci([num(r, "runner_flee_flickers_per_min") for r in m_rows])
        rd_m, rd_ci, _ = mean_ci([num(r, "runner_mean_decide_ms") for r in m_rows])

        lines.append(
            f"| `{m}` (n = {n}) "
            f"| {win_pct:.1f}% ({wins}/{n}; CI: {fmt(lo, 1)}–{fmt(hi, 1)}%) "
            f"| {fmt(lc_m, 2)} ± {fmt(lc_ci, 2)} "
            f"| {fmt(ts_m, 2)} ± {fmt(ts_ci, 2)} "
            f"| {fmt(ff_m, 2)} ± {fmt(ff_ci, 2)} "
            f"| {fmt(rd_m, 4)} ± {fmt(rd_ci, 4)} |"
        )

    lines.extend(["", "## Kiểm định thống kê (Mann-Whitney U & Fisher's exact test)", ""])

    static_chasers = [r for r in rows if r["matchup"].startswith("static_")]
    adaptive_chasers = [r for r in rows if r["matchup"].startswith("adaptive_")]
    static_runners = [r for r in rows if r["matchup"].endswith("_static")]
    adaptive_runners = [r for r in rows if r["matchup"].endswith("_adaptive")]

    if static_chasers and adaptive_chasers:
        u_ts, p_ts = mann_whitney_u_two_sided(
            [num(r, "chaser_target_switches_per_min") for r in static_chasers],
            [num(r, "chaser_target_switches_per_min") for r in adaptive_chasers],
        )
        m_st, _, _ = mean_ci([num(r, "chaser_target_switches_per_min") for r in static_chasers])
        m_ad, _, _ = mean_ci([num(r, "chaser_target_switches_per_min") for r in adaptive_chasers])
        lines.append(
            f"- **Chaser `target_switches/min` (`static_*` vs `adaptive_*`):** "
            f"{fmt(m_st, 2)} vs {fmt(m_ad, 2)} (Mann-Whitney U = {fmt(u_ts, 1)}, p = {fmt_p(p_ts)})"
        )

    if static_runners and adaptive_runners:
        u_ff, p_ff = mann_whitney_u_two_sided(
            [num(r, "runner_flee_flickers_per_min") for r in static_runners],
            [num(r, "runner_flee_flickers_per_min") for r in adaptive_runners],
        )
        m_st, _, _ = mean_ci([num(r, "runner_flee_flickers_per_min") for r in static_runners])
        m_ad, _, _ = mean_ci([num(r, "runner_flee_flickers_per_min") for r in adaptive_runners])
        lines.append(
            f"- **Runner `flee_flickers/min` (`*_static` vs `*_adaptive`):** "
            f"{fmt(m_st, 2)} vs {fmt(m_ad, 2)} (Mann-Whitney U = {fmt(u_ff, 1)}, p = {fmt_p(p_ff)})"
        )

        u_rd, p_rd = mann_whitney_u_two_sided(
            [num(r, "runner_mean_decide_ms") for r in static_runners],
            [num(r, "runner_mean_decide_ms") for r in adaptive_runners],
        )
        rd_st, _, _ = mean_ci([num(r, "runner_mean_decide_ms") for r in static_runners])
        rd_ad, _, _ = mean_ci([num(r, "runner_mean_decide_ms") for r in adaptive_runners])
        lines.append(
            f"- **Runner `decide_ms` (`*_static` vs `*_adaptive`):** "
            f"{fmt(rd_st, 4)} ms vs {fmt(rd_ad, 4)} ms (Mann-Whitney U = {fmt(u_rd, 1)}, p = {fmt_p(p_rd)})"
        )

    if "static_static" in grouped and "static_adaptive" in grouped:
        ss = grouped["static_static"]
        sa = grouped["static_adaptive"]
        u_lc, p_lc = mann_whitney_u_two_sided(
            [num(r, "last_capture_s") for r in ss],
            [num(r, "last_capture_s") for r in sa],
        )
        w_ss = sum(1 for r in ss if r.get("winner") == "ChasersWin")
        w_sa = sum(1 for r in sa if r.get("winner") == "ChasersWin")
        p_win = fisher_exact_two_sided(w_ss, len(ss) - w_ss, w_sa, len(sa) - w_sa)
        lines.append(
            f"- **Hiệu quả Runner thích ứng (`static_static` vs `static_adaptive`):** "
            f"`last_capture_s` Mann-Whitney U = {fmt(u_lc, 1)}, p = {fmt_p(p_lc)}; "
            f"Win rate Fisher p = {fmt_p(p_win)}"
        )

    if "static_static" in grouped and "adaptive_static" in grouped:
        ss = grouped["static_static"]
        ad_s = grouped["adaptive_static"]
        u_lc, p_lc = mann_whitney_u_two_sided(
            [num(r, "last_capture_s") for r in ss],
            [num(r, "last_capture_s") for r in ad_s],
        )
        w_ss = sum(1 for r in ss if r.get("winner") == "ChasersWin")
        w_as = sum(1 for r in ad_s if r.get("winner") == "ChasersWin")
        p_win = fisher_exact_two_sided(w_ss, len(ss) - w_ss, w_as, len(ad_s) - w_as)
        lines.append(
            f"- **Hiệu quả Chaser thích ứng (`static_static` vs `adaptive_static`):** "
            f"`last_capture_s` Mann-Whitney U = {fmt(u_lc, 1)}, p = {fmt_p(p_lc)}; "
            f"Win rate Fisher p = {fmt_p(p_win)}"
        )

    with open(out_path, "w", encoding="utf-8") as handle:
        handle.write("\n".join(lines) + "\n")


def plot_charts(rows, out_dir):
    try:
        import matplotlib
        matplotlib.use("Agg")
        import matplotlib.pyplot as plt
    except ImportError:
        print("warning: matplotlib not installed; skipped PNG charts", file=sys.stderr)
        return

    plt.rcParams.update({
        "font.size": 10,
        "axes.titlesize": 11,
        "axes.titleweight": "bold",
        "axes.grid": True,
        "grid.alpha": 0.25,
        "axes.axisbelow": True,
    })

    grouped = group(rows)
    matchups = ordered_matchups(rows)
    labels = [MATCHUP_LABELS.get(m, m) for m in matchups]
    x = list(range(len(matchups)))

    # --- Chart 1: ablation_stability.png (2-panel: target_switches/min & flee_flickers/min) ---
    fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(13.5, 5.4), dpi=300)
    fig.suptitle(
        f"Độ ổn định hành vi giữa Static BT và Context-Adaptive BT — Thực nghiệm 1 (n = {len(rows)} trận)",
        fontsize=12.5,
        fontweight="bold",
        y=0.98,
    )

    ts_means, ts_cis, ts_colors = [], [], []
    ff_means, ff_cis, ff_colors = [], [], []
    for m in matchups:
        m_rows = grouped[m]
        m1, ci1, _ = mean_ci([num(r, "chaser_target_switches_per_min") for r in m_rows])
        m2, ci2, _ = mean_ci([num(r, "runner_flee_flickers_per_min") for r in m_rows])
        ts_means.append(m1 or 0.0)
        ts_cis.append(ci1 or 0.0)
        ts_colors.append("#2b7bba" if m.startswith("adaptive_") else "#d95f5f")
        ff_means.append(m2 or 0.0)
        ff_cis.append(ci2 or 0.0)
        ff_colors.append("#2ca07a" if m.endswith("_adaptive") else "#e8832a")

    bars1 = ax1.bar(x, ts_means, yerr=ts_cis, capsize=5, width=0.56, color=ts_colors, edgecolor="#1f2937", linewidth=0.7)
    ax1.set_title("(a) Tần suất Chaser đổi mục tiêu (target_switches/phút)")
    ax1.set_ylabel("Số lần đổi mục tiêu / phút (TB ± 95% CI)")
    ax1.set_xticks(x)
    ax1.set_xticklabels(labels, fontsize=8.5)
    ts_top = max([v + c for v, c in zip(ts_means, ts_cis)] + [1.0])
    ax1.set_ylim(0, ts_top * 1.18)
    for bar, val, ci in zip(bars1, ts_means, ts_cis):
        ax1.text(bar.get_x() + bar.get_width() / 2, val + ci + ax1.get_ylim()[1] * 0.02,
                 f"{val:.2f}", ha="center", va="bottom", fontsize=9, fontweight="bold")

    bars2 = ax2.bar(x, ff_means, yerr=ff_cis, capsize=5, width=0.56, color=ff_colors, edgecolor="#1f2937", linewidth=0.7)
    ax2.set_title("(b) Tần suất Runner giật trạng thái Flee ↔ Wander (/phút)")
    ax2.set_ylabel("Số lần giật trạng thái / phút (TB ± 95% CI)")
    ax2.set_xticks(x)
    ax2.set_xticklabels(labels, fontsize=8.5)
    ff_top = max([v + c for v, c in zip(ff_means, ff_cis)] + [1.0])
    ax2.set_ylim(0, ff_top * 1.18)
    for bar, val, ci in zip(bars2, ff_means, ff_cis):
        ax2.text(bar.get_x() + bar.get_width() / 2, val + ci + ax2.get_ylim()[1] * 0.02,
                 f"{val:.2f}", ha="center", va="bottom", fontsize=9, fontweight="bold")

    fig.tight_layout(rect=[0, 0, 1, 0.93])
    fig.savefig(os.path.join(out_dir, "ablation_stability.png"), dpi=300)
    plt.close(fig)

    # --- Chart 2: ablation_capture_time.png (2-panel: last_capture_s boxplot & Runner decide_ms) ---
    fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(13.5, 5.4), dpi=300)
    fig.suptitle(
        f"Thời gian bắt giữ và chi phí quyết định giữa Static BT và Context-Adaptive BT (n = {len(rows)} trận)",
        fontsize=12.5,
        fontweight="bold",
        y=0.98,
    )

    series = [[num(r, "last_capture_s") for r in grouped[m] if num(r, "last_capture_s") is not None] for m in matchups]
    bp = ax1.boxplot(
        [s if s else [0.0] for s in series],
        positions=x,
        widths=0.45,
        patch_artist=True,
        showmeans=True,
        meanprops={"marker": "D", "markerfacecolor": "#d62728", "markeredgecolor": "#d62728", "markersize": 5},
        medianprops={"color": "#e87d1e", "linewidth": 2.0},
    )
    for patch, m in zip(bp["boxes"], matchups):
        patch.set_facecolor("#d6f0e6" if m.endswith("_adaptive") else "#dbeafe")
        patch.set_edgecolor("#1e293b")
    ax1.set_title("(a) Phân bố thời gian bắt giữ Runner cuối (last_capture_s)")
    ax1.set_ylabel("Thời điểm bắt Runner cuối cùng (giây)")
    ax1.set_xticks(x)
    ax1.set_xticklabels(labels, fontsize=8.5)
    ax1.set_ylim(0, 92)
    for pos, s in zip(x, series):
        if s:
            ax1.text(pos, 2.2, f"TB: {statistics.fmean(s):.1f}s", ha="center", va="bottom",
                     fontsize=8.5, fontweight="bold", color="#991b1b")

    rd_means, rd_cis, rd_colors = [], [], []
    for m in matchups:
        m_rows = grouped[m]
        m_val, ci_val, _ = mean_ci([num(r, "runner_mean_decide_ms") for r in m_rows])
        rd_means.append(m_val or 0.0)
        rd_cis.append(ci_val or 0.0)
        rd_colors.append("#2ca07a" if m.endswith("_adaptive") else "#e8832a")

    bars_rd = ax2.bar(x, rd_means, yerr=rd_cis, capsize=5, width=0.52, color=rd_colors, edgecolor="#1f2937", linewidth=0.7)
    ax2.axhline(0.035, color="#dc2626", linestyle="--", linewidth=1.3, label="Ngưỡng hiệu năng 0,035 ms/tick")
    ax2.set_title("(b) Thời gian quyết định TB của Runner (decide_ms)")
    ax2.set_ylabel("Thời gian quyết định trung bình (ms / tick)")
    ax2.set_xticks(x)
    ax2.set_xticklabels(labels, fontsize=8.5)
    ax2.set_ylim(0, max(max(rd_means + [0.035]) * 1.25, 0.042))
    ax2.legend(loc="upper right", fontsize=8.5)
    for bar, val, ci in zip(bars_rd, rd_means, rd_cis):
        ax2.text(bar.get_x() + bar.get_width() / 2, val + ci + ax2.get_ylim()[1] * 0.02,
                 f"{val:.4f}", ha="center", va="bottom", fontsize=9, fontweight="bold")

    fig.tight_layout(rect=[0, 0, 1, 0.93])
    fig.savefig(os.path.join(out_dir, "ablation_capture_time.png"), dpi=300)
    plt.close(fig)


def main():
    parser = argparse.ArgumentParser(description="Summarize Static BT vs Context-Adaptive BT ablation CSV.")
    parser.add_argument("csv_path", help="Path to ablation CSV produced by SimulationRunner")
    parser.add_argument("--out", required=True, help="Output directory for ablation_summary.md and PNG charts")
    args = parser.parse_args()

    os.makedirs(args.out, exist_ok=True)
    rows = load_rows(args.csv_path)
    if not rows:
        print("error: CSV has no rows", file=sys.stderr)
        sys.exit(1)

    summary_path = os.path.join(args.out, "ablation_summary.md")
    write_summary(rows, summary_path)
    plot_charts(rows, args.out)
    print(f"Wrote {summary_path} and charts in {args.out}")


if __name__ == "__main__":
    main()
