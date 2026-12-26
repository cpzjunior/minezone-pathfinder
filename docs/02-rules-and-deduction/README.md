| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. Rules and deduction

This chapter follows a mission from the first step to the proof that its map is fair.

## The turn

`Mission.Execute` receives a command and returns whether it was allowed. A refused command
costs nothing and publishes `CommandRefused` with the reason.

| Command | What happens |
|---|---|
| Move | One step up, down, left or right. The new square opens |
| Scan | One charge. A mine is marked, clear ground opens, unstable ground explodes |
| Flag | A mark for the player. Walking onto it is refused |

**Two distances.** Walking uses 4 directions. Numbers, blasts and the scanner use 8, the *king
distance*: `max(|dx|, |dy|)`. So a scanner with range 3 covers a 7 x 7 area.

**Opening a zero.** If no mine is around, the neighbors are safe and open by themselves, and so
on. It is a flood fill with a queue (`Mission.Open`).

<table>
<tr>
<td align="center"><img src="../media/images/scanner-aim.png" alt="Scanner in hand: the tinted area is its range"><br><sub>Scanner in hand: the tinted area is its range</sub></td>
<td align="center"><a href="../media/videos/video-20261224-153225.mp4"><img src="../media/images/video-old-town.png" alt="Mission 3: reading numbers and scanning"></a><br><sub>▶ Mission 3: reading numbers and scanning</sub></td>
</tr>
</table>

## Unstable ground and chain reactions

An unstable square never hides a mine. The first crossing cracks it; the second one, or a
scan, sets it off. `Mission.Explode` is a breadth-first search:

1. The first square becomes a crater (wave 0).
2. Every mine or unstable square around it becomes a crater too (wave 1), and so on.
3. The squares around the blasts have no mines left, so they open.
4. If any blast was next to the operator, the armor absorbs **one** hit, or the mission ends.

Example, with the operator at `S` scanning the first `~`:

```text
before:  S . . . ~ * ~ . .
waves:           0 1 2
after:   S . . . o o o . .     o = crater
```

One charge removed a mine and opened everything around, but left a wall of craters. That is the
trade: information and safety now, fewer routes later.

The same thing in the game. The scan at the top right set off three unstable squares and a mine:

<table>
<tr>
<td align="center"><img src="../media/images/chain-before.png" alt="Before the scan"><br><sub>Before the scan</sub></td>
<td align="center"><img src="../media/images/chain-after.png" alt="After it: four craters and open ground"><br><sub>After it: four craters and open ground</sub></td>
</tr>
</table>

Because craters only take squares away, a closed route never opens again. So after each change
`RouteExists` searches from the operator to every target, and the mission ends at once with
"No way through" instead of letting the player wander.

## Deduction: two rules are enough

`Core/Controllers/Deduction.cs` proves things from the visible numbers. Each open number gives
a constraint: *among these unknown squares there are exactly N mines*.

**Rule 1, one number.** N is 0: all of them are safe. N equals how many there are: all of them
are mines.

**Rule 2, two numbers.** If every unknown square of A is also around B, the squares that only B
sees hold exactly `N(B) - N(A)` mines.

```text
a b c      1 (left)  sees a, b      -> 1 mine in {a, b}
1 1 #      1 (right) sees a, b, c   -> 1 mine in {a, b, c}
           difference: 1 - 1 = 0 mines in {c}: c is safe
```

The rules run until nothing changes. There are stronger methods (trying every combination), but
a map that needs them would feel unfair: the player could not see the reason. The limit of the
solver is a design decision.

`Proofs_are_never_wrong_on_random_fields` compares every proof with the real mines.

## The computer operator

`OperatorBot` plays through the same view as you:

1. Run the deduction.
2. If a proved route reaches a target, walk it.
3. Otherwise look for information. Each option costs *steps to get there + hopeful steps from
   there to the target*, and a scan costs extra. The cheapest one wins.

Step 3 is the idea of A* applied to exploration. The distances come from Dijkstra's algorithm
(`RouteMap`): one search answers "how far is it?" for the whole board.

## Building a fair map

`MapGenerator.Generate` is **generate and test**:

1. Shuffle the squares and hand them out: checkpoints, crates, ruins, unstable ground, mines.
   Nothing is placed next to the start, so the first number is a zero.
2. Cheap test: is there any route at all, ignoring what the player knows?
3. Expensive test: `BotProfile.Solver`, which never guesses and never slips, plays the real
   rules. If it gets stuck, start again.
4. After 60 failures, keep 85% of the mines and ruins. The loop always ends, because an empty
   field has an obvious route.

The solver's numbers become the goals: the route star allows 125% of its steps, the thrift star
one scan more than it used, and the step limit is a multiple of its steps. So every goal is
possible, whatever the map.

The guarantee holds **from the start** of the mission. After a mistake, a wasted charge or a
burned bridge, you may be left with a guess.

The generation advances a little in each frame while the briefing is on screen (`BriefingScene`).

Previous: [1. Architecture](../01-architecture/README.md) · Next: [3. How-to recipes](../03-how-to/README.md)
