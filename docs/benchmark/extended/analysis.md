# Post-extension run — statistical reading

120 matches at 3x, 30 per matchup, after each brain gained one behaviour (chaser: search where
the target was lost; runner: hide behind obstacles). Source: `20261125-1217-full-extended.csv`.
Means carry a 95% interval from the standard error (`1.96 × SE`); proportions carry a 95% Wilson
score interval.

## Does either side's architecture change how the game plays? (n = 60 per side)

| side | brain | chaser win % (95% CI) | mean runners caught | last capture (s) | caught all: n | time to catch all (s) |
| --- | --- | --: | --: | --: | --: | --: |
| chaser | BT | 96.7 (88.6–99.1) | 3.97 | 21.10 ± 3.82 | 58 | 21.64 ± 3.88 |
| chaser | FSM | 98.3 (91.1–99.7) | 3.98 | 23.58 ± 4.59 | 59 | 23.51 ± 4.66 |
| runner | BT | 100.0 (94.0–100.0) | 4.00 | 21.74 ± 4.11 | 60 | 21.74 ± 4.11 |
| runner | FSM | 95.0 (86.3–98.3) | 3.95 | 22.94 ± 4.35 | 57 | 23.47 ± 4.49 |

As in the baseline reading, **last capture** averages every match with at least one capture,
whereas **time to catch all** averages only matches where all 4 runners were caught (`caught all: n`).
Win rates use 95% Wilson score intervals because Wald intervals collapse to zero width at 100%
(`60/60` is `94.0–100.0%` under Wilson, not `100.0 ± 0.0`).

Fisher's exact test on the win counts (two-sided): chaser BT 58/60 vs FSM 59/60, p = 1.000; runner
BT 60/60 vs FSM 57/60, p = 0.244. Neither is statistically significant.

The data does not separate the two architectures on play outcome after the extension. As in the
baseline run, win rates near the 95–100% ceiling have little statistical power to detect a real
difference on their own, so the usable outcome metric is **time to catch all** (where standard
deviations are 15–18 s around a ~22 s mean), and its intervals likewise show no separation between
BT and FSM on either team.

## Did the new behaviours actually run? (whole run, 120 matches)

| metric | baseline | extended |
| --- | --: | --: |
| chaser win % (wins / 120) | 92.5 (111/120) | 97.5 (117/120) |
| last capture (s) | 21.43 ± 2.29 | 22.34 ± 2.98 |
| time to catch all (s) | 21.53 ± 2.27 | 22.58 ± 3.03 |
| chaser switches/min | 176.2 | 192.1 |
| runner switches/min | 44.8 | 67.6 |
| chaser mean decide (ms) | 0.0099 | 0.0102 |
| runner mean decide (ms) | 0.0209 | 0.0238 |

The direct evidence that both new behaviours execute in real matches is in the decision and
switching metrics rather than win rate (111/120 vs 117/120 gives Fisher p ≈ 0.14, which is not
statistically significant and is confounded because both teams were extended simultaneously):

- Runner behaviour switching rises **51%** (`44.8 → 67.6 / min`) as runners alternate between
  hiding behind obstacles (`Hide`) and open fleeing (`Flee`), and chaser switching rises **9%**
  (`176.2 → 192.1 / min`) as chasers enter `Search` upon losing line of sight.
- Per-tick decision time rises **3%** for chasers and **14%** for runners (`0.0209 → 0.0238 ms`),
  reflecting the raycast and NavMesh candidate sweep of `TryFindCoverPoint`. Both remain well under
  0.03 ms per tick.

## Per matchup (n = 30 each)

| matchup | chaser win % (95% CI) | caught all: n | time to catch all (s) |
| --- | --: | --: | --: |
| bt_bt | 100.0 (88.6–100.0) | 30 | 21.82 ± 6.31 (sd 17.64) |
| fsm_fsm | 96.7 (83.3–99.4) | 29 | 25.42 ± 7.73 (sd 21.22) |
| bt_fsm | 93.3 (78.7–98.2) | 28 | 21.45 ± 4.48 (sd 12.09) |
| fsm_bt | 100.0 (88.6–100.0) | 30 | 21.66 ± 5.38 (sd 15.04) |

## Cost of adding one behaviour

Measured from the per-commit diffs in `../extension-diffs.txt`; shared action and sensor helpers
landed in separate commits first, so each figure measures that brain's decision layer alone. Both
raw `git diff --stat` insertions and non-blank, non-comment code lines (`loc`, matching the
definition used in `static-metrics.csv`) are reported:

| brain | structure before → after | raw lines inserted | code lines (`loc`) | of which `Blackboard` |
| --- | --- | --: | --: | --: |
| chaser BT | 8 → 9 nodes (+1) | 76 | 55 | 5 |
| chaser FSM | 6 → 11 transitions (+5) | 76 | 54 | 0 |
| runner BT | 5 → 9 nodes (+4) | 39 | 24 | 1 |
| runner FSM | 2 → 6 transitions (+4) | 68 | 46 | 0 |

Three observations worth highlighting in the report:

1. **Structural growth vs. line count:** Adding one chaser behaviour (`Search`) costs the
   Behaviour Tree a single new branch node (`8 → 9`), whereas the FSM grows by **5 transitions**
   (`6 → 11`) because existing states must wire transitions into and out of the new state.
2. **Why hand-written Chaser FSM has 11 transitions instead of $N(N - 1) = 12$:** With $N = 4$
   states (`Shoot`, `Chase`, `Search`, `Wander`), a complete directed graph has $4 \times 3 = 12$
   transitions. The hand-written table omits `Wander → Search` because searching requires a
   previously seen target (`ChaserHadTarget`), which is impossible while already wandering. Thus
   $N(N - 1)$ is a tight theoretical upper bound, and domain constraints can trim individual
   unreachable edges.
3. **Where state memory lives:** Because a Behaviour Tree re-evaluates from the root every tick,
   persistent state across ticks (`ChaserHadTarget`, `SearchStartedAt`, `SearchPoints`,
   `SearchIndex`, `CoverPoint`) must live on `Blackboard` (6 code lines across the two BT commits),
   whereas the FSM encapsulates that state in private fields on `SearchState` and `HideState`.

## Structure size and selection cost against behaviour count

From `scaling.csv` — a synthetic priority problem with $N = 2\dots10$ behaviours (`PriorityModel`),
built in four forms:
- **BT:** `Selector` of $N - 1$ condition–action `Sequence`s plus a default action ($3N - 1$ nodes).
- **FSM (pure):** $N(N - 1)$ self-contained transitions where each row tests its own trigger and
  rules out higher-priority triggers.
- **FSM (order-leaning):** The same $N(N - 1)$ transition table, but conditions rely on table
  evaluation order just as `Selector` and `ChaserFsmBrain` do, reducing each row's condition to
  1–2 flag checks.
- **FSM (any-state):** $N$ transitions with `From = null`.

`PriorityModelTests` verifies that all four models choose the exact same behaviour across every
flag combination from every starting state.

| N | BT nodes | FSM transitions (pure / ordered) | FSM transitions (any-state) | BT ns/tick | FSM pure ns/tick | FSM ordered ns/tick | FSM any ns/tick |
| --: | --: | --: | --: | --: | --: | --: | --: |
| 2 | 5 | 2 | 2 | 38.4 | 70.1 | 67.8 | 68.8 |
| 3 | 8 | 6 | 3 | 59.4 | 104.0 | 95.4 | 98.6 |
| 4 | 11 | 12 | 4 | 78.3 | 140.5 | 123.1 | 112.8 |
| 5 | 14 | 20 | 5 | 130.8 | 168.9 | 156.2 | 143.7 |
| 6 | 17 | 30 | 6 | 121.7 | 200.6 | 186.7 | 169.9 |
| 7 | 20 | 42 | 7 | 145.3 | 232.3 | 229.8 | 178.9 |
| 8 | 23 | 56 | 8 | 144.7 | 269.8 | 290.2 | 209.6 |
| 9 | 26 | 72 | 9 | 168.6 | 305.4 | 294.6 | 221.3 |
| 10 | 29 | 90 | 10 | 178.1 | 349.1 | 321.8 | 240.4 |

Key takeaways from the four-way comparison:

- **Structural growth:** BT nodes grow linearly as $3N - 1$. Pure and order-leaning FSM transition
  tables grow quadratically as $N(N - 1)$. Allowing `any-state` transitions reduces the FSM table
  back to linear ($N$ rows), effectively turning the flat table into a priority list.
- **Why `FSM ordered` and `FSM pure` cost nearly the same:** Comparing `FSM pure` (349.1 ns at
  $N = 10$) with `FSM ordered` (321.8 ns at $N = 10$) proves that selection time is **not** an
  artefact of writing self-contained conditions. `StateMachine.Tick` scans the flat list of
  $N(N - 1)$ transitions every tick to match `t.From == Current` before testing `t.Condition`, so
  per-tick work scales with the number of rows in the transition table ($N(N - 1) = 90$ rows vs
  $N = 10$ rows for any-state at 240.4 ns).
- **Negligible runtime budget:** Even at $N = 10$, 349 ns per decision across 8 NPCs ticking at
  8 Hz consumes ~22 µs of CPU time per second. The practical advantage of Behaviour Trees is
  **modularity and maintainability** when adding behaviours, not raw CPU speed.

## Static metrics

From `static-metrics.csv` (counting non-blank, non-comment lines of code):

| file | team | kind | BT nodes | FSM states | FSM transitions | lines (`loc`) |
| --- | --- | --- | --: | --: | --: | --: |
| ChaserAIBrain | chaser | bt | 9 | — | — | 69 |
| ChaserFsmBrain | chaser | fsm | — | 4 | 11 | 81 |
| RunnerAIBrain | runner | bt | 9 | — | — | 46 |
| RunnerFsmBrain | runner | fsm | — | 3 | 6 | 74 |
| AIActions | shared | — | — | — | — | 87 |
| ChaserActions | shared | — | — | — | — | 93 |
| RunnerActions | shared | — | — | — | — | 181 |
| AIBrain | shared | — | — | — | — | 77 |
| Blackboard | shared | — | — | — | — | 28 |

The shared host and action library totals **466 lines** against **46–81 lines** per brain class,
confirming that most of what an NPC does is shared domain logic while the decision architecture is
a thin orchestration layer. Note that while `Blackboard` (28 lines) is listed under `shared`, 5 of
its field declarations (`ChaserHadTarget`, `SearchStartedAt`, `SearchPoints`, `SearchIndex`,
`CoverPoint`) are used exclusively by the Behaviour Tree brains.
