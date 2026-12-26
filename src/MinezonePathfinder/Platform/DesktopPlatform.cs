using System;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Rendering;
using MinezonePathfinder.Settings;

namespace MinezonePathfinder.Platform;

/// <summary>Windows, Linux and macOS: a window, files and ffmpeg. Not compiled into the other platforms.</summary>
public sealed class DesktopPlatform : IGamePlatform
{
    /// <inheritdoc />
    public bool CanQuit => true;

    /// <inheritdoc />
    public bool AsksBeforeQuitting => false;

    /// <inheritdoc />
    public void Quit(Game game) => game.Exit();

    /// <inheritdoc />
    public bool HasWindow => true;

    /// <inheritdoc />
    public bool PausesInBackground => false;

    /// <inheritdoc />
    public bool StartsWithTouch => false;

    /// <inheritdoc />
    public void SetUpScreen(GraphicsDeviceManager graphics)
    {
        graphics.PreferredBackBufferWidth = GameInfo.VirtualWidth;
        graphics.PreferredBackBufferHeight = GameInfo.VirtualHeight;
    }

    /// <inheritdoc />
    public ISaveStorage OpenSaves() => new FileSaves(SaveFolder.Find());

    /// <inheritdoc />
    public IFrameCapture CreateCapture(int width, int height, int framesPerSecond) =>
        new DesktopCapture(width, height, framesPerSecond);

    /// <inheritdoc />
    public void ListenToTyping(GameWindow window, Action<char> onCharacter) =>
        window.TextInput += (_, e) => onCharacter(e.Character);

    /// <inheritdoc />
    public Task<string?> AskTextAsync(string title, string current) => Task.FromResult<string?>(null);
}
