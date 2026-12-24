| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Campaign and balance

## One new idea per mission

The campaign is a list in `Core/Campaign/MissionCatalog.cs`. Each mission changes one thing, so
the player always knows what to learn.

| # | Mission | Board | Mines | What is new |
|---|---|---|---|---|
| 1 | Boot Camp | 9 x 7 | 6 | Numbers; armor absorbs one mistake |
| 2 | First Sweep | 11 x 8 | 15 | More mines: the scanner matters |
| 3 | Old Town | 13 x 9 | 17 | Ruins block the way |
| 4 | Bare Hands | 13 x 9 | 21 | No armor from here on |
| 5 | Loose Ground | 14 x 9 | 23 | Unstable ground |
| 6 | Chain Reaction | 15 x 10 | 28 | 32 unstable squares: blasts spread |
| 7 | Checkpoints | 16 x 10 | 32 | Two points to visit first |
| 8 | Supply Drop | 17 x 10 | 35 | 2 charges, 5 crates |
| 9 | Weak Signal | 17 x 10 | 36 | Scanner range 1 |
| 10 | Night Watch | 17 x 10 | 36 | Numbers readable up to 3 squares away |
| 11 | Last Rations | 19 x 11 | 46 | Step limit |
| 12 | The Safe Route | 22 x 12 | 58 | Everything together |

The maps are random but fixed by a seed: everyone plays the same ones, and trying again means
the same field. That makes learning from a mistake worth it. The save file holds no map.

## Scenery

Each mission happens somewhere: a village, a depot, a night road. `SceneryArt` draws the margins
around the board, a road that arrives at the start and leaves from the destination, and the
blocked squares (a ruined house in the village, a rock on dry land). Blocked squares always keep
the same dark plate, so they read the same everywhere.

Scenery never touches the rules, and it does not use the generator's random numbers. A test pins
the step goals of all 12 maps (`The_campaign_maps_never_change_by_accident`). In quick missions,
the map number also picks the scenery.

## Stars and unlocking

- **Arrived:** reach the destination. This also opens the next mission.
- **Short route:** at most 125% of the solver's steps, rounded up.
- **Few scans:** at most one more than the solver.

Example: the solver crosses Boot Camp in 21 steps and no scans, so the goals are
`ceil(21 x 1.25) = 27` steps and 1 scan.

Only a win unlocks; stars never block the way. They are for whoever wants to come back.

## Balance by simulation

Three bots play each mission. They differ in what a person would differ in: the weak one reads
one number at a time, and all of them slip now and then, trusting a square they did not prove.
Win rate in 400 attempts:

| Mission | Weak | Medium | Strong |
|---|---|---|---|
| Boot Camp | 100% | 100% | 100% |
| First Sweep | 100% | 100% | 100% |
| Old Town | 99% | 99% | 100% |
| Bare Hands | 85% | 89% | 95% |
| Loose Ground | 46% | 82% | 93% |
| Chain Reaction | 77% | 90% | 93% |
| Checkpoints | 77% | 80% | 87% |
| Supply Drop | 47% | 81% | 89% |
| Weak Signal | 9% | 64% | 86% |
| Night Watch | 37% | 63% | 86% |
| Last Rations | 0% | 62% | 81% |
| The Safe Route | 1% | 53% | 77% |

How to read it:

- The solver, which never slips, wins every mission with three stars
  (`The_solver_wins_every_mission_with_every_star`). Difficulty comes from mistakes, not luck.
- The weak bot fails the late missions because it cannot compare two numbers. Bare Hands is
  where the briefing teaches that, one mission before it becomes necessary.
- Night Watch is harder for people than the table says: the bots remember every number.
- The bots do not set off unstable ground on purpose. A person who does has an extra tool.

The seeds were chosen by simulating 40 candidates per mission and keeping one close to a target
curve. Bots are a yardstick, not players: only playtests tell whether it is fun.

## Debug mode

In Debug builds, F9 wins and F10 loses at once, through the normal events, so results and
unlocks behave as usual. Release builds do not have these keys.

Previous: [3. How-to recipes](../03-how-to/README.md) · Next: [5. Audio](../05-audio/README.md)
