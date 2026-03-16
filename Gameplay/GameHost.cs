using Bliss.Graphics;

namespace Bliss.Gameplay;

public class GameHost : IDisposable
{
    public int Width { get; private set; } = 640;
    public int Height { get; private set; } = 420;
    public GamePlatformType Platform { get; private set; }
    
    private SDLHost _sdl;
    private GameOptions _options;
    
    public GameHost(GamePlatformType platform, GameOptions options)
    {
        Platform = platform;
        _sdl = new SDLHost(Width, Height);
        _options = options;
    }
    
    public bool IsRunning()
    {
        return _sdl.Renderer.IsRunning();
    }

    public void Init()
    {
        _sdl.Renderer.Init();
        
    }

    public void Update()
    {
        
    }

    public void Render()
    {
        _sdl.Renderer.Clear();
        _sdl.Renderer.SetBackground(new Color(255, 155, 255));
        _sdl.Renderer.Present();
    }

    public void Close()
    {
        
    }
    
    /// <summary>
    /// Cleanup
    /// </summary>
    public void Dispose()
    {
        _sdl.Dispose();
    }
}