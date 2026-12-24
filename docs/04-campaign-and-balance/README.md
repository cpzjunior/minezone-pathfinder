| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Campaign and balance

## One new idea per mission

The campaign is a list in `Core/Campaign/MissionCatalog.cs`. Each mission changes one thing, so
the player always knows what to learn.

| # | Mission | Board | Mines | What is new |
|---|---|---|---|---|
| 1 | Boot Camp | 9 x 7 | 6 | Reading the numbers |
| 2 | First Sweep | 11 x 8 | 15 | More mines: the scanner matters |
| 3 | Old Town | 13 x 9 | 17 | Ruins block the way |
| 4 | Side by Side | 13 x 9 | 21 | Comparing two numbers |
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

<table>
<tr>
<td align="center"><img src="../media/images/campaign.png" alt="Campaign"><br><sub>Campaign</sub></td>
<td align="center"><img src="../media/images/briefing.png" alt="Briefing of mission 3"><br><sub>Briefing of mission 3</sub></td>
</tr>
<tr>
<td align="center"><a href="../media/videos/video-20261224-153114.mp4"><img src="../media/images/video-boot-camp.png" alt="Mission 1: Boot Camp"></a><br><sub>▶ Mission 1: Boot Camp</sub></td>
<td align="center"><a href="../media/videos/video-20261224-153150.mp4"><img src="../media/images/video-first-sweep.png" alt="Mission 2: First Sweep"></a><br><sub>▶ Mission 2: First Sweep</sub></td>
</tr>
</table>

**No second chances.** No campaign mission gives armor: a blast that reaches the operator ends
the attempt. Armor is still a rule (`MissionRules.Armor`), but only quick missions offer it. In
the code, mission 4 is `BareHands`, its older name, because the save files use it.

## Scenery

Each mission happens somewhere: a village, a depot, a night road. `SceneryArt` draws the margins
around the board, a road that arrives at the start and leaves from the destination, and the
blocked squares (a ruined house in the village, a rock on dry land). Blocked squares always keep
the same dark plate, so they read the same everywhere.

Scenery never touches the rules, and it does not use the generator's random numbers. A test pins
the step goals of all 12 maps (`The_campaign_maps_never_change_by_accident`). In quick missions,
the map number also picks the scenery.

<table>
<tr>
<td align="center"><img src="../media/images/village.png" alt="First Sweep: a village"><br><sub>First Sweep: a village</sub></td>
<td align="center"><img src="../media/images/night-watch.png" alt="Night Watch: lit windows"><br><sub>Night Watch: lit windows</sub></td>
<td align="center"><img src="../media/images/safe-route.png" alt="The Safe Route: the border valley"><br><sub>The Safe Route: the border valley</sub></td>
</tr>
</table>

## Stars and unlocking

- **Arrived:** reach the destination. This also opens the next mission.
- **Short route:** at most 125% of the solver's steps, rounded up.
- **Few scans:** at most one more than the solver.

Example: the solver crosses Boot Camp in 21 steps and no scans, so the goals are
`ceil(21 x 1.25) = 27` steps and 1 scan.

Only a win unlocks; stars never block the way. They are for whoever wants to come back.

<table>
<tr>
<td align="center"><img src="../media/images/result.png" alt="Result: the three stars"><br><sub>Result: the three stars</sub></td>
<td align="center"><img src="../media/images/quick-mission.png" alt="Quick mission"><br><sub>Quick mission</sub></td>
</tr>
</table>

## Balance by simulation

Three bots play each mission. They differ in what a person would differ in: the weak one reads
one number at a time, and all of them slip now and then, trusting a square they did not prove.
Win rate in 400 attempts:

| Mission | Weak | Medium | Strong |
|---|---|---|---|
| Boot Camp | 90% | 98% | 99% |
| First Sweep | 94% | 92% | 96% |
| Old Town | 79% | 90% | 96% |
| Side by Side | 85% | 89% | 95% |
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
- The weak bot fails the late missions because it cannot compare two numbers. Side by Side is
  where the briefing teaches that, one mission before it becomes necessary.
- Night Watch is harder for people than the table says: the bots remember every number.
- The bots do not set off unstable ground on purpose. A person who does has an extra tool.

The seeds were chosen by simulating 40 candidates per mission and keeping one close to a target
curve. Bots are a yardstick, not players: only playtests tell whether it is fun.

## Debug mode

In Debug builds, F9 wins and F10 loses at once, through the normal events, so results and
unlocks behave as usual. Release builds do not have these keys.

Previous: [3. How-to recipes](../03-how-to/README.md) · Next: [5. Audio](../05-audio/README.md)
