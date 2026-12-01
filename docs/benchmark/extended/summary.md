# BT vs FSM benchmark summary

Matches: 40 · time scale: 3x

## Per matchup

| matchup | n | chaser win % | mean caught | median first capture (s) | median last capture (s) | median duration (s) | chaser decide ms (mean/max) | runner decide ms (mean/max) | chaser switches/min | runner switches/min |
| --- | --: | --: | --: | --: | --: | --: | --: | --: | --: | --: |
| bt_bt | 10 | 90.0 | 3.90 | 8.97 | 24.85 | 33.79 | 0.0099 / 1.0160 | 0.0307 / 6.5230 | 120.1 | 81.7 |
| fsm_fsm | 10 | 100.0 | 4.00 | 6.22 | 25.73 | 25.73 | 0.0107 / 1.2190 | 0.0334 / 2.6710 | 129.0 | 90.7 |
| bt_fsm | 10 | 100.0 | 4.00 | 7.82 | 38.58 | 38.58 | 0.0096 / 2.0090 | 0.0363 / 23.2010 | 119.2 | 63.5 |
| fsm_bt | 10 | 100.0 | 4.00 | 10.23 | 38.88 | 38.89 | 0.0109 / 0.7120 | 0.0320 / 3.3470 | 126.1 | 75.2 |

## By architecture, per side

Win % carries a 95% Wilson interval (Wald gives a zero-width interval at 100%). Two
outcome columns: *last capture* averages every match that had a capture, *caught all*
only the matches that ended with every runner caught — the second is what "time to
catch them all" means.

| side | brain | n | chaser win % (95% CI) | last capture (s) | caught all: n | caught all (s) |
| --- | --- | --: | --: | --: | --: | --: |
| chaser | BT | 20 | 95.0 (76.4–99.1) | 40.66 ± 8.65 | 19 | 41.65 ± 8.88 |
| chaser | FSM | 20 | 100.0 (83.9–100.0) | 33.14 ± 4.77 | 20 | 33.14 ± 4.77 |
| runner | BT | 20 | 95.0 (76.4–99.1) | 38.81 ± 8.03 | 19 | 39.70 ± 8.26 |
| runner | FSM | 20 | 100.0 (83.9–100.0) | 34.99 ± 6.11 | 20 | 34.99 ± 6.11 |

Win-count difference, Fisher's exact test (two-sided):

- chaser: BT 19/20 vs FSM 20/20 — p = 1.000 (not significant at 0.05)
- runner: BT 19/20 vs FSM 20/20 — p = 1.000 (not significant at 0.05)

A win rate this close to the ceiling leaves the design almost no power to detect a
difference, so a non-significant result here is weak evidence either way. The
catch-all time is the column with real spread, and therefore the one to read.

## Static metrics

| brain | team | kind | bt_nodes | fsm_states | fsm_transitions | loc |
| --- | --- | --- | --- | --- | --- | --- |
| ChaserAIBrain | chaser | bt | 9 | 0 | 0 | 69 |
| ChaserFsmBrain | chaser | fsm | 0 | 4 | 11 | 81 |
| RunnerAIBrain | runner | bt | 9 | 0 | 0 | 46 |
| RunnerFsmBrain | runner | fsm | 0 | 3 | 6 | 74 |
| AIActions | shared | - | 0 | 0 | 0 | 87 |
| ChaserActions | shared | - | 0 | 0 | 0 | 93 |
| RunnerActions | shared | - | 0 | 0 | 0 | 181 |
| AIBrain | shared | - | 0 | 0 | 0 | 77 |
| Blackboard | shared | - | 0 | 0 | 0 | 28 |

## Charts

- `win_rate.png`
- `capture_time_boxplot.png`
- `decide_ms.png`
- `behaviour_changes.png`
- `scaling.png`
- `selection_cost.png`
