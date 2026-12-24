using System.Collections.Generic;

namespace MinezonePathfinder.Audio.Music;

/// <summary>
/// The menu music: an original 16-bar loop composed for this game, slow and watchful, like
/// waiting for a radio message at dusk.
/// </summary>
/// <remarks>
/// Choices that keep it pleasant for hours:
/// <list type="bullet">
/// <item>Slow tempo (84 BPM) in A minor: Am - F - C - G, with Dm and Em in the third section.</item>
/// <item>Melody only on the A minor pentatonic scale (A C D E G): no clashing notes.</item>
/// <item>Nothing above G5 (784 Hz): no piercing highs.</item>
/// <item>Long bass notes with a soft heartbeat; the contrast section drops the drum.</item>
/// </list>
/// </remarks>
public static class MenuTheme
{
    /// <summary>Highest MIDI note any instrument may use (G5).</summary>
    public const int HighestNote = 79;

    /// <summary>Pitch classes of the A minor pentatonic scale (C=0, D=2, E=4, G=7, A=9).</summary>
    public static readonly int[] MelodyScale = { 0, 2, 4, 7, 9 };

    private const int BeatsPerBar = 4;

    // Chords as (bass root, arpeggio notes); MIDI numbers.
    private static readonly (int Bass, int[] Arp) Am = (45, new[] { 57, 60, 64, 69 });
    private static readonly (int Bass, int[] Arp) F = (41, new[] { 53, 57, 60, 65 });
    private static readonly (int Bass, int[] Arp) C = (36, new[] { 55, 60, 64, 67 });
    private static readonly (int Bass, int[] Arp) G = (43, new[] { 55, 59, 62, 67 });
    private static readonly (int Bass, int[] Arp) Dm = (38, new[] { 53, 57, 62, 65 });
    private static readonly (int Bass, int[] Arp) Em = (40, new[] { 52, 55, 59, 64 });

    /// <summary>Builds the song.</summary>
    public static Song Create()
    {
        var chords = new[]
        {
            Am, F, C, G, // A
            Am, F, C, Em, // A'
            Dm, Am, Dm, Em, // B: contrast, no kick drum
            Am, F, G, Am, // A''
        };

        // Melody per bar: (MIDI note or 0 for a rest, length in beats). Each bar sums to 4 beats.
        var melody = new (int Midi, float Beats)[][]
        {
            new[] { (69, 2f), (72, 1f), (74, 1f) },
            new[] { (72, 3f), (0, 1f) },
            new[] { (67, 1.5f), (69, 0.5f), (72, 2f) },
            new[] { (74, 2f), (0, 2f) },

            new[] { (76, 2f), (74, 1f), (72, 1f) },
            new[] { (69, 3f), (0, 1f) },
            new[] { (67, 1f), (72, 1f), (76, 2f) },
            new[] { (74, 1f), (67, 2f), (0, 1f) },

            new[] { (0, 1f), (74, 1f), (72, 1f), (69, 1f) },
            new[] { (72, 2f), (69, 2f) },
            new[] { (0, 1f), (69, 1f), (72, 1f), (74, 1f) },
            new[] { (76, 3f), (0, 1f) },

            new[] { (79, 1f), (76, 1f), (74, 1f), (72, 1f) },
            new[] { (69, 1.5f), (72, 0.5f), (69, 2f) },
            new[] { (67, 1f), (69, 1f), (74, 1f), (72, 1f) },
            new[] { (69, 3f), (0, 1f) },
        };

        var notes = new List<Note>();
        for (var bar = 0; bar < chords.Length; bar++)
        {
            var start = bar * BeatsPerBar;
            var chord = chords[bar];
            var isContrastSection = bar is >= 8 and < 12;

            notes.Add(new Note(Instrument.Bass, chord.Bass, start, 1.8f));
            notes.Add(new Note(Instrument.Bass, chord.Bass + 7, start + 2.5f, 1.2f));
            AddArpeggio(notes, chord.Arp, start);
            if (!isContrastSection)
            {
                // Two close beats and a pause: a heartbeat.
                notes.Add(new Note(Instrument.Kick, 0, start, 0.5f));
                notes.Add(new Note(Instrument.Kick, 0, start + 0.5f, 0.5f));
            }

            var beat = (float)start;
            foreach (var (midi, length) in melody[bar])
            {
                if (midi > 0)
                {
                    notes.Add(new Note(Instrument.Lead, midi, beat, length));
                }

                beat += length;
            }
        }

        return new Song(84f, chords.Length * BeatsPerBar, notes);
    }

    /// <summary>Four slow notes climbing the chord, off the beat, like a radar sweep.</summary>
    private static void AddArpeggio(List<Note> notes, int[] chord, int barStart)
    {
        for (var i = 0; i < chord.Length; i++)
        {
            notes.Add(new Note(Instrument.Arpeggio, chord[i], barStart + i + 0.5f, 0.45f));
        }
    }
}
