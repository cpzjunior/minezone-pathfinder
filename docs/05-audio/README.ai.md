All audio is synthesized at startup as 16-bit mono PCM and wrapped in `SoundEffect`. `ToneGenerator.Generate(start, end, seconds, waveform, amplitude)` combines an oscillator (square, triangle or noise), a linear pitch slide, a 4 ms attack and a linear decay. Noise holds each random level for one cycle of the current frequency, which gives it a pitch; its seed is fixed, so output is repeatable.

Cues (`SoundCue`): Step, OpenArea, Scan, MineFound, Flag, Crack, Explosion (one per chain, lower pitch above 3 blasts), Hit, Checkpoint, Supply, Refused, Won, Lost, Star and three menu cues. `MissionScene` plays them from event handlers.

`MenuTheme` is an original 16-bar loop at 84 BPM in A minor with a heartbeat kick. `MusicTests` enforce the A minor pentatonic melody (A C D E G), nothing above G5, a 64-beat loop with every note inside it and a safe peak. `MusicService` plays it on menus and in the pause, and fades it out during missions.
