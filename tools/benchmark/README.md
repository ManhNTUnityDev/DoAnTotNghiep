# Benchmark tools

`summarize.py` turns a simulation CSV into `summary.md` and charts.

```powershell
python tools/benchmark/summarize.py Benchmark/results/<run>.csv --out docs/benchmark/<run>
```

Add `--scaling Benchmark/results/scaling.csv` and `--static Benchmark/results/static-metrics.csv`
to include the scaling series and the static metrics table.

`summarize_ablation.py` turns an Ablation Study CSV (`ChaseGame/Benchmark/Run Ablation Full`) into
`ablation_summary.md` (Table 4.3 + Mann-Whitney U & Fisher's exact tests), `ablation_stability.png`,
and `ablation_capture_time.png`:

```bash
python3 tools/benchmark/summarize_ablation.py Benchmark/results/<ablation>.csv --out docs/benchmark/ablation
```

Charts need `matplotlib` (`python -m pip install matplotlib`); without it the tables are still
written and the skipped charts are listed. The CSVs come from the Editor menu `ChaseGame/Benchmark`.
