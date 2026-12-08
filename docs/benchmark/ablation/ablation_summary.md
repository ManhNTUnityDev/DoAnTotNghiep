# Kết quả Thực nghiệm 1 — Ablation Study (Static BT vs. Context-Adaptive BT)

Tổng số trận: **120**

## Bảng 4.3 — Tổng hợp theo cặp đấu

| Cặp đấu (Chaser vs. Runner) | Tỉ lệ Chaser thắng (Wilson 95% CI) | Thời gian bắt cuối (s) | Chaser target_switches (/phút) | Runner flee_flickers (/phút) | Runner decide_ms (ms/tick) |
| --- | --- | --- | --- | --- | --- |
| `static_static` (n = 30) | 66.7% (20/30; CI: 48.8–80.8%) | 52.36 ± 5.35 | 33.27 ± 4.87 | 66.23 ± 9.67 | 0.0176 ± 0.0014 |
| `adaptive_adaptive` (n = 30) | 90.0% (27/30; CI: 74.4–96.5%) | 44.10 ± 8.06 | 28.95 ± 8.08 | 7.33 ± 2.09 | 0.0455 ± 0.0041 |
| `adaptive_static` (n = 30) | 83.3% (25/30; CI: 66.4–92.7%) | 46.61 ± 5.97 | 24.15 ± 4.07 | 73.40 ± 11.66 | 0.0194 ± 0.0020 |
| `static_adaptive` (n = 30) | 83.3% (25/30; CI: 66.4–92.7%) | 42.79 ± 7.63 | 41.40 ± 8.70 | 5.73 ± 1.60 | 0.0336 ± 0.0026 |

## Kiểm định thống kê (Mann-Whitney U & Fisher's exact test)

- **Chaser `target_switches/min` (`static_*` vs `adaptive_*`):** 37.33 vs 26.55 (Mann-Whitney U = 1036.0, p = < 0.001)
- **Runner `flee_flickers/min` (`*_static` vs `*_adaptive`):** 69.81 vs 6.53 (Mann-Whitney U = 1.0, p = < 0.001)
- **Runner `decide_ms` (`*_static` vs `*_adaptive`):** 0.0185 ms vs 0.0395 ms (Mann-Whitney U = 90.5, p = < 0.001)
- **Hiệu quả Runner thích ứng (`static_static` vs `static_adaptive`):** `last_capture_s` Mann-Whitney U = 281.0, p = 0.0127; Win rate Fisher p = 0.2326
- **Hiệu quả Chaser thích ứng (`static_static` vs `adaptive_static`):** `last_capture_s` Mann-Whitney U = 370.0, p = 0.2398; Win rate Fisher p = 0.2326
