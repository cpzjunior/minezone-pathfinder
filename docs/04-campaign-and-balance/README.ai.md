Missions are data in `MissionCatalog.All`; each adds one idea: BootCamp (numbers, armor 1), FirstSweep (more mines), OldTown (ruins), BareHands (no armor from here on), LooseGround (unstable ground), ChainReaction (32 unstable squares), Checkpoints (2), SupplyDrop (2 charges, 5 crates), WeakSignal (scan range 1), NightWatch (numbers readable within 3 squares), LastRations (step limit, 1.5 x solver steps), SafeRoute (22x12, 58 mines, all combined, scan range 2, vision 5, limit 1.8 x solver steps). Maps are fixed by seed; the save stores only records.

Each mission has a `Scenery` drawn by `Rendering/SceneryArt.cs`: margins, a road at the start and the destination, and the objects on blocked squares (always over the same dark plate). It is decoration only and independent of the generator; `The_campaign_maps_never_change_by_accident` pins the maps. Quick missions take it from seed modulo the number of sceneries.

Stars: arrival, steps <= ceil(1.25 x solver steps), scans <= solver scans + 1. A win unlocks the next mission; stars never block.

Win rates in 400 attempts (weak / medium / strong): BootCamp 100/100/100, FirstSweep 100/100/100, OldTown 99/99/100, BareHands 85/89/95, LooseGround 46/82/93, ChainReaction 77/90/93, Checkpoints 77/80/87, SupplyDrop 47/81/89, WeakSignal 9/64/86, NightWatch 37/63/86, LastRations 0/62/81, SafeRoute 1/53/77.

Profiles: weak uses single-number deduction with 8% slips per plan, medium compares numbers with 3.5%, strong with 1.5%; the solver has none and wins every mission with three stars. Bots remember dark numbers and never detonate unstable ground on purpose, so NightWatch is harder for people than measured. Seeds were picked from 40 candidates per mission. Debug keys F9 (win) and F10 (lose) go through the normal events.
