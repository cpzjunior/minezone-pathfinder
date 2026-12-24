using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using MinezonePathfinder.Settings;

namespace MinezonePathfinder.Audio;

/// <summary>Every sound effect of the game.</summary>
public enum SoundCue
{
    /// <summary>A step on known ground.</summary>
    Step,

    /// <summary>Squares open.</summary>
    OpenArea,

    /// <summary>The scanner finds clear ground.</summary>
    Scan,

    /// <summary>The scanner finds a mine.</summary>
    MineFound,

    /// <summary>A flag is put or removed.</summary>
    Flag,

    /// <summary>Unstable ground cracks.</summary>
    Crack,

    /// <summary>A detonation.</summary>
    Explosion,

    /// <summary>The armor absorbs an explosion.</summary>
    Hit,

    /// <summary>A checkpoint is reached.</summary>
    Checkpoint,

    /// <summary>A crate gives a charge.</summary>
    Supply,

    /// <summary>Something is not allowed.</summary>
    Refused,

    /// <summary>The route is open.</summary>
    Won,

    /// <summary>The mission failed.</summary>
    Lost,

    /// <summary>A star appears on the result screen.</summary>
    Star,

    /// <summary>Menu selection moved or value changed.</summary>
    MenuMove,

    /// <summary>Menu item activated.</summary>
    MenuConfirm,

    /// <summary>Going back, or a disabled item.</summary>
    MenuBack,
}

/// <summary>
/// Plays the synthesized sound effects. Master volume goes to MonoGame's global
/// <c>SoundEffect.MasterVolume</c> (shared with the music); the effects volume is applied per sound.
/// </summary>
public sealed class AudioService : IDisposable
{
    private readonly Dictionary<SoundCue, SoundEffect> _effects = new();
    private float _sfxVolume = 1f;

    /// <summary>Synthesizes every effect. On machines without audio, the service stays silent.</summary>
    public AudioService()
    {
        try
        {
            Add(SoundCue.Step, ToneGenerator.Generate(1400f, 700f, 0.05f, Waveform.Noise, 0.16f));
            Add(SoundCue.OpenArea, ToneGenerator.Generate(392f, 523f, 0.09f, Waveform.Triangle, 0.35f));
            Add(SoundCue.Scan, ToneGenerator.Generate(784f, 1175f, 0.22f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MineFound, ToneGenerator.Generate(740f, 740f, 0.3f, Waveform.Square, 0.14f));
            Add(SoundCue.Flag, ToneGenerator.Generate(587f, 659f, 0.06f, Waveform.Triangle, 0.35f));
            Add(SoundCue.Crack, ToneGenerator.Generate(2600f, 500f, 0.2f, Waveform.Noise, 0.3f));
            Add(SoundCue.Explosion, ToneGenerator.Generate(1500f, 120f, 0.75f, Waveform.Noise, 0.6f));
            Add(SoundCue.Hit, ToneGenerator.Generate(196f, 98f, 0.35f, Waveform.Square, 0.2f));
            Add(SoundCue.Checkpoint, ToneGenerator.Generate(440f, 880f, 0.35f, Waveform.Triangle, 0.4f));
            Add(SoundCue.Supply, ToneGenerator.Generate(523f, 1047f, 0.18f, Waveform.Triangle, 0.4f));
            Add(SoundCue.Refused, ToneGenerator.Generate(220f, 175f, 0.1f, Waveform.Triangle, 0.4f));
            Add(SoundCue.Won, ToneGenerator.Generate(440f, 1319f, 0.8f, Waveform.Triangle, 0.4f));
            Add(SoundCue.Lost, ToneGenerator.Generate(294f, 98f, 0.8f, Waveform.Triangle, 0.45f));
            Add(SoundCue.Star, ToneGenerator.Generate(988f, 1480f, 0.14f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuMove, ToneGenerator.Generate(520f, 520f, 0.03f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuConfirm, ToneGenerator.Generate(660f, 990f, 0.09f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuBack, ToneGenerator.Generate(440f, 300f, 0.08f, Waveform.Triangle, 0.35f));
        }
        catch (Exception)
        {
            // No audio device (e.g. OpenAL missing): run silently instead of crashing.
            Dispose();
        }
    }

    /// <summary>Applies the volumes chosen in the options.</summary>
    /// <param name="settings">Current settings.</param>
    public void ApplySettings(GameSettings settings)
    {
        if (_effects.Count == 0)
        {
            return;
        }

        SoundEffect.MasterVolume = settings.MasterVolume / (float)GameSettings.MaxVolume;
        _sfxVolume = settings.SfxVolume / (float)GameSettings.MaxVolume;
    }

    /// <summary>Plays an effect.</summary>
    /// <param name="cue">Which effect.</param>
    /// <param name="pitch">-1 (one octave down) to 1 (one octave up).</param>
    /// <param name="pan">-1 (left speaker) to 1 (right speaker).</param>
    public void Play(SoundCue cue, float pitch = 0f, float pan = 0f)
    {
        if (_sfxVolume <= 0f || !_effects.TryGetValue(cue, out var effect))
        {
            return;
        }

        effect.Play(_sfxVolume, Math.Clamp(pitch, -1f, 1f), Math.Clamp(pan, -1f, 1f));
    }

    /// <summary>Releases the sound buffers.</summary>
    public void Dispose()
    {
        foreach (var effect in _effects.Values)
        {
            effect.Dispose();
        }

        _effects.Clear();
    }

    /// <summary>Wraps PCM bytes into a MonoGame sound.</summary>
    private void Add(SoundCue cue, byte[] pcm) =>
        _effects[cue] = new SoundEffect(pcm, ToneGenerator.SampleRate, AudioChannels.Mono);
}
