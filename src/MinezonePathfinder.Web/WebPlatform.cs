using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MinezonePathfinder.Platform;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.Settings;

namespace MinezonePathfinder.Web;

/// <summary>The browser: no files, no "quit", and either a mouse or a finger.</summary>
[SupportedOSPlatform("browser")]
internal sealed class WebPlatform : IGamePlatform
{
    private readonly bool _hasTouch = Page.HasTouch();

    /// <inheritdoc />
    public bool CanQuit => false;

    /// <inheritdoc />
    public bool AsksBeforeQuitting => false;

    /// <summary>Never called: the player closes the tab.</summary>
    /// <param name="game">The running game.</param>
    public void Quit(Game game)
    {
    }

    /// <summary>False: the page sets the size of the game, and its button (or F11) makes it fullscreen.</summary>
    public bool HasWindow => false;

    /// <inheritdoc />
    public bool PausesInBackground => true;

    /// <inheritdoc />
    public bool StartsWithTouch => _hasTouch;

    /// <inheritdoc />
    public void SetUpScreen(GraphicsDeviceManager graphics)
    {
        graphics.PreferredBackBufferWidth = GameInfo.VirtualWidth;
        graphics.PreferredBackBufferHeight = GameInfo.VirtualHeight;
    }

    /// <inheritdoc />
    public ISaveStorage OpenSaves() => new BrowserSaves();

    /// <inheritdoc />
    public IFrameCapture? CreateCapture(int width, int height, int framesPerSecond) => null;

    /// <inheritdoc />
    public void ListenToTyping(GameWindow window, Action<char> onCharacter) =>
        window.TextInput += (_, e) => onCharacter(e.Character);

    /// <inheritdoc />
    public async Task<string?> AskTextAsync(string title, string current) =>
        await KeyboardInput.Show(title, string.Empty, current);
}

/// <summary>Saves in the browser's localStorage: they stay in this browser, for this site only.</summary>
[SupportedOSPlatform("browser")]
internal sealed class BrowserSaves : ISaveStorage
{
    /// <summary>Used when the browser refuses to store (some private windows and embedded pages).</summary>
    private readonly Dictionary<string, string> _memory = new();

    /// <inheritdoc />
    public bool IsTemporary { get; } = !Page.CanStore();

    /// <inheritdoc />
    public string? Read(string name) => _memory.GetValueOrDefault(name) ?? Page.Read(name);

    /// <inheritdoc />
    public void Write(string name, string text)
    {
        if (!Page.Write(name, text))
        {
            _memory[name] = text;
        }
    }
}

/// <summary>JavaScript functions that wwwroot/index.html defines for the game.</summary>
[SupportedOSPlatform("browser")]
internal static partial class Page
{
    /// <summary>True on phones and tablets, where the finger is the main pointer.</summary>
    [JSImport("globalThis.minezonePathfinder.hasTouch")]
    internal static partial bool HasTouch();

    /// <summary>False if the browser refuses to store anything.</summary>
    [JSImport("globalThis.minezonePathfinder.canStore")]
    internal static partial bool CanStore();

    /// <summary>Reads a save, or returns null.</summary>
    /// <param name="name">Name of the save.</param>
    [JSImport("globalThis.minezonePathfinder.read")]
    internal static partial string? Read(string name);

    /// <summary>Writes a save.</summary>
    /// <param name="name">Name of the save.</param>
    /// <param name="text">Content.</param>
    /// <returns>False if the browser refused.</returns>
    [JSImport("globalThis.minezonePathfinder.write")]
    internal static partial bool Write(string name, string text);
}
