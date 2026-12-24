| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Audio: sounds and music without audio files

Every sound is **synthesized in code** when the game starts and handed to MonoGame as a
`SoundEffect`.

## How a sound is made

`ToneGenerator` writes a list of numbers (*samples*), 44,100 per second:

1. **Oscillator:** a *square* wave is buzzy, a *triangle* wave is soft, and *noise* is random
   values, for footsteps and explosions.
2. **Pitch slide:** from a start to an end frequency. Rising sounds like good news, falling
   like a loss.
3. **Envelope:** a 4 ms rise avoids clicks; then a linear fade-out.
4. **16-bit PCM:** each sample becomes a number between -32768 and 32767.

**How noise gets a pitch:** each random value is kept for one cycle of the frequency. At
1500 Hz it changes 1500 times per second and hisses; at 120 Hz it rumbles. The explosion slides
from one to the other in 0.75 s: `44100 x 0.75 = 33075` samples. The random numbers have a fixed
seed, so the sound is the same on every run.

## The sounds of a mission

| Cue | Recipe | Feel |
|---|---|---|
| `Step` | Noise, 50 ms | Boots on dirt; quiet, because it repeats |
| `OpenArea` | Triangle, 392 → 523 Hz | Ground opens |
| `Scan` / `MineFound` | Triangle rising / flat square | Clear / danger |
| `Crack` | Noise, 2600 → 500 Hz | Ground giving way |
| `Explosion` | Noise, 1500 → 120 Hz, 0.75 s | One per chain; lower for more than 3 blasts |
| `Checkpoint`, `Supply` | Triangle, one octave up | Good news |
| `Refused` | Triangle, 220 → 175 Hz | A quiet "no" |
| `Won`, `Lost` | Long rise, long fall | The end |

## The music

`Audio/Music/MenuTheme.cs` is the score: 16 bars at 84 BPM in A minor, slow and watchful. Two
close kicks and a pause make a heartbeat. `SongRenderer` turns the notes into samples.

| Rule | Why | Checked by |
|---|---|---|
| Melody only on A C D E G (A minor pentatonic) | No clashing notes | `MusicTests` |
| Nothing above G5 (784 Hz) | High pitches tire the ear | `MusicTests` |
| A complete 64-beat loop, notes ending inside it | The loop never stumbles | `MusicTests` |
| Soft timbres, low-pass filter, a section without drums | The ear gets breaks | — |

`MusicService` plays it on menus and in the pause, and fades it out during missions: thinking
needs silence.

Previous: [4. Campaign and balance](../04-campaign-and-balance/README.md) · Back to the [README](../../README.md)
